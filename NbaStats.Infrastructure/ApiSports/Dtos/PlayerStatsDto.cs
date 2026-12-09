namespace NbaStats.Infrastructure.ApiSports.Dtos;

public class PlayerStatsDto
{
    public PlayerRefDto Player { get; set; } = new();
    public TeamRefDto Team { get; set; } = new();
    public GameRefDto Game { get; set; } = new();

    public int? Points { get; set; }
    public string? Pos { get; set; }
    public string? Min { get; set; }

    public int? Fgm { get; set; }
    public int? Fga { get; set; }
    public int? Tpm { get; set; }
    public int? Tpa { get; set; }
    public int? Ftm { get; set; }
    public int? Fta { get; set; }

    public int? OffReb { get; set; }
    public int? DefReb { get; set; }
    public int? TotReb { get; set; }

    public int? Assists { get; set; }
    public int? PFouls { get; set; }
    public int? Steals { get; set; }
    public int? Turnovers { get; set; }
    public int? Blocks { get; set; }

    public string? PlusMinus { get; set; }
    public string? Comment { get; set; }
}

public class PlayerRefDto
{
    public int Id { get; set; }
    public string Firstname { get; set; } = string.Empty;
    public string Lastname { get; set; } = string.Empty;
}

public class TeamRefDto
{
    public int Id { get; set; }
    public string? Name { get; set; }
}

public class GameRefDto
{
    public int Id { get; set; }
}