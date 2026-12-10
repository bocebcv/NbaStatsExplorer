using System.ComponentModel.DataAnnotations;

namespace NbaStats.Application.Models;

public class PlayerListQuery
{
    [StringLength(50)]
    public string? Search { get; set; }

    [Range(1, int.MaxValue)]
    public int? TeamId { get; set; }

    [Range(SupportedSeasons.Min, SupportedSeasons.Max)]
    public int Season { get; set; } = SupportedSeasons.Default;

    [Range(0, 82)]
    public int MinGames { get; set; } = 10;

    [AllowedValues("points", "rebounds", "assists", "steals", "blocks", "turnovers",
        "minutes", "games", "fg", "3p", "ft", "name")]
    public string SortBy { get; set; } = "points";

    public bool Descending { get; set; } = true;

    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 20;
}