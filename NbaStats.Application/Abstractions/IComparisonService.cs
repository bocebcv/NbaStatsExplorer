using NbaStats.Application.Models;

namespace NbaStats.Application.Abstractions;

public interface IComparisonService
{
    Task<ComparisonResult> CompareAsync(
        IReadOnlyList<int> playerIds, int season, CancellationToken ct = default);
}