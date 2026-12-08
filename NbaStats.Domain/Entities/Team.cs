namespace NbaStats.Domain.Entities;

public class Team
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Nickname { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string? LogoUrl { get; set; }
    public string? Conference { get; set; }
    public string? Division { get; set; }

    public ICollection<PlayerGameStats> GameStats { get; set; } = new List<PlayerGameStats>();
}