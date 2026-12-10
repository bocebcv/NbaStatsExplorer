namespace NbaStats.Infrastructure.ApiSports.Dtos;

public class GameDto
{
    public int Id { get; set; }

    // 1 = preseason, 2 = regular season (other values are not needed).
    public int? Stage { get; set; }
}