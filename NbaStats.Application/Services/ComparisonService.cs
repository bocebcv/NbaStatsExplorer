using NbaStats.Application.Abstractions;
using NbaStats.Application.Calculations;
using NbaStats.Application.Exceptions;
using NbaStats.Application.Models;

namespace NbaStats.Application.Services;

public class ComparisonService : IComparisonService
{
    private const int MinPlayers = 2;
    private const int MaxPlayers = 4;

    private readonly IPlayerService _players;

    public ComparisonService(IPlayerService players)
    {
        _players = players;
    }

    public async Task<ComparisonResult> CompareAsync(
        IReadOnlyList<int> playerIds, int season, CancellationToken ct = default)
    {
        var ids = playerIds.Distinct().ToList();

        if (ids.Count is < MinPlayers or > MaxPlayers)
        {
            throw new ArgumentException(
                $"Provide between {MinPlayers} and {MaxPlayers} different players.",
                nameof(playerIds));
        }

        var summaries = new List<PlayerSummaryDto>();
        var missing = new List<int>();

        foreach (var id in ids)
        {
            var summary = await _players.GetSummaryAsync(id, season, ct);

            if (summary is null)
            {
                missing.Add(id);
            }
            else
            {
                summaries.Add(summary);
            }
        }

        if (missing.Count > 0)
        {
            throw new PlayerNotFoundException(missing, season);
        }

        return PlayerComparer.Compare(season, summaries);
    }
}