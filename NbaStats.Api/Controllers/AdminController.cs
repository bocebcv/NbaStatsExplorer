using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using NbaStats.Application;
using NbaStats.Application.Abstractions;

namespace NbaStats.Api.Controllers;

[ApiController]
[Route("api/admin")]
public class AdminController : ControllerBase
{
    private readonly IDataSyncService _syncService;

    public AdminController(IDataSyncService syncService)
    {
        _syncService = syncService;
    }

    [HttpPost("sync")]
    public async Task<IActionResult> Sync(
        [FromQuery, Range(SupportedSeasons.Min, SupportedSeasons.Max)] int season = SupportedSeasons.Default,
        [FromQuery, Range(1, 30)] int maxTeams = 5,
        CancellationToken ct = default)
    {
        var result = await _syncService.SyncAsync(season, maxTeams, ct);
        return Ok(result);
    }
}