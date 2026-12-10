using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using NbaStats.Application.Abstractions;
using NbaStats.Application.Models;
using NbaStats.Domain.Entities;
using NbaStats.Infrastructure.Data;

namespace NbaStats.Infrastructure.Sync;

public class DataSyncService : IDataSyncService
{
    // The free plan allows 10 requests per minute, so we pause between calls.
    private static readonly TimeSpan DelayBetweenCalls = TimeSpan.FromSeconds(7);

    private readonly AppDbContext _db;
    private readonly INbaApiClient _api;
    private readonly IMemoryCache _cache;
    private readonly ILogger<DataSyncService> _logger;

    public DataSyncService(
        AppDbContext db, INbaApiClient api, IMemoryCache cache, ILogger<DataSyncService> logger)
    {
        _db = db;
        _api = api;
        _cache = cache;
        _logger = logger;
    }

    public async Task<SyncResult> SyncAsync(int season, int maxTeams, CancellationToken ct = default)
    {
        var apiCalls = 0;
        var teamsSynced = 0;
        var playersAdded = 0;
        var statsAdded = 0;

        // 1. Fetch teams only if the database has none yet.
        if (!await _db.Teams.AnyAsync(ct))
        {
            var teams = await _api.GetTeamsAsync(ct);
            apiCalls++;
            _logger.LogInformation("Fetched {Count} teams from the API.", teams.Count);

            _db.Teams.AddRange(teams);
            await _db.SaveChangesAsync(ct);
        }

        // 2. Fetch the ids of the regular season games (preseason and playoffs are not wanted).
        if (apiCalls > 0)
        {
            await Task.Delay(DelayBetweenCalls, ct);
        }

        var regularGameIds = await _api.GetRegularSeasonGameIdsAsync(season, ct);
        apiCalls++;

        if (regularGameIds.Count == 0)
        {
            // Safety check: an empty list would delete every stat row of the season.
            throw new InvalidOperationException(
                $"The API returned no regular season games for season {season}.");
        }

        _logger.LogInformation(
            "Season {Season} has {Count} regular season games.", season, regularGameIds.Count);

        // 3. Remove stats of games that are not part of the regular season.
        var regularGameIdList = regularGameIds.ToList();
        var removed = await _db.GameStats
            .Where(s => s.Season == season && !regularGameIdList.Contains(s.GameId))
            .ExecuteDeleteAsync(ct);

        if (removed > 0)
        {
            _logger.LogInformation(
                "Removed {Count} stat rows of non regular season games for season {Season}.",
                removed, season);
        }

        // 4. Teams that already have stats for this season are done.
        var syncedTeamIds = await _db.GameStats
            .Where(s => s.Season == season)
            .Select(s => s.TeamId)
            .Distinct()
            .ToListAsync(ct);

        var pendingTeamIds = await _db.Teams
            .Where(t => !syncedTeamIds.Contains(t.Id))
            .OrderBy(t => t.Id)
            .Select(t => t.Id)
            .ToListAsync(ct);

        // 5. Fetch stats for at most maxTeams of the remaining teams.
        foreach (var teamId in pendingTeamIds.Take(maxTeams))
        {
            await Task.Delay(DelayBetweenCalls, ct);

            var incoming = await _api.GetTeamGameStatsAsync(teamId, season, ct);
            apiCalls++;

            var (newPlayers, newStats) = await SaveTeamStatsAsync(incoming, regularGameIds, ct);
            playersAdded += newPlayers;
            statsAdded += newStats;
            teamsSynced++;

            _logger.LogInformation(
                "Synced team {TeamId} for season {Season}: {Players} new players, {Stats} new stat rows.",
                teamId, season, newPlayers, newStats);
        }

        if (statsAdded > 0 || removed > 0)
        {
            // The data changed, so the cached results are outdated.
            (_cache as MemoryCache)?.Clear();
        }

        var teamsRemaining = pendingTeamIds.Count - teamsSynced;

        return new SyncResult(season, teamsSynced, teamsRemaining, playersAdded, statsAdded, apiCalls);
    }

    private async Task<(int PlayersAdded, int StatsAdded)> SaveTeamStatsAsync(
        IReadOnlyList<PlayerGameStats> allIncoming,
        IReadOnlySet<int> regularGameIds,
        CancellationToken ct)
    {
        // Keep only the rows that belong to regular season games.
        var incoming = allIncoming
            .Where(x => regularGameIds.Contains(x.GameId))
            .ToList();

        if (incoming.Count == 0)
        {
            return (0, 0);
        }

        // Players: reuse existing ones from the database and add the new ones.
        var playerIds = incoming.Select(x => x.PlayerId).Distinct().ToList();
        var players = await _db.Players
            .Where(p => playerIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, ct);

        var playersAdded = 0;
        foreach (var incomingPlayer in incoming.Select(x => x.Player).DistinctBy(p => p.Id))
        {
            if (players.ContainsKey(incomingPlayer.Id))
            {
                continue;
            }

            var newPlayer = new Player
            {
                Id = incomingPlayer.Id,
                FirstName = incomingPlayer.FirstName,
                LastName = incomingPlayer.LastName
            };

            _db.Players.Add(newPlayer);
            players[newPlayer.Id] = newPlayer;
            playersAdded++;
        }

        // Stats: skip rows that already exist in the database.
        var gameIds = incoming.Select(x => x.GameId).Distinct().ToList();
        var existingKeys = await _db.GameStats
            .Where(s => playerIds.Contains(s.PlayerId) && gameIds.Contains(s.GameId))
            .Select(s => new { s.PlayerId, s.GameId })
            .ToListAsync(ct);

        var existing = existingKeys.Select(k => (k.PlayerId, k.GameId)).ToHashSet();

        var statsAdded = 0;
        foreach (var stat in incoming)
        {
            // Add returns false if the row is already in the database or repeats in this response.
            if (!existing.Add((stat.PlayerId, stat.GameId)))
            {
                continue;
            }

            stat.Player = players[stat.PlayerId];
            _db.GameStats.Add(stat);
            statsAdded++;
        }

        await _db.SaveChangesAsync(ct);

        return (playersAdded, statsAdded);
    }
}