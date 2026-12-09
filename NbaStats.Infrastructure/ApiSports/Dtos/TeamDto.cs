namespace NbaStats.Infrastructure.ApiSports.Dtos;

public class TeamDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Nickname { get; set; }
    public string? Code { get; set; }
    public string? City { get; set; }
    public string? Logo { get; set; }
    public bool NbaFranchise { get; set; }

    public bool AllStar { get; set; }
    public TeamLeaguesDto? Leagues { get; set; }
}

public class TeamLeaguesDto
{
    public TeamLeagueInfoDto? Standard { get; set; }
}

public class TeamLeagueInfoDto
{
    public string? Conference { get; set; }
    public string? Division { get; set; }
}