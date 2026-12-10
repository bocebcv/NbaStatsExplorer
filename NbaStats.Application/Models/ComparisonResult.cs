namespace NbaStats.Application.Models;

public record CategoryValue(int PlayerId, double Value);

public record CategoryComparison(
    string Category,
    bool HigherIsBetter,
    IReadOnlyList<CategoryValue> Values,
    IReadOnlyList<int> LeaderIds);

public record PlayerCategoryWins(int PlayerId, int CategoriesWon);

public record ComparisonResult(
    int Season,
    IReadOnlyList<PlayerSummaryDto> Players,
    IReadOnlyList<CategoryComparison> Categories,
    IReadOnlyList<PlayerCategoryWins> Wins);