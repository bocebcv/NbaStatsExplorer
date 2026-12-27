using NbaStats.Application.Calculations;
using NbaStats.Application.Models;
using Xunit;

namespace NbaStats.Tests.Calculations;

public class PlayerComparerTests
{
    // Builds a player with sensible defaults; each test overrides only what it cares about.
    private static PlayerSummaryDto Player(
        int id,
        int season = 2022,
        double points = 10,
        double rebounds = 5,
        double assists = 3,
        double steals = 1,
        double blocks = 1,
        double turnovers = 2,
        double fieldGoalPct = 45,
        double threePointPct = 35,
        double freeThrowPct = 75)
        => new PlayerSummaryDto(
            Id: id,
            FirstName: "First" + id,
            LastName: "Last" + id,
            Season: season,
            GamesPlayed: 50,
            MinutesPerGame: 30,
            PointsPerGame: points,
            ReboundsPerGame: rebounds,
            AssistsPerGame: assists,
            StealsPerGame: steals,
            BlocksPerGame: blocks,
            TurnoversPerGame: turnovers,
            FieldGoalPct: fieldGoalPct,
            ThreePointPct: threePointPct,
            FreeThrowPct: freeThrowPct);

    [Fact]
    public void Compare_ReturnsNineCategories()
    {
        var result = PlayerComparer.Compare(new[] { Player(1), Player(2) });

        Assert.Equal(9, result.Categories.Count);
    }

    [Fact]
    public void Compare_HigherPoints_WinsPointsCategory()
    {
        var players = new[] { Player(1, points: 25), Player(2, points: 15) };

        var result = PlayerComparer.Compare(players);

        var points = result.Categories.Single(c => c.Category == "Points per game");
        Assert.Single(points.LeaderKeys);
        Assert.Equal("1-2022", points.LeaderKeys[0]);
    }

    [Fact]
    public void Compare_FewerTurnovers_WinsTurnoversCategory()
    {
        var players = new[] { Player(1, turnovers: 4), Player(2, turnovers: 1) };

        var result = PlayerComparer.Compare(players);

        var turnovers = result.Categories.Single(c => c.Category == "Turnovers per game");
        Assert.False(turnovers.HigherIsBetter);
        Assert.Single(turnovers.LeaderKeys);
        Assert.Equal("2-2022", turnovers.LeaderKeys[0]);
    }

    [Fact]
    public void Compare_Tie_GivesNoCategoryWin()
    {
        // Both players have identical stats, so every category is a tie.
        var result = PlayerComparer.Compare(new[] { Player(1), Player(2) });

        Assert.All(result.Categories, c => Assert.Equal(2, c.LeaderKeys.Count));
        Assert.All(result.Wins, w => Assert.Equal(0, w.CategoriesWon));
    }

    [Fact]
    public void Compare_CountsCategoriesWonPerPlayer()
    {
        // Player 1 is better in everything except turnovers (more turnovers is worse).
        var strong = Player(1, points: 20, rebounds: 8, assists: 6, steals: 2, blocks: 2,
            turnovers: 4, fieldGoalPct: 50, threePointPct: 40, freeThrowPct: 80);
        var baseline = Player(2);

        var result = PlayerComparer.Compare(new[] { strong, baseline });

        Assert.Equal(8, result.Wins.Single(w => w.EntryKey == "1-2022").CategoriesWon);
        Assert.Equal(1, result.Wins.Single(w => w.EntryKey == "2-2022").CategoriesWon);
    }

    [Fact]
    public void Compare_SamePlayerInTwoSeasons_KeepsEntriesApart()
    {
        var earlier = Player(1, season: 2022, points: 20);
        var later = Player(1, season: 2023, points: 25);

        var result = PlayerComparer.Compare(new[] { earlier, later });

        var points = result.Categories.Single(c => c.Category == "Points per game");
        Assert.Equal("1-2023", Assert.Single(points.LeaderKeys));
        Assert.Equal(1, result.Wins.Single(w => w.EntryKey == "1-2023").CategoriesWon);
        Assert.Equal(0, result.Wins.Single(w => w.EntryKey == "1-2022").CategoriesWon);
    }

    [Fact]
    public void Compare_WithNoPlayers_ReturnsEmptyResult()
    {
        var result = PlayerComparer.Compare(Array.Empty<PlayerSummaryDto>());

        Assert.Empty(result.Categories);
        Assert.Empty(result.Wins);
    }
}