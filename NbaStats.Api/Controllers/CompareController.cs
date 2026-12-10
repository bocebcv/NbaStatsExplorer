using Microsoft.AspNetCore.Mvc;
using NbaStats.Application.Abstractions;
using NbaStats.Application.Exceptions;
using NbaStats.Application.Models;

namespace NbaStats.Api.Controllers;

[ApiController]
[Route("api/compare")]
public class CompareController : ControllerBase
{
    private readonly IComparisonService _comparison;

    public CompareController(IComparisonService comparison)
    {
        _comparison = comparison;
    }

    [HttpGet]
    public async Task<ActionResult<ComparisonResult>> Compare(
        [FromQuery] int[] playerIds,
        [FromQuery] int season = 2022,
        CancellationToken ct = default)
    {
        try
        {
            var result = await _comparison.CompareAsync(playerIds, season, ct);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (PlayerNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
}