import { useEffect, useState } from "react";
import { getStandings } from "./api";
import { Link } from "react-router-dom";

function StandingsPage({ season }) {
  const [standings, setStandings] = useState([]);
  const [conference, setConference] = useState("All");
  const [error, setError] = useState(null);

  // Load the standings when the page is shown or the season changes.
  useEffect(() => {
    let cancelled = false;

    getStandings({ season })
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
  }, [season]);

  // Derived data: not stored in state, recalculated on every render.
  const visibleTeams =
    conference === "All"
      ? standings
      : standings.filter((team) => team.conference === conference);

  return (
    <div>
      <h1>
        Standings - Season {season}-{String(season + 1).slice(2)}
      </h1>

      <label>
        Conference:{" "}
        <select value={conference} onChange={(e) => setConference(e.target.value)}>
          <option value="All">All</option>
          <option value="East">East</option>
          <option value="West">West</option>
        </select>
      </label>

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
          {visibleTeams.map((team, index) => (
            <tr key={team.teamId}>
              {/* Overall rank for "All", position inside the conference otherwise. */}
              <td>{conference === "All" ? team.rank : index + 1}</td>
              <td>
                <Link to={`/teams/${team.teamId}`}>{team.teamName}</Link>
              </td>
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