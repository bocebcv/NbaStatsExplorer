using System.ComponentModel;
using NbaStats.Application.Abstractions;
using NbaStats.Application.Calculations;
using NbaStats.Application.Exceptions;
using NbaStats.Application.Models;

namespace NbaStats.Application.Chat;

// Methods the language model can call. Each one only uses existing services
// and returns an { error } object instead of throwing, so the model can correct itself.
public class NbaChatTools
{
    private static readonly string[] LeaderStats =
        ["points", "rebounds", "assists", "steals", "blocks", "minutes", "fg", "3p", "ft"];

    private readonly IPlayerService _players;
    private readonly ITeamService _teams;
    private readonly IComparisonService _comparison;

    public NbaChatTools(IPlayerService players, ITeamService teams, IComparisonService comparison)
    {
        _players = players;
        _teams = teams;
        _comparison = comparison;
    }

    [Description("Finds players by full or partial name in one season and returns their ids. " +
                 "Call it first whenever the user names a player, because the other tools need the id.")]
    public async Task<object> FindPlayers(
        [Description("Full or partial player name, for example 'LeBron' or 'Curry'.")] string name,
        [Description("Season start year: 2022 (2022-23), 2023 (2023-24) or 2024 (2024-25).")] int season,
        CancellationToken ct = default)
    {
        if (!IsSupported(season))
        {
            return SeasonError(season);
        }

        var result = await _players.SearchAsync(new PlayerListQuery
        {
            Search = name,
            Season = season,
            MinGames = 0,
            PageSize = 10
        }, ct);

        if (result.Items.Count == 0)
        {
            return new { error = $"No player matching '{name}' played in season {season}." };
        }

        return result.Items.Select(p => new
        {
            p.Id,
            Name = $"{p.FirstName} {p.LastName}",
            p.Season,
            p.GamesPlayed,
            p.PointsPerGame
        });
    }

    [Description("Returns the per game averages and shooting percentages of one player in one season.")]
    public async Task<object> GetPlayerSeason(
        [Description("Player id returned by FindPlayers.")] int playerId,
        [Description("Season start year: 2022, 2023 or 2024.")] int season,
        CancellationToken ct = default)
    {
        if (!IsSupported(season))
        {
            return SeasonError(season);
        }

        var summary = await _players.GetSummaryAsync(playerId, season, ct);

        return summary is null
            ? new { error = $"Player {playerId} has no games in season {season}." }
            : summary;
    }

    [Description("Compares 2 to 4 entries across 9 categories. The result already names the winner " +
               "of every category and counts the categories each entry won. " +
               "An entry is a player in a season, so the same player can be compared across seasons.")]
    public async Task<object> ComparePlayers(
      [Description("2 to 4 entries, each with playerId (from FindPlayers) and season (2022, 2023 or 2024).")]
        ComparisonEntry[] entries,
      CancellationToken ct = default)
    {
        ComparisonResult result;

        try
        {
            result = await _comparison.CompareAsync(entries, ct);
        }
        catch (Exception ex) when (ex is ArgumentException or PlayerNotFoundException)
        {
            return new { error = ex.Message };
        }

        // Readable labels instead of keys, so the model does not have to match ids itself.
        var labels = result.Players.ToDictionary(
            PlayerComparer.KeyOf,
            p => $"{p.FirstName} {p.LastName} {p.Season}-{(p.Season + 1) % 100:D2}");

        return new
        {
            Entries = result.Players.Select(p => new
            {
                Entry = labels[PlayerComparer.KeyOf(p)],
                p.GamesPlayed
            }),
            Categories = result.Categories.Select(c => new
            {
                c.Category,
                Better = c.HigherIsBetter ? "higher" : "lower",
                Values = c.Values.Select(v => new { Entry = labels[v.EntryKey], v.Value }),
                Winner = c.LeaderKeys.Count == 1 ? labels[c.LeaderKeys[0]] : "tie"
            }),
            CategoriesWon = result.Wins.Select(w => new
            {
                Entry = labels[w.EntryKey],
                w.CategoriesWon
            })
        };
    }

    [Description("Returns the league leaders of one statistic in one season (players with at least 40 games).")]
    public async Task<object> GetLeaders(
        [Description("One of: points, rebounds, assists, steals, blocks, minutes, fg, 3p, ft.")] string stat,
        [Description("Season start year: 2022, 2023 or 2024.")] int season,
        [Description("How many players to return, 1 to 10.")] int top = 5,
        CancellationToken ct = default)
    {
        if (!IsSupported(season))
        {
            return SeasonError(season);
        }

        var normalized = stat.Trim().ToLowerInvariant();

        if (!LeaderStats.Contains(normalized))
        {
            return new { error = $"Unknown stat '{stat}'. Use one of: {string.Join(", ", LeaderStats)}." };
        }

        var result = await _players.SearchAsync(new PlayerListQuery
        {
            Season = season,
            SortBy = normalized,
            Descending = true,
            MinGames = 40,
            PageSize = Math.Clamp(top, 1, 10)
        }, ct);

        return result.Items;
    }

    [Description("Returns the standings of one season, ranked by win percentage.")]
    public async Task<object> GetStandings(
        [Description("Season start year: 2022, 2023 or 2024.")] int season,
        [Description("'East' or 'West'; leave empty for the whole league.")] string? conference = null,
        CancellationToken ct = default)
    {
        if (!IsSupported(season))
        {
            return SeasonError(season);
        }

        var filter = string.IsNullOrWhiteSpace(conference) ? null : conference.Trim();

        return await _teams.GetStandingsAsync(season, filter, ct);
    }

    private static bool IsSupported(int season)
        => season is >= SupportedSeasons.Min and <= SupportedSeasons.Max;

    private static object SeasonError(int season)
        => new { error = $"Season {season} is not available. Use {SupportedSeasons.Min} to {SupportedSeasons.Max}." };
}