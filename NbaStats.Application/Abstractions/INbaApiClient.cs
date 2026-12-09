using NbaStats.Domain.Entities;

namespace NbaStats.Application.Abstractions;

public interface INbaApiClient
{
    Task<IReadOnlyList<Team>> GetTeamsAsync(CancellationToken ct = default);

    Task<IReadOnlyList<PlayerGameStats>> GetTeamGameStatsAsync(
        int teamId, int season, CancellationToken ct = default);
}