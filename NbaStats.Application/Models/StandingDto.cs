namespace NbaStats.Application.Models;

public record StandingDto(
    int Rank,
    int TeamId,
    string TeamName,
    string Code,
    string? Conference,
    string? Division,
    int Wins,
    int Losses,
    double WinPct,
    double PointsPerGame,
    double OpponentPointsPerGame);