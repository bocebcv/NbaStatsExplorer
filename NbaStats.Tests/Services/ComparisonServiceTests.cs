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
        private readonly Dictionary<int, PlayerSummaryDto> _players;

        public FakePlayerService(params PlayerSummaryDto[] players)
        {
            _players = players.ToDictionary(p => p.Id);
        }

        public Task<PlayerSummaryDto?> GetSummaryAsync(int playerId, int season, CancellationToken ct = default)
        {
            _players.TryGetValue(playerId, out var summary);
            return Task.FromResult(summary);
        }

        public Task<PagedResult<PlayerSummaryDto>> SearchAsync(PlayerListQuery query, CancellationToken ct = default)
            => throw new NotImplementedException("Not needed by ComparisonService.");

        public Task<IReadOnlyList<PlayerGameDto>> GetGameLogAsync(int playerId, int season, CancellationToken ct = default)
            => throw new NotImplementedException("Not needed by ComparisonService.");
    }

    private static PlayerSummaryDto Summary(int id)
        => new PlayerSummaryDto(
            Id: id,
            FirstName: "First" + id,
            LastName: "Last" + id,
            Season: Season,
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

    [Fact]
    public async Task CompareAsync_WithTwoExistingPlayers_ReturnsResultForBoth()
    {
        var service = new ComparisonService(new FakePlayerService(Summary(1), Summary(2)));

        var result = await service.CompareAsync(new[] { 1, 2 }, Season);

        Assert.Equal(Season, result.Season);
        Assert.Equal(2, result.Players.Count);
        Assert.Equal(9, result.Categories.Count);
    }

    [Fact]
    public async Task CompareAsync_WithOnePlayer_ThrowsArgumentException()
    {
        var service = new ComparisonService(new FakePlayerService(Summary(1)));

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.CompareAsync(new[] { 1 }, Season));
    }

    [Fact]
    public async Task CompareAsync_WithFivePlayers_ThrowsArgumentException()
    {
        var service = new ComparisonService(new FakePlayerService());

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.CompareAsync(new[] { 1, 2, 3, 4, 5 }, Season));
    }

    [Fact]
    public async Task CompareAsync_WithSamePlayerTwice_ThrowsArgumentException()
    {
        var service = new ComparisonService(new FakePlayerService(Summary(1)));

        // Duplicates are removed first, so only one distinct player remains.
        await Assert.ThrowsAsync<ArgumentException>(
            () => service.CompareAsync(new[] { 1, 1 }, Season));
    }

    [Fact]
    public async Task CompareAsync_WithMissingPlayer_ThrowsPlayerNotFoundException()
    {
        var service = new ComparisonService(new FakePlayerService(Summary(1)));

        var exception = await Assert.ThrowsAsync<PlayerNotFoundException>(
            () => service.CompareAsync(new[] { 1, 999 }, Season));

        // Only the missing player is reported, not the existing one.
        Assert.Single(exception.PlayerIds);
        Assert.Equal(999, exception.PlayerIds[0]);
    }
}