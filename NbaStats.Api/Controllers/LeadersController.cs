using Microsoft.AspNetCore.Mvc;
using NbaStats.Application.Abstractions;
using NbaStats.Application.Models;

namespace NbaStats.Api.Controllers;

[ApiController]
[Route("api/leaders")]
public class LeadersController : ControllerBase
{
    private static readonly string[] AllowedStats =
        ["points", "rebounds", "assists", "steals", "blocks", "minutes", "fg", "3p", "ft"];

    private readonly IPlayerService _players;

    public LeadersController(IPlayerService players)
    {
        _players = players;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PlayerSummaryDto>>> GetLeaders(
        [FromQuery] string stat = "points",
        [FromQuery] int season = 2022,
        [FromQuery] int top = 10,
        [FromQuery] int minGames = 40,
        CancellationToken ct = default)
    {
        if (!AllowedStats.Contains(stat.ToLowerInvariant()))
        {
            return BadRequest($"Unknown stat '{stat}'. Allowed: {string.Join(", ", AllowedStats)}.");
        }

        var result = await _players.SearchAsync(new PlayerListQuery
        {
            Season = season,
            SortBy = stat,
            Descending = true,
            PageSize = Math.Clamp(top, 1, 50),
            MinGames = minGames
        }, ct);

        return Ok(result.Items);
    }
}