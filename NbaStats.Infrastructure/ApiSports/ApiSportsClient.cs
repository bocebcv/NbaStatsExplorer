using System.Net.Http.Json;
using System.Text.Json;
using NbaStats.Application.Abstractions;
using NbaStats.Domain.Entities;
using NbaStats.Infrastructure.ApiSports.Dtos;

namespace NbaStats.Infrastructure.ApiSports;

public class ApiSportsClient : INbaApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);


    // In api-sports, stage 2 marks the regular season.
    private const int RegularSeasonStage = 2;


    // NBA Cup finals are marked as regular season by the API, but they do not count
    // in the standings, so they are excluded by id.
    private static readonly HashSet<int> NbaCupFinalGameIds = [13779, 15347];
    private readonly HttpClient _http;

    public ApiSportsClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<IReadOnlyList<Team>> GetTeamsAsync(CancellationToken ct = default)
    {
        var teams = await GetAsync<TeamDto>("teams", ct);

        return teams
            .Where(t => t.NbaFranchise && !t.AllStar)
            .Select(t => new Team
            {
                Id = t.Id,
                Name = t.Name,
                Nickname = t.Nickname ?? string.Empty,
                Code = t.Code ?? string.Empty,
                City = t.City ?? string.Empty,
                LogoUrl = t.Logo,
                Conference = t.Leagues?.Standard?.Conference,
                Division = t.Leagues?.Standard?.Division
            })
            .ToList();
    }

    public async Task<IReadOnlyList<PlayerGameStats>> GetTeamGameStatsAsync(
        int teamId, int season, CancellationToken ct = default)
    {
        var rows = await GetAsync<PlayerStatsDto>(
            $"players/statistics?team={teamId}&season={season}", ct);

        return rows
            .Where(s => s.Points.HasValue && !string.IsNullOrWhiteSpace(s.Min))
            .Select(s => new PlayerGameStats
            {
                PlayerId = s.Player.Id,
                Player = new Player
                {
                    Id = s.Player.Id,
                    FirstName = s.Player.Firstname,
                    LastName = s.Player.Lastname
                },
                TeamId = s.Team.Id,
                GameId = s.Game.Id,
                Season = season,
                Position = s.Pos,
                Minutes = ParseMinutes(s.Min),
                Points = s.Points ?? 0,
                Fgm = s.Fgm ?? 0,
                Fga = s.Fga ?? 0,
                Tpm = s.Tpm ?? 0,
                Tpa = s.Tpa ?? 0,
                Ftm = s.Ftm ?? 0,
                Fta = s.Fta ?? 0,
                OffReb = s.OffReb ?? 0,
                DefReb = s.DefReb ?? 0,
                TotReb = s.TotReb ?? 0,
                Assists = s.Assists ?? 0,
                PFouls = s.PFouls ?? 0,
                Steals = s.Steals ?? 0,
                Turnovers = s.Turnovers ?? 0,
                Blocks = s.Blocks ?? 0,
                PlusMinus = ParsePlusMinus(s.PlusMinus)
            })
            .ToList();
    }

    public async Task<IReadOnlySet<int>> GetRegularSeasonGameIdsAsync(
    int season, CancellationToken ct = default)
    {
        var games = await GetAsync<GameDto>($"games?league=standard&season={season}", ct);

        return games
            .Where(g => g.Stage == RegularSeasonStage && !NbaCupFinalGameIds.Contains(g.Id))
            .Select(g => g.Id)
            .ToHashSet();
    }
    private async Task<List<T>> GetAsync<T>(string url, CancellationToken ct)
    {
        using var httpResponse = await _http.GetAsync(url, ct);
        httpResponse.EnsureSuccessStatusCode();

        var body = await httpResponse.Content.ReadFromJsonAsync<ApiResponse<T>>(JsonOptions, ct)
                   ?? throw new InvalidOperationException("Empty response from API.");

        var errors = body.Errors;
        var hasErrors = errors.ValueKind == JsonValueKind.Object
            ? errors.EnumerateObject().Any()
            : errors.ValueKind == JsonValueKind.Array && errors.GetArrayLength() > 0;

        if (hasErrors)
        {
            throw new InvalidOperationException($"API returned errors: {errors}");
        }

        return body.Response;
    }

    private static int ParseMinutes(string? min)
    {
        if (string.IsNullOrWhiteSpace(min)) return 0;
        var part = min.Split(':')[0];
        return int.TryParse(part, out var minutes) ? minutes : 0;
    }

    private static int ParsePlusMinus(string? value)
        => int.TryParse(value, out var result) ? result : 0;
}