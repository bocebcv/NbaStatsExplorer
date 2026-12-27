using NbaStats.Application.Abstractions;
using NbaStats.Application.Exceptions;
using NbaStats.Application.Models;
using NbaStats.Application.Services;
using Xunit;

namespace NbaStats.Tests.Services;

public class ComparisonServiceTests
{
    private const int Season = 2022;

    // Hand-written fake: returns summaries from an in-memory dictionary, no database involved.
    private sealed class FakePlayerService : IPlayerService
    {
        private readonly Dictionary<(int Id, int Season), PlayerSummaryDto> _players;

        public FakePlayerService(params PlayerSummaryDto[] players)
        {
            _players = players.ToDictionary(p => (p.Id, p.Season));
        }

        public Task<PlayerSummaryDto?> GetSummaryAsync(int playerId, int season, CancellationToken ct = default)
        {
            _players.TryGetValue((playerId, season), out var summary);
            return Task.FromResult(summary);
        }

        public Task<PagedResult<PlayerSummaryDto>> SearchAsync(PlayerListQuery query, CancellationToken ct = default)
            => throw new NotImplementedException("Not needed by ComparisonService.");

        public Task<IReadOnlyList<PlayerGameDto>> GetGameLogAsync(int playerId, int season, CancellationToken ct = default)
            => throw new NotImplementedException("Not needed by ComparisonService.");
    }

    private static PlayerSummaryDto Summary(int id, int season = Season)
        => new PlayerSummaryDto(
            Id: id,
            FirstName: "First" + id,
            LastName: "Last" + id,
            Season: season,
            GamesPlayed: 50,
            MinutesPerGame: 30,
            PointsPerGame: 10,
            ReboundsPerGame: 5,
            AssistsPerGame: 3,
            StealsPerGame: 1,
            BlocksPerGame: 1,
            TurnoversPerGame: 2,
            FieldGoalPct: 45,
            ThreePointPct: 35,
            FreeThrowPct: 75);

    private static ComparisonEntry Entry(int id, int season = Season) => new(id, season);

    [Fact]
    public async Task CompareAsync_WithTwoExistingPlayers_ReturnsResultForBoth()
    {
        var service = new ComparisonService(new FakePlayerService(Summary(1), Summary(2)));

        var result = await service.CompareAsync(new[] { Entry(1), Entry(2) });

        Assert.Equal(2, result.Players.Count);
        Assert.Equal(9, result.Categories.Count);
    }

    [Fact]
    public async Task CompareAsync_SamePlayerInTwoSeasons_ComparesBoth()
    {
        var service = new ComparisonService(new FakePlayerService(Summary(1, 2022), Summary(1, 2023)));

        var result = await service.CompareAsync(new[] { Entry(1, 2022), Entry(1, 2023) });

        Assert.Equal(2, result.Players.Count);
        Assert.Contains(result.Wins, w => w.EntryKey == "1-2022");
        Assert.Contains(result.Wins, w => w.EntryKey == "1-2023");
    }

    [Fact]
    public async Task CompareAsync_WithOnePlayer_ThrowsArgumentException()
    {
        var service = new ComparisonService(new FakePlayerService(Summary(1)));

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.CompareAsync(new[] { Entry(1) }));
    }

    [Fact]
    public async Task CompareAsync_WithFivePlayers_ThrowsArgumentException()
    {
        var service = new ComparisonService(new FakePlayerService());

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.CompareAsync(new[] { Entry(1), Entry(2), Entry(3), Entry(4), Entry(5) }));
    }

    [Fact]
    public async Task CompareAsync_WithSameEntryTwice_ThrowsArgumentException()
    {
        var service = new ComparisonService(new FakePlayerService(Summary(1)));

        // Duplicates are removed first, so only one distinct entry remains.
        await Assert.ThrowsAsync<ArgumentException>(
            () => service.CompareAsync(new[] { Entry(1), Entry(1) }));
    }

    [Fact]
    public async Task CompareAsync_WithUnsupportedSeason_ThrowsArgumentException()
    {
        var service = new ComparisonService(new FakePlayerService(Summary(1)));

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.CompareAsync(new[] { Entry(1), Entry(1, 2019) }));
    }

    [Fact]
    public async Task CompareAsync_WithMissingPlayer_ThrowsPlayerNotFoundException()
    {
        var service = new ComparisonService(new FakePlayerService(Summary(1)));

        var exception = await Assert.ThrowsAsync<PlayerNotFoundException>(
            () => service.CompareAsync(new[] { Entry(1), Entry(999) }));

        // Only the missing player is reported, not the existing one.
        Assert.Equal(999, Assert.Single(exception.PlayerIds));
    }
}