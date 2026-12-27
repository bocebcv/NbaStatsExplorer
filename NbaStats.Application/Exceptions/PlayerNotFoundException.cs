using NbaStats.Application.Models;

namespace NbaStats.Application.Exceptions;

public class PlayerNotFoundException : Exception
{
    public IReadOnlyList<int> PlayerIds { get; }

    public PlayerNotFoundException(IReadOnlyList<int> playerIds, int season)
        : base($"No stats found for player(s) {string.Join(", ", playerIds)} in season {season}.")
    {
        PlayerIds = playerIds;
    }

    public PlayerNotFoundException(IReadOnlyList<ComparisonEntry> missing)
        : base("No stats found for " +
               string.Join(", ", missing.Select(m => $"player {m.PlayerId} in season {m.Season}")) + ".")
    {
        PlayerIds = missing.Select(m => m.PlayerId).Distinct().ToList();
    }
}