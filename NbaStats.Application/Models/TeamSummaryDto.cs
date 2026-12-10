namespace NbaStats.Application.Models;

public record TeamSummaryDto(
    int Id,
    string Name,
    string Nickname,
    string Code,
    string City,
    string? LogoUrl,
    string? Conference,
    string? Division);