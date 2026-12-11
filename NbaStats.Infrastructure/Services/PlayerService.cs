using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using NbaStats.Application.Abstractions;
using NbaStats.Application.Calculations;
using NbaStats.Application.Models;
using NbaStats.Domain.Entities;
using NbaStats.Infrastructure.Data;

namespace NbaStats.Infrastructure.Services;

public class PlayerService : IPlayerService
{
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);

    private readonly AppDbContext _db;
    private readonly IMemoryCache _cache;

    public PlayerService(AppDbContext db, IMemoryCache cache)
    {
        _db = db;
        _cache = cache;
    }

    public async Task<PagedResult<PlayerSummaryDto>> SearchAsync(PlayerListQuery query, CancellationToken ct = default)
    {
        var page = Math.Max(query.Page, 1);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);

        // 1. Filter the stats: season, team, name search.
        var stats = _db.GameStats.Where(s => s.Season == query.Season);

        if (query.TeamId.HasValue)
        {
            stats = stats.Where(s => s.TeamId == query.TeamId.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            stats = stats.Where(s =>
                s.Player.FirstName.Contains(term) ||
                s.Player.LastName.Contains(term) ||
                (s.Player.FirstName + " " + s.Player.LastName).Contains(term));
        }

        // 2. The database sums per player (cached), the Application layer calculates the averages.
        var totals = await GetTotalsAsync(stats, query, ct);

        var summaries = totals
            .Where(t => t.Games >= query.MinGames)
            .Select(StatsCalculator.ToSummary)
            .ToList();

        // 3. Sorting.
        var sortBy = (query.SortBy ?? "points").ToLowerInvariant();
        var descending = query.Descending;

        IOrderedEnumerable<PlayerSummaryDto> ordered;

        if (sortBy == "name")
        {
            ordered = descending
                ? summaries.OrderByDescending(p => p.LastName).ThenBy(p => p.FirstName)
                : summaries.OrderBy(p => p.LastName).ThenBy(p => p.FirstName);
        }
        else
        {
            Func<PlayerSummaryDto, double> key = sortBy switch
            {
                "rebounds" => p => p.ReboundsPerGame,
                "assists" => p => p.AssistsPerGame,
                "steals" => p => p.StealsPerGame,
                "blocks" => p => p.BlocksPerGame,
                "turnovers" => p => p.TurnoversPerGame,
                "minutes" => p => p.MinutesPerGame,
                "games" => p => p.GamesPlayed,
                "fg" => p => p.FieldGoalPct,
                "3p" => p => p.ThreePointPct,
                "ft" => p => p.FreeThrowPct,
                _ => p => p.PointsPerGame
            };

            ordered = descending
                ? summaries.OrderByDescending(key).ThenBy(p => p.LastName)
                : summaries.OrderBy(key).ThenBy(p => p.LastName);
        }

        // 4. Paging.
        var items = ordered
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return new PagedResult<PlayerSummaryDto>(items, page, pageSize, summaries.Count);
    }

    public async Task<PlayerSummaryDto?> GetSummaryAsync(int playerId, int season, CancellationToken ct = default)
    {
        var cacheKey = $"player-summary:{playerId}:{season}";

        if (_cache.TryGetValue(cacheKey, out PlayerSummaryDto? cached))
        {
            return cached;
        }

        var stats = _db.GameStats.Where(s => s.PlayerId == playerId && s.Season == season);

        var totals = await LoadTotalsAsync(stats, season, ct);
        var single = totals.FirstOrDefault();

        if (single is null)
        {
            return null;
        }

        var summary = StatsCalculator.ToSummary(single);
        _cache.Set(cacheKey, summary, CacheDuration);

        return summary;
    }
    public async Task<IReadOnlyList<PlayerGameDto>> GetGameLogAsync(
    int playerId, int season, CancellationToken ct = default)
    {
        // Game ids grow in the order the games were played, so they give the chronological order.
        var rows = await _db.GameStats
            .Where(s => s.PlayerId == playerId && s.Season == season)
            .OrderBy(s => s.GameId)
            .Select(s => new
            {
                s.GameId,
                s.TeamId,
                s.Minutes,
                s.Points,
                Rebounds = s.TotReb,
                s.Assists,
                s.Steals,
                s.Blocks,
                s.Turnovers,
                s.Fgm,
                s.Fga,
                s.Tpm,
                s.Tpa,
                s.Ftm,
                s.Fta,
                s.PlusMinus
            })
            .ToListAsync(ct);

        return rows
            .Select((r, index) => new PlayerGameDto(
                index + 1, r.GameId, r.TeamId, r.Minutes, r.Points, r.Rebounds, r.Assists,
                r.Steals, r.Blocks, r.Turnovers, r.Fgm, r.Fga, r.Tpm, r.Tpa, r.Ftm, r.Fta,
                r.PlusMinus))
            .ToList();
    }
    private async Task<IReadOnlyList<PlayerSeasonTotals>> GetTotalsAsync(
        IQueryable<PlayerGameStats> stats, PlayerListQuery query, CancellationToken ct)
    {
        // Searches are free text, so caching them would let the cache grow without limit.
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            return await LoadTotalsAsync(stats, query.Season, ct);
        }

        var cacheKey = $"player-totals:{query.Season}:{query.TeamId}";

        var cached = await _cache.GetOrCreateAsync(cacheKey, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = CacheDuration;
            return LoadTotalsAsync(stats, query.Season, ct);
        });

        return cached ?? [];
    }

    private static async Task<List<PlayerSeasonTotals>> LoadTotalsAsync(
        IQueryable<PlayerGameStats> stats, int season, CancellationToken ct)
    {
        var rows = await stats
            .GroupBy(s => new { s.PlayerId, s.Player.FirstName, s.Player.LastName })
            .Select(g => new
            {
                g.Key.PlayerId,
                g.Key.FirstName,
                g.Key.LastName,
                Games = g.Count(),
                Minutes = g.Sum(s => s.Minutes),
                Points = g.Sum(s => s.Points),
                Rebounds = g.Sum(s => s.TotReb),
                Assists = g.Sum(s => s.Assists),
                Steals = g.Sum(s => s.Steals),
                Blocks = g.Sum(s => s.Blocks),
                Turnovers = g.Sum(s => s.Turnovers),
                Fgm = g.Sum(s => s.Fgm),
                Fga = g.Sum(s => s.Fga),
                Tpm = g.Sum(s => s.Tpm),
                Tpa = g.Sum(s => s.Tpa),
                Ftm = g.Sum(s => s.Ftm),
                Fta = g.Sum(s => s.Fta)
            })
            .ToListAsync(ct);

        return rows
            .Select(r => new PlayerSeasonTotals(
                r.PlayerId, r.FirstName, r.LastName, season, r.Games, r.Minutes,
                r.Points, r.Rebounds, r.Assists, r.Steals, r.Blocks, r.Turnovers,
                r.Fgm, r.Fga, r.Tpm, r.Tpa, r.Ftm, r.Fta))
            .ToList();
    }
}