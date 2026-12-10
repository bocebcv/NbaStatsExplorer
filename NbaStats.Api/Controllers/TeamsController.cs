using Microsoft.AspNetCore.Mvc;
using NbaStats.Application.Abstractions;
using NbaStats.Application.Models;

namespace NbaStats.Api.Controllers;

using System.ComponentModel.DataAnnotations;
using NbaStats.Application;


[ApiController]
[Route("api/teams")]
public class TeamsController : ControllerBase
{
    private readonly ITeamService _teams;

    public TeamsController(ITeamService teams)
    {
        _teams = teams;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TeamSummaryDto>>> GetTeams(
        [FromQuery] string? conference,
        CancellationToken ct)
    {
        var teams = await _teams.GetTeamsAsync(conference, ct);
        return Ok(teams);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TeamDetailDto>> GetTeam(
     int id,
     [FromQuery, Range(SupportedSeasons.Min, SupportedSeasons.Max)] int season = SupportedSeasons.Default,
     CancellationToken ct = default)
    {
        var team = await _teams.GetTeamAsync(id, season, ct);
        return team is null ? NotFound() : Ok(team);
    }
}