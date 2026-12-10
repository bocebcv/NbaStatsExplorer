using NbaStats.Application.Models;

namespace NbaStats.Application.Calculations;

public static class PlayerComparer
{
    private sealed record CategoryDefinition(
        string Name,
        bool HigherIsBetter,
        Func<PlayerSummaryDto, double> Selector);

    private static readonly CategoryDefinition[] Definitions =
    [
        new("Points per game", true, p => p.PointsPerGame),
        new("Rebounds per game", true, p => p.ReboundsPerGame),
        new("Assists per game", true, p => p.AssistsPerGame),
        new("Steals per game", true, p => p.StealsPerGame),
        new("Blocks per game", true, p => p.BlocksPerGame),
        new("Turnovers per game", false, p => p.TurnoversPerGame),
        new("Field goal %", true, p => p.FieldGoalPct),
        new("3-point %", true, p => p.ThreePointPct),
        new("Free throw %", true, p => p.FreeThrowPct)
    ];

    public static ComparisonResult Compare(int season, IReadOnlyList<PlayerSummaryDto> players)
    {
        if (players.Count == 0)
        {
            return new ComparisonResult(season, players, [], []);
        }

        var categories = Definitions
            .Select(definition => BuildCategory(definition, players))
            .ToList();

        // A player gets a win only when he is the single leader of a category.
        var wins = players
            .Select(p => new PlayerCategoryWins(
                p.Id,
                categories.Count(c => c.LeaderIds.Count == 1 && c.LeaderIds[0] == p.Id)))
            .ToList();

        return new ComparisonResult(season, players, categories, wins);
    }

    private static CategoryComparison BuildCategory(
        CategoryDefinition definition, IReadOnlyList<PlayerSummaryDto> players)
    {
        var values = players
            .Select(p => new CategoryValue(p.Id, definition.Selector(p)))
            .ToList();

        var best = definition.HigherIsBetter
            ? values.Max(v => v.Value)
            : values.Min(v => v.Value);

        var leaderIds = values
            .Where(v => v.Value == best)
            .Select(v => v.PlayerId)
            .ToList();

        return new CategoryComparison(definition.Name, definition.HigherIsBetter, values, leaderIds);
    }
}