using Microsoft.AspNetCore.Mvc;
using NbaStats.Application.Abstractions;
using NbaStats.Application.Models;

namespace NbaStats.Api.Controllers;

using System.ComponentModel.DataAnnotations;
using NbaStats.Application;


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
    [FromQuery, Range(SupportedSeasons.Min, SupportedSeasons.Max)] int season = SupportedSeasons.Default,
    [FromQuery] string? conference = null,
    CancellationToken ct = default)
    {
        var standings = await _teams.GetStandingsAsync(season, conference, ct);
        return Ok(standings);
    }
}