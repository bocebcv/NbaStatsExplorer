namespace NbaStats.Application.Models;

public record SyncResult(
    int Season,
    int TeamsSynced,
    int TeamsRemaining,
    int PlayersAdded,
    int GameStatsAdded,
    int ApiCallsMade);