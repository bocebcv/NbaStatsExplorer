using NbaStats.Application.Models;

namespace NbaStats.Application.Abstractions;

public interface IComparisonService
{
    // Compares 2 to 4 (player, season) pairs; the same player may appear in different seasons.
    Task<ComparisonResult> CompareAsync(
        IReadOnlyList<ComparisonEntry> entries, CancellationToken ct = default);
}