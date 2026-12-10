namespace NbaStats.Application.Models;

public record PlayerSummaryDto(
    int Id,
    string FirstName,
    string LastName,
    int Season,
    int GamesPlayed,
    double MinutesPerGame,
    double PointsPerGame,
    double ReboundsPerGame,
    double AssistsPerGame,
    double StealsPerGame,
    double BlocksPerGame,
    double TurnoversPerGame,
    double FieldGoalPct,
    double ThreePointPct,
    double FreeThrowPct);