namespace NbaStats.Domain.Entities;

public class Player
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    public ICollection<PlayerGameStats> GameStats { get; set; } = new List<PlayerGameStats>();
}