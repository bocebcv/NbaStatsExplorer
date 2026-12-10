using NbaStats.Application.Models;

namespace NbaStats.Application.Calculations;

public static class StatsCalculator
{
    public static double PerGame(int total, int games)
        => games == 0 ? 0 : Math.Round((double)total / games, 1);

    public static double Percentage(int made, int attempted)
        => attempted == 0 ? 0 : Math.Round(100.0 * made / attempted, 1);

    public static PlayerSummaryDto ToSummary(PlayerSeasonTotals t) => new(
        t.PlayerId,
        t.FirstName,
        t.LastName,
        t.Season,
        t.Games,
        PerGame(t.Minutes, t.Games),
        PerGame(t.Points, t.Games),
        PerGame(t.Rebounds, t.Games),
        PerGame(t.Assists, t.Games),
        PerGame(t.Steals, t.Games),
        PerGame(t.Blocks, t.Games),
        PerGame(t.Turnovers, t.Games),
        Percentage(t.Fgm, t.Fga),
        Percentage(t.Tpm, t.Tpa),
        Percentage(t.Ftm, t.Fta));
}