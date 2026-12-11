using NbaStats.Application.Models;

namespace NbaStats.Application.Abstractions;

public interface IPlayerService
{
    Task<PagedResult<PlayerSummaryDto>> SearchAsync(PlayerListQuery query, CancellationToken ct = default);

    Task<PlayerSummaryDto?> GetSummaryAsync(int playerId, int season, CancellationToken ct = default);

    // Game by game stats of one player in a season, in the order the games were played.
    Task<IReadOnlyList<PlayerGameDto>> GetGameLogAsync(int playerId, int season, CancellationToken ct = default);
}