namespace NbaStats.Application.Exceptions;

public class PlayerNotFoundException : Exception
{
    public IReadOnlyList<int> PlayerIds { get; }

    public PlayerNotFoundException(IReadOnlyList<int> playerIds, int season)
        : base($"No stats found for player(s) {string.Join(", ", playerIds)} in season {season}.")
    {
        PlayerIds = playerIds;
    }
}