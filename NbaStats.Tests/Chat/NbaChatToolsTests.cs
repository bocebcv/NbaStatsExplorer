using System.Text.Json;
using NbaStats.Application.Abstractions;
using NbaStats.Application.Chat;
using NbaStats.Application.Models;
using NbaStats.Application.Services;
using Xunit;

namespace NbaStats.Tests.Chat;

public class NbaChatToolsTests
{
    // Fake player service: answers from an in-memory list and remembers the last search query.
    private sealed class FakePlayerService : IPlayerService
    {
        private readonly List<PlayerSummaryDto> _players;

        public FakePlayerService(params PlayerSummaryDto[] players)
        {
            _players = players.ToList();
        }

        public PlayerListQuery? LastQuery { get; private set; }

        public Task<PagedResult<PlayerSummaryDto>> SearchAsync(PlayerListQuery query, CancellationToken ct = default)
        {
            LastQuery = query;

            var items = _players
                .Where(p => p.Season == query.Season)
                .Where(p => string.IsNullOrWhiteSpace(query.Search) ||
                            $"{p.FirstName} {p.LastName}".Contains(query.Search, StringComparison.OrdinalIgnoreCase))
                .Take(query.PageSize)
                .ToList();

            return Task.FromResult(new PagedResult<PlayerSummaryDto>(items, 1, query.PageSize, items.Count));
        }

        public Task<PlayerSummaryDto?> GetSummaryAsync(int playerId, int season, CancellationToken ct = default)
            => Task.FromResult(_players.FirstOrDefault(p => p.Id == playerId && p.Season == season));

        public Task<IReadOnlyList<PlayerGameDto>> GetGameLogAsync(int playerId, int season, CancellationToken ct = default)
            => throw new NotImplementedException("Not needed by the chat tools.");
    }

    // Fake team service: remembers the arguments of the standings call.
    private sealed class FakeTeamService : ITeamService
    {
        public int? LastSeason { get; private set; }
        public string? LastConference { get; private set; }

        public Task<IReadOnlyList<StandingDto>> GetStandingsAsync(int season, string? conference, CancellationToken ct = default)
        {
            LastSeason = season;
            LastConference = conference;
            return Task.FromResult<IReadOnlyList<StandingDto>>([]);
        }

        public Task<IReadOnlyList<TeamSummaryDto>> GetTeamsAsync(string? conference, CancellationToken ct = default)
            => throw new NotImplementedException("Not needed by the chat tools.");

        public Task<TeamDetailDto?> GetTeamAsync(int teamId, int season, CancellationToken ct = default)
            => throw new NotImplementedException("Not needed by the chat tools.");
    }

    private static PlayerSummaryDto Player(
        int id, string firstName, string lastName, int season, double points = 10)
        => new PlayerSummaryDto(
            Id: id,
            FirstName: firstName,
            LastName: lastName,
            Season: season,
            GamesPlayed: 50,
            MinutesPerGame: 30,
            PointsPerGame: points,
            ReboundsPerGame: 5,
            AssistsPerGame: 3,
            StealsPerGame: 1,
            BlocksPerGame: 1,
            TurnoversPerGame: 2,
            FieldGoalPct: 45,
            ThreePointPct: 35,
            FreeThrowPct: 75);

    private static NbaChatTools CreateTools(FakePlayerService players, FakeTeamService? teams = null)
        => new(players, teams ?? new FakeTeamService(), new ComparisonService(players));

    // The tools return anonymous objects, so the tests read them the way the model does: as JSON.
    private static JsonElement Json(object result) => JsonSerializer.SerializeToElement(result);

    private static bool IsError(JsonElement json)
        => json.ValueKind == JsonValueKind.Object && json.TryGetProperty("error", out _);

    [Fact]
    public async Task FindPlayers_WithUnsupportedSeason_ReturnsError()
    {
        var tools = CreateTools(new FakePlayerService());

        var result = Json(await tools.FindPlayers("LeBron", 2019));

        Assert.True(IsError(result));
    }

    [Fact]
    public async Task FindPlayers_WithNoMatch_ReturnsError()
    {
        var tools = CreateTools(new FakePlayerService(Player(761, "John", "Collins", 2022)));

        var result = Json(await tools.FindPlayers("Nobody", 2022));

        Assert.True(IsError(result));
    }

    [Fact]
    public async Task FindPlayers_ReturnsIdsAndFullNames()
    {
        var players = new FakePlayerService(Player(761, "John", "Collins", 2022));
        var tools = CreateTools(players);

        var result = Json(await tools.FindPlayers("Collins", 2022));

        var match = Assert.Single(result.EnumerateArray());
        Assert.Equal(761, match.GetProperty("Id").GetInt32());
        Assert.Equal("John Collins", match.GetProperty("Name").GetString());
        // Name searches must include players with few games.
        Assert.Equal(0, players.LastQuery!.MinGames);
    }

    [Fact]
    public async Task GetLeaders_WithUnknownStat_ReturnsError()
    {
        var tools = CreateTools(new FakePlayerService());

        var result = Json(await tools.GetLeaders("dunks", 2022));

        Assert.True(IsError(result));
    }

    [Fact]
    public async Task GetLeaders_NormalizesStatAndLimitsTop()
    {
        var players = new FakePlayerService();
        var tools = CreateTools(players);

        await tools.GetLeaders(" Points ", 2023, top: 50);

        Assert.Equal("points", players.LastQuery!.SortBy);
        Assert.Equal(10, players.LastQuery.PageSize);
        Assert.Equal(40, players.LastQuery.MinGames);
        Assert.Equal(2023, players.LastQuery.Season);
    }

    [Fact]
    public async Task GetStandings_WithEmptyConference_AsksForWholeLeague()
    {
        var teams = new FakeTeamService();
        var tools = CreateTools(new FakePlayerService(), teams);

        await tools.GetStandings(2024, "  ");

        Assert.Equal(2024, teams.LastSeason);
        Assert.Null(teams.LastConference);
    }

    [Fact]
    public async Task ComparePlayers_NamesWinnersWithReadableLabels()
    {
        // The same player in two seasons; only points differ, so every other category is a tie.
        var players = new FakePlayerService(
            Player(2544, "LeBron", "James", 2022, points: 28.9),
            Player(2544, "LeBron", "James", 2023, points: 25.7));
        var tools = CreateTools(players);

        var result = Json(await tools.ComparePlayers(
            [new ComparisonEntry(2544, 2022), new ComparisonEntry(2544, 2023)]));

        var categories = result.GetProperty("Categories").EnumerateArray().ToList();
        var points = categories.Single(c => c.GetProperty("Category").GetString() == "Points per game");
        Assert.Equal("LeBron James 2022-23", points.GetProperty("Winner").GetString());

        var rebounds = categories.Single(c => c.GetProperty("Category").GetString() == "Rebounds per game");
        Assert.Equal("tie", rebounds.GetProperty("Winner").GetString());

        var wins = result.GetProperty("CategoriesWon").EnumerateArray()
            .ToDictionary(w => w.GetProperty("Entry").GetString()!, w => w.GetProperty("CategoriesWon").GetInt32());
        Assert.Equal(1, wins["LeBron James 2022-23"]);
        Assert.Equal(0, wins["LeBron James 2023-24"]);
    }

    [Fact]
    public async Task ComparePlayers_WithMissingPlayer_ReturnsError()
    {
        var tools = CreateTools(new FakePlayerService(Player(761, "John", "Collins", 2022)));

        var result = Json(await tools.ComparePlayers(
            [new ComparisonEntry(761, 2022), new ComparisonEntry(999, 2022)]));

        Assert.True(IsError(result));
    }
}