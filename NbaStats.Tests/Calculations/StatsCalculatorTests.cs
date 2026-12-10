using NbaStats.Application.Calculations;
using NbaStats.Application.Models;
using Xunit;

namespace NbaStats.Tests.Calculations;

public class StatsCalculatorTests
{
    [Theory]
    [InlineData(1800, 75, 24.0)]
    [InlineData(100, 3, 33.3)]
    [InlineData(0, 10, 0.0)]
    public void PerGame_ReturnsRoundedAverage(int total, int games, double expected)
    {
        var result = StatsCalculator.PerGame(total, games);

        Assert.Equal(expected, result, precision: 2);
    }

    [Fact]
    public void PerGame_WithZeroGames_ReturnsZero()
    {
        var result = StatsCalculator.PerGame(50, 0);

        Assert.Equal(0, result);
    }

    [Theory]
    [InlineData(7, 10, 70.0)]
    [InlineData(1, 3, 33.3)]
    [InlineData(0, 5, 0.0)]
    public void Percentage_ReturnsRoundedPercent(int made, int attempted, double expected)
    {
        var result = StatsCalculator.Percentage(made, attempted);

        Assert.Equal(expected, result, precision: 2);
    }

    [Fact]
    public void Percentage_WithNoAttempts_ReturnsZero()
    {
        var result = StatsCalculator.Percentage(0, 0);

        Assert.Equal(0, result);
    }

    [Fact]
    public void ToSummary_CalculatesAveragesAndPercentages()
    {
        var totals = new PlayerSeasonTotals(
            PlayerId: 1,
            FirstName: "John",
            LastName: "Collins",
            Season: 2022,
            Games: 10,
            Minutes: 300,
            Points: 150,
            Rebounds: 80,
            Assists: 20,
            Steals: 10,
            Blocks: 5,
            Turnovers: 15,
            Fgm: 60,
            Fga: 120,
            Tpm: 10,
            Tpa: 40,
            Ftm: 20,
            Fta: 25);

        var summary = StatsCalculator.ToSummary(totals);

        Assert.Equal(1, summary.Id);
        Assert.Equal(10, summary.GamesPlayed);
        Assert.Equal(30.0, summary.MinutesPerGame, precision: 2);
        Assert.Equal(15.0, summary.PointsPerGame, precision: 2);
        Assert.Equal(8.0, summary.ReboundsPerGame, precision: 2);
        Assert.Equal(2.0, summary.AssistsPerGame, precision: 2);
        Assert.Equal(1.0, summary.StealsPerGame, precision: 2);
        Assert.Equal(0.5, summary.BlocksPerGame, precision: 2);
        Assert.Equal(1.5, summary.TurnoversPerGame, precision: 2);
        Assert.Equal(50.0, summary.FieldGoalPct, precision: 2);
        Assert.Equal(25.0, summary.ThreePointPct, precision: 2);
        Assert.Equal(80.0, summary.FreeThrowPct, precision: 2);
    }
}