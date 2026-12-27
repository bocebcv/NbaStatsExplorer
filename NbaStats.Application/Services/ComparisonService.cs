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
        IReadOnlyList<ComparisonEntry> entries, CancellationToken ct = default)
    {
        // Records compare by value, so the same player in the same season counts once.
        var distinct = entries.Distinct().ToList();

        if (distinct.Count is < MinPlayers or > MaxPlayers)
        {
            throw new ArgumentException(
                $"Provide between {MinPlayers} and {MaxPlayers} different player and season pairs.",
                nameof(entries));
        }

        var unsupported = distinct.FirstOrDefault(
            e => e.Season is < SupportedSeasons.Min or > SupportedSeasons.Max);

        if (unsupported is not null)
        {
            throw new ArgumentException(
                $"Season {unsupported.Season} is not supported. Use {SupportedSeasons.Min} to {SupportedSeasons.Max}.",
                nameof(entries));
        }

        var summaries = new List<PlayerSummaryDto>();
        var missing = new List<ComparisonEntry>();

        foreach (var entry in distinct)
        {
            var summary = await _players.GetSummaryAsync(entry.PlayerId, entry.Season, ct);

            if (summary is null)
            {
                missing.Add(entry);
            }
            else
            {
                summaries.Add(summary);
            }
        }

        if (missing.Count > 0)
        {
            throw new PlayerNotFoundException(missing);
        }

        return PlayerComparer.Compare(summaries);
    }
}