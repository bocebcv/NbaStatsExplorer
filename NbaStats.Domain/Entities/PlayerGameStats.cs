namespace NbaStats.Domain.Entities;

public class PlayerGameStats
{
    public int Id { get; set; }

    public int PlayerId { get; set; }
    public Player Player { get; set; } = null!;

    public int TeamId { get; set; }
    public Team Team { get; set; } = null!;

    public int GameId { get; set; }
    public int Season { get; set; }

    public string? Position { get; set; }
    public int Minutes { get; set; }
    public int Points { get; set; }

    public int Fgm { get; set; }
    public int Fga { get; set; }
    public int Tpm { get; set; }
    public int Tpa { get; set; }
    public int Ftm { get; set; }
    public int Fta { get; set; }

    public int OffReb { get; set; }
    public int DefReb { get; set; }
    public int TotReb { get; set; }

    public int Assists { get; set; }
    public int PFouls { get; set; }
    public int Steals { get; set; }
    public int Turnovers { get; set; }
    public int Blocks { get; set; }
    public int PlusMinus { get; set; }
}