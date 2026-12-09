using System.Text.Json;

namespace NbaStats.Infrastructure.ApiSports.Dtos;

public class ApiResponse<T>
{
    public string? Get { get; set; }
    public int Results { get; set; }
    public JsonElement Errors { get; set; }
    public List<T> Response { get; set; } = new();
}