using NbaStats.Application.Models;

namespace NbaStats.Application.Abstractions;

public interface IPlayerService
{
    Task<PagedResult<PlayerSummaryDto>> SearchAsync(PlayerListQuery query, CancellationToken ct = default);

    Task<PlayerSummaryDto?> GetSummaryAsync(int playerId, int season, CancellationToken ct = default);
}