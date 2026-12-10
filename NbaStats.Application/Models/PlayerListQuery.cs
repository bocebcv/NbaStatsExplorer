namespace NbaStats.Application.Models;

public class PlayerListQuery
{
    public string? Search { get; set; }
    public int? TeamId { get; set; }
    public int Season { get; set; } = 2022;
    public int MinGames { get; set; } = 10;
    public string SortBy { get; set; } = "points";
    public bool Descending { get; set; } = true;
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}