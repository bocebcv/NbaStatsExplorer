using NbaStats.Application.Models;

namespace NbaStats.Application.Calculations;

public static class StandingsCalculator
{
    public static IReadOnlyList<TeamRecord> Calculate(IEnumerable<GameScore> scores)
    {
        var table = new Dictionary<int, (int Wins, int Losses, int PointsFor, int PointsAgainst)>();

        void Record(GameScore team, GameScore opponent)
        {
            table.TryGetValue(team.TeamId, out var row);

            row.PointsFor += team.Points;
            row.PointsAgainst += opponent.Points;

            if (team.Points > opponent.Points)
            {
                row.Wins++;
            }
            else if (team.Points < opponent.Points)
            {
                row.Losses++;
            }

            table[team.TeamId] = row;
        }

        foreach (var game in scores.GroupBy(s => s.GameId))
        {
            var sides = game.ToList();

            // Count the game only if we have both teams.
            if (sides.Count != 2)
            {
                continue;
            }

            Record(sides[0], sides[1]);
            Record(sides[1], sides[0]);
        }

        return table
            .Select(kv => new TeamRecord(
                kv.Key,
                kv.Value.Wins,
                kv.Value.Losses,
                kv.Value.PointsFor,
                kv.Value.PointsAgainst))
            .ToList();
    }
}