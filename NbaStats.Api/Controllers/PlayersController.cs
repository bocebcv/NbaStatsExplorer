using Microsoft.AspNetCore.Mvc;
using NbaStats.Application.Abstractions;
using NbaStats.Application.Models;


using System.ComponentModel.DataAnnotations;
using NbaStats.Application;

namespace NbaStats.Api.Controllers;

[ApiController]
[Route("api/players")]
public class PlayersController : ControllerBase
{
    private readonly IPlayerService _players;

    public PlayersController(IPlayerService players)
    {
        _players = players;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<PlayerSummaryDto>>> Search(
        [FromQuery] PlayerListQuery query,
        CancellationToken ct)
    {
        var result = await _players.SearchAsync(query, ct);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PlayerSummaryDto>> GetById(
      int id,
      [FromQuery, Range(SupportedSeasons.Min, SupportedSeasons.Max)] int season = SupportedSeasons.Default,
      CancellationToken ct = default)
    {
        var player = await _players.GetSummaryAsync(id, season, ct);
        return player is null ? NotFound() : Ok(player);
    }


    [HttpGet("{id:int}/games")]
    public async Task<ActionResult<IReadOnlyList<PlayerGameDto>>> GetGames(
        int id,
        [FromQuery, Range(SupportedSeasons.Min, SupportedSeasons.Max)] int season = SupportedSeasons.Default,
        CancellationToken ct = default)
    {
        var games = await _players.GetGameLogAsync(id, season, ct);
        return games.Count == 0 ? NotFound() : Ok(games);
    }

}