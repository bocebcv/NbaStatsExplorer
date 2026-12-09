using Microsoft.EntityFrameworkCore;
using NbaStats.Application.Abstractions;
using NbaStats.Application.Models;
using NbaStats.Domain.Entities;
using NbaStats.Infrastructure.Data;

namespace NbaStats.Infrastructure.Sync;

public class DataSyncService : IDataSyncService
{
    // Besplatni plan dozvoljava 10 zahteva u minuti, pa pravimo pauzu izmedju poziva.
    private static readonly TimeSpan DelayBetweenCalls = TimeSpan.FromSeconds(7);

    private readonly AppDbContext _db;
    private readonly INbaApiClient _api;

    public DataSyncService(AppDbContext db, INbaApiClient api)
    {
        _db = db;
        _api = api;
    }

    public async Task<SyncResult> SyncAsync(int season, int maxTeams, CancellationToken ct = default)
    {
        var apiCalls = 0;
        var teamsSynced = 0;
        var playersAdded = 0;
        var statsAdded = 0;

        // 1. Timove povlacimo samo ako ih u bazi jos nema.
        if (!await _db.Teams.AnyAsync(ct))
        {
            var teams = await _api.GetTeamsAsync(ct);
            apiCalls++;

            _db.Teams.AddRange(teams);
            await _db.SaveChangesAsync(ct);
        }

        // 2. Timovi koji za ovu sezonu vec imaju statistiku su gotovi.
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

        // 3. Za najvise maxTeams preostalih timova povlacimo statistiku.
        foreach (var teamId in pendingTeamIds.Take(maxTeams))
        {
            if (apiCalls > 0)
            {
                await Task.Delay(DelayBetweenCalls, ct);
            }

            var incoming = await _api.GetTeamGameStatsAsync(teamId, season, ct);
            apiCalls++;

            var (newPlayers, newStats) = await SaveTeamStatsAsync(incoming, ct);
            playersAdded += newPlayers;
            statsAdded += newStats;
            teamsSynced++;
        }

        var teamsRemaining = pendingTeamIds.Count - teamsSynced;

        return new SyncResult(season, teamsSynced, teamsRemaining, playersAdded, statsAdded, apiCalls);
    }

    private async Task<(int PlayersAdded, int StatsAdded)> SaveTeamStatsAsync(
        IReadOnlyList<PlayerGameStats> incoming, CancellationToken ct)
    {
        if (incoming.Count == 0)
        {
            return (0, 0);
        }

        // Igraci: uzmi postojece iz baze, a nove dodaj.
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

        // Statistika: preskoci redove koji vec postoje u bazi.
        var gameIds = incoming.Select(x => x.GameId).Distinct().ToList();
        var existingKeys = await _db.GameStats
            .Where(s => playerIds.Contains(s.PlayerId) && gameIds.Contains(s.GameId))
            .Select(s => new { s.PlayerId, s.GameId })
            .ToListAsync(ct);

        var existing = existingKeys.Select(k => (k.PlayerId, k.GameId)).ToHashSet();

        var statsAdded = 0;
        foreach (var stat in incoming)
        {
            // Add vraca false ako je red vec u bazi ili se ponavlja u ovom odgovoru.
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