import { useEffect, useState } from "react";
import { getStandings } from "./api";

const SEASON = 2022;

function StandingsPage() {
  const [standings, setStandings] = useState([]);
  const [error, setError] = useState(null);

  // Load the standings once, when the page is first shown.
  useEffect(() => {
    let cancelled = false;

    getStandings({ season: SEASON })
      .then((data) => {
        if (!cancelled) {
          setStandings(data);
        }
      })
      .catch((err) => {
        if (!cancelled) {
          setError(err.message);
        }
      });

    return () => {
      cancelled = true;
    };
  }, []);

  return (
    <div>
      <h1>Standings - Season {SEASON}</h1>

      {error && <p>Error: {error}</p>}

      <table>
        <thead>
          <tr>
            <th>#</th>
            <th>Team</th>
            <th>Conf</th>
            <th>Div</th>
            <th>W</th>
            <th>L</th>
            <th>WIN%</th>
            <th>PPG</th>
            <th>OPP PPG</th>
          </tr>
        </thead>
        <tbody>
          {standings.map((team) => (
            <tr key={team.teamId}>
              <td>{team.rank}</td>
              <td>{team.teamName}</td>
              <td>{team.conference}</td>
              <td>{team.division}</td>
              <td>{team.wins}</td>
              <td>{team.losses}</td>
              <td>{team.winPct}</td>
              <td>{team.pointsPerGame}</td>
              <td>{team.opponentPointsPerGame}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

export default StandingsPage;