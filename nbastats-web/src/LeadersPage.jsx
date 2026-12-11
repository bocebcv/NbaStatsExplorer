import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { getLeaders } from "./api";

// stat is the value the API accepts; field is the property of a player in the response.
const STATS = [
  { stat: "points", label: "Points per game", field: "pointsPerGame" },
  { stat: "rebounds", label: "Rebounds per game", field: "reboundsPerGame" },
  { stat: "assists", label: "Assists per game", field: "assistsPerGame" },
  { stat: "steals", label: "Steals per game", field: "stealsPerGame" },
  { stat: "blocks", label: "Blocks per game", field: "blocksPerGame" },
  { stat: "minutes", label: "Minutes per game", field: "minutesPerGame" },
  { stat: "fg", label: "Field goal %", field: "fieldGoalPct" },
  { stat: "3p", label: "3-point %", field: "threePointPct" },
  { stat: "ft", label: "Free throw %", field: "freeThrowPct" },
];

function LeadersPage({ season }) {
  const [stat, setStat] = useState("points");
  const [leaders, setLeaders] = useState([]);
  const [error, setError] = useState(null);

  useEffect(() => {
    let cancelled = false;

    getLeaders({ stat, season })
      .then((data) => {
        if (!cancelled) {
          setLeaders(data);
          setError(null);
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
  }, [stat, season]);

  const selected = STATS.find((s) => s.stat === stat);

  return (
    <div>
      <h1>
        League leaders - Season {season}-{String(season + 1).slice(2)}
      </h1>

      <label>
        Statistic:{" "}
        <select value={stat} onChange={(e) => setStat(e.target.value)}>
          {STATS.map((s) => (
            <option key={s.stat} value={s.stat}>
              {s.label}
            </option>
          ))}
        </select>
      </label>

      <p>Only players with at least 40 games are included.</p>

      {error && <p>Error: {error}</p>}

      <table>
        <thead>
          <tr>
            <th>#</th>
            <th>Player</th>
            <th>GP</th>
            <th className="highlight">{selected.label}</th>
          </tr>
        </thead>
        <tbody>
          {leaders.map((p, index) => (
            <tr key={p.id}>
              <td>{index + 1}</td>
              <td>
                <Link to={`/players/${p.id}`}>
                  {p.firstName} {p.lastName}
                </Link>
              </td>
              <td>{p.gamesPlayed}</td>
              <td className="highlight">{p[selected.field]}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

export default LeadersPage;