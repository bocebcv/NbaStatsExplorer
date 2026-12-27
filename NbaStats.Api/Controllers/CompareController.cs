using Microsoft.AspNetCore.Mvc;
using NbaStats.Application.Abstractions;
using NbaStats.Application.Models;
using System.ComponentModel.DataAnnotations;
using NbaStats.Application;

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
        [FromQuery, Range(SupportedSeasons.Min, SupportedSeasons.Max)] int season = SupportedSeasons.Default,
        CancellationToken ct = default)
    {
        // All players of this endpoint come from the same season.
        var entries = playerIds.Select(id => new ComparisonEntry(id, season)).ToList();

        var result = await _comparison.CompareAsync(entries, ct);
        return Ok(result);
    }
}