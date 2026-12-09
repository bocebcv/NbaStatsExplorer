using NbaStats.Application.Models;

namespace NbaStats.Application.Abstractions;

public interface IDataSyncService
{
    Task<SyncResult> SyncAsync(int season, int maxTeams, CancellationToken ct = default);
}