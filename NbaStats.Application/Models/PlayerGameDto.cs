namespace NbaStats.Application.Models;

// One row of a player's game log. GameNumber is the order of the game within the season.
public record PlayerGameDto(
    int GameNumber,
    int GameId,
    int TeamId,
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
    int Fta,
    int PlusMinus);