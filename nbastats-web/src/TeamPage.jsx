import { useEffect, useState } from "react";
import { Link, useParams } from "react-router-dom";
import { getTeam } from "./api";

function TeamPage({ season }) {
  // The ":id" part of the route /teams/:id.
  const { id } = useParams();

  const [data, setData] = useState(null);
  const [error, setError] = useState(null);

  useEffect(() => {
    let cancelled = false;

    getTeam({ id, season })
      .then((result) => {
        if (!cancelled) {
          setData(result);
          setError(null);
        }
      })
      .catch((err) => {
        if (!cancelled) {
          setData(null);
          setError(err.message);
        }
      });

    return () => {
      cancelled = true;
    };
  }, [id, season]);

  if (error) {
    return (
      <div>
        <p>
          <Link to="/standings">&larr; Back to standings</Link>
        </p>
        <p>Error: {error}</p>
      </div>
    );
  }

  if (!data) {
    return <p>Loading...</p>;
  }

  const { team, roster } = data;

  return (
    <div>
      <p>
        <Link to="/standings">&larr; Back to standings</Link>
      </p>

      <div className="team-header">
        {team.logoUrl && <img src={team.logoUrl} alt={`${team.name} logo`} height="80" />}
        <div>
          <h1>{team.name}</h1>
          <p>
            {team.city} | {team.conference} Conference, {team.division} Division | Season{" "}
            {season}-{String(season + 1).slice(2)}
          </p>
        </div>
      </div>

      <h2>Roster</h2>

      <table>
        <thead>
          <tr>
            <th>Player</th>
            <th>GP</th>
            <th>MIN</th>
            <th>PTS</th>
            <th>REB</th>
            <th>AST</th>
            <th>FG%</th>
            <th>3P%</th>
            <th>FT%</th>
          </tr>
        </thead>
        <tbody>
          {roster.map((p) => (
            <tr key={p.id}>
              <td>
                  <Link to={`/players/${p.id}`}>
                    {p.firstName} {p.lastName}
                  </Link>
              </td>
              <td>{p.gamesPlayed}</td>
              <td>{p.minutesPerGame}</td>
              <td>{p.pointsPerGame}</td>
              <td>{p.reboundsPerGame}</td>
              <td>{p.assistsPerGame}</td>
              <td>{p.fieldGoalPct}</td>
              <td>{p.threePointPct}</td>
              <td>{p.freeThrowPct}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

export default TeamPage;