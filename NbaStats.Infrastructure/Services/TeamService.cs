using Microsoft.EntityFrameworkCore;
using NbaStats.Application.Abstractions;
using NbaStats.Application.Calculations;
using NbaStats.Application.Models;
using NbaStats.Domain.Entities;
using NbaStats.Infrastructure.Data;

namespace NbaStats.Infrastructure.Services;

public class TeamService : ITeamService
{
    private readonly AppDbContext _db;
    private readonly IPlayerService _players;

    public TeamService(AppDbContext db, IPlayerService players)
    {
        _db = db;
        _players = players;
    }

    public async Task<IReadOnlyList<TeamSummaryDto>> GetTeamsAsync(string? conference, CancellationToken ct = default)
    {
        var query = _db.Teams.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(conference))
        {
            query = query.Where(t => t.Conference == conference);
        }

        var teams = await query.OrderBy(t => t.Name).ToListAsync(ct);

        return teams.Select(ToSummary).ToList();
    }

    public async Task<TeamDetailDto?> GetTeamAsync(int teamId, int season, CancellationToken ct = default)
    {
        var team = await _db.Teams.AsNoTracking().FirstOrDefaultAsync(t => t.Id == teamId, ct);

        if (team is null)
        {
            return null;
        }

        var roster = await _players.SearchAsync(new PlayerListQuery
        {
            TeamId = teamId,
            Season = season,
            MinGames = 1,
            PageSize = 100,
            SortBy = "points"
        }, ct);

        return new TeamDetailDto(ToSummary(team), roster.Items);
    }

    public async Task<IReadOnlyList<StandingDto>> GetStandingsAsync(
        int season, string? conference, CancellationToken ct = default)
    {
        // 1. The database sums points per team in each game (that is the team's score).
        var scores = await _db.GameStats
            .Where(s => s.Season == season)
            .GroupBy(s => new { s.GameId, s.TeamId })
            .Select(g => new { g.Key.GameId, g.Key.TeamId, Points = g.Sum(s => s.Points) })
            .ToListAsync(ct);

        /// 2. The Application layer calculates wins and losses from the scores.
        var records = StandingsCalculator.Calculate(
            scores.Select(s => new GameScore(s.GameId, s.TeamId, s.Points)));

        // 3. Join with the team data.
        var teams = await _db.Teams.AsNoTracking().ToListAsync(ct);

        var rows = records
            .Join(teams, r => r.TeamId, t => t.Id, (r, t) => new { Record = r, Team = t })
            .ToList();

        if (!string.IsNullOrWhiteSpace(conference))
        {
            rows = rows
                .Where(x => string.Equals(x.Team.Conference, conference, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // 4. Sort by win percentage first, then by point difference.
        var ordered = rows
            .OrderByDescending(x => WinPct(x.Record))
            .ThenByDescending(x => x.Record.PointsFor - x.Record.PointsAgainst)
            .ToList();

        return ordered
            .Select((x, index) => new StandingDto(
                index + 1,
                x.Team.Id,
                x.Team.Name,
                x.Team.Code,
                x.Team.Conference,
                x.Team.Division,
                x.Record.Wins,
                x.Record.Losses,
                WinPct(x.Record),
                StatsCalculator.PerGame(x.Record.PointsFor, x.Record.Games),
                StatsCalculator.PerGame(x.Record.PointsAgainst, x.Record.Games)))
            .ToList();
    }

    private static double WinPct(TeamRecord record)
        => record.Games == 0 ? 0 : Math.Round((double)record.Wins / record.Games, 3);

    private static TeamSummaryDto ToSummary(Team t) => new(
        t.Id, t.Name, t.Nickname, t.Code, t.City, t.LogoUrl, t.Conference, t.Division);
}