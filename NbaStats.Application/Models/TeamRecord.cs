namespace NbaStats.Application.Models;

public record TeamRecord(int TeamId, int Wins, int Losses, int PointsFor, int PointsAgainst)
{
    public int Games => Wins + Losses;
}