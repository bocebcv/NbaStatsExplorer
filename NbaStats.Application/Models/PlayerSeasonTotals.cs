namespace NbaStats.Application.Models;

public record PlayerSeasonTotals(
    int PlayerId,
    string FirstName,
    string LastName,
    int Season,
    int Games,
    int Minutes,
    int Points,
    int Rebounds,
    int Assists,
    int Steals,
    int Blocks,
    int Turnovers,
    int Fgm,
    int Fga,
    int Tpm,
    int Tpa,
    int Ftm,
    int Fta);