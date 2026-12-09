using Microsoft.AspNetCore.Mvc;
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
        [FromQuery] int season = 2022,
        [FromQuery] int maxTeams = 5,
        CancellationToken ct = default)
    {
        if (season is < 2022 or > 2024)
        {
            return BadRequest("Free plan supports seasons 2022 to 2024.");
        }

        if (maxTeams is < 1 or > 30)
        {
            return BadRequest("maxTeams must be between 1 and 30.");
        }

        var result = await _syncService.SyncAsync(season, maxTeams, ct);
        return Ok(result);
    }
}