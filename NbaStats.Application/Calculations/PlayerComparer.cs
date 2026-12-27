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

    // The same player can take part once per season, so the key combines both.
    public static string KeyOf(PlayerSummaryDto player) => $"{player.Id}-{player.Season}";

    public static ComparisonResult Compare(IReadOnlyList<PlayerSummaryDto> players)
    {
        if (players.Count == 0)
        {
            return new ComparisonResult(players, [], []);
        }

        var categories = Definitions
            .Select(definition => BuildCategory(definition, players))
            .ToList();

        // An entry gets a win only when it is the single leader of a category.
        var wins = players
            .Select(p =>
            {
                var key = KeyOf(p);
                var won = categories.Count(c => c.LeaderKeys.Count == 1 && c.LeaderKeys[0] == key);
                return new PlayerCategoryWins(key, won);
            })
            .ToList();

        return new ComparisonResult(players, categories, wins);
    }

    private static CategoryComparison BuildCategory(
        CategoryDefinition definition, IReadOnlyList<PlayerSummaryDto> players)
    {
        var values = players
            .Select(p => new CategoryValue(KeyOf(p), definition.Selector(p)))
            .ToList();

        var best = definition.HigherIsBetter
            ? values.Max(v => v.Value)
            : values.Min(v => v.Value);

        var leaderKeys = values
            .Where(v => v.Value == best)
            .Select(v => v.EntryKey)
            .ToList();

        return new CategoryComparison(definition.Name, definition.HigherIsBetter, values, leaderKeys);
    }
}