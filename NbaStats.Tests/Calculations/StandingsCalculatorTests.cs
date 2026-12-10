using NbaStats.Application.Calculations;
using NbaStats.Application.Models;
using Xunit;

namespace NbaStats.Tests.Calculations;

public class StandingsCalculatorTests
{
    // Single place that builds a GameScore, so a constructor change needs only one fix.
    private static GameScore Score(int gameId, int teamId, int points)
        => new GameScore(gameId, teamId, points);

    [Fact]
    public void Calculate_WinnerGetsWin_LoserGetsLoss()
    {
        var scores = new[]
        {
            Score(gameId: 1, teamId: 10, points: 100),
            Score(gameId: 1, teamId: 20, points: 90)
        };

        var table = StandingsCalculator.Calculate(scores);

        var winner = table.Single(t => t.TeamId == 10);
        var loser = table.Single(t => t.TeamId == 20);

        Assert.Equal(1, winner.Wins);
        Assert.Equal(0, winner.Losses);
        Assert.Equal(0, loser.Wins);
        Assert.Equal(1, loser.Losses);
    }

    [Fact]
    public void Calculate_SumsPointsAndResultsAcrossGames()
    {
        var scores = new[]
        {
            // Game 1: team 10 wins 100-90
            Score(1, 10, 100),
            Score(1, 20, 90),
            // Game 2: team 20 wins 85-80
            Score(2, 10, 80),
            Score(2, 20, 85)
        };

        var table = StandingsCalculator.Calculate(scores);

        var team10 = table.Single(t => t.TeamId == 10);

        Assert.Equal(1, team10.Wins);
        Assert.Equal(1, team10.Losses);
        Assert.Equal(180, team10.PointsFor);
        Assert.Equal(175, team10.PointsAgainst);
    }

    [Fact]
    public void Calculate_IgnoresGameWithOnlyOneSide()
    {
        var scores = new[]
        {
            Score(gameId: 1, teamId: 10, points: 100)
        };

        var table = StandingsCalculator.Calculate(scores);

        Assert.Empty(table);
    }

    [Fact]
    public void Calculate_WithNoGames_ReturnsEmptyTable()
    {
        var table = StandingsCalculator.Calculate(Array.Empty<GameScore>());

        Assert.Empty(table);
    }
}