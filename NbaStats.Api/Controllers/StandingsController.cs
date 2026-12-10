using Microsoft.AspNetCore.Mvc;
using NbaStats.Application.Abstractions;
using NbaStats.Application.Models;

namespace NbaStats.Api.Controllers;

[ApiController]
[Route("api/standings")]
public class StandingsController : ControllerBase
{
    private readonly ITeamService _teams;

    public StandingsController(ITeamService teams)
    {
        _teams = teams;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<StandingDto>>> GetStandings(
        [FromQuery] int season = 2022,
        [FromQuery] string? conference = null,
        CancellationToken ct = default)
    {
        var standings = await _teams.GetStandingsAsync(season, conference, ct);
        return Ok(standings);
    }
}