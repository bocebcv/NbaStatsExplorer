namespace NbaStats.Application.Models;

// EntryKey identifies a player in a season, in the form "playerId-season" (e.g. "761-2022").
public record CategoryValue(string EntryKey, double Value);

public record CategoryComparison(
    string Category,
    bool HigherIsBetter,
    IReadOnlyList<CategoryValue> Values,
    IReadOnlyList<string> LeaderKeys);

public record PlayerCategoryWins(string EntryKey, int CategoriesWon);

public record ComparisonResult(
    IReadOnlyList<PlayerSummaryDto> Players,
    IReadOnlyList<CategoryComparison> Categories,
    IReadOnlyList<PlayerCategoryWins> Wins);