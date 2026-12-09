namespace NbaStats.Infrastructure.ApiSports;

public class ApiSportsSettings
{
    public const string SectionName = "ApiSports";

    public string BaseUrl { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
}