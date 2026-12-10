namespace NbaStats.Application.Models;

public record TeamDetailDto(TeamSummaryDto Team, IReadOnlyList<PlayerSummaryDto> Roster);