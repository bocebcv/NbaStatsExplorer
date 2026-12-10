using NbaStats.Application.Models;

namespace NbaStats.Application.Abstractions;

public interface ITeamService
{
    Task<IReadOnlyList<TeamSummaryDto>> GetTeamsAsync(string? conference, CancellationToken ct = default);

    Task<TeamDetailDto?> GetTeamAsync(int teamId, int season, CancellationToken ct = default);

    Task<IReadOnlyList<StandingDto>> GetStandingsAsync(int season, string? conference, CancellationToken ct = default);
}