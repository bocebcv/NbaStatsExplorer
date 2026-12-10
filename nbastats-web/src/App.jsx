import { useEffect, useState } from "react";
import { getPlayers } from "./api";

function App() {
  const [players, setPlayers] = useState([]);
  const [search, setSearch] = useState("");
  const [error, setError] = useState(null);

  // Reload the list whenever the search text changes.
  useEffect(() => {
    let cancelled = false;

    getPlayers({ season: 2022, pageSize: 20, search })
      .then((data) => {
        if (!cancelled) {
          setPlayers(data.items);
          setError(null);
        }
      })
      .catch((err) => {
        if (!cancelled) {
          setError(err.message);
        }
      });

    // Cleanup: ignore the response of an outdated request.
    return () => {
      cancelled = true;
    };
  }, [search]);

  return (
    <div>
      <h1>NBA Stats - Season 2022</h1>

      <input
        type="text"
        placeholder="Search player by name..."
        value={search}
        onChange={(e) => setSearch(e.target.value)}
      />

      {error && <p>Error: {error}</p>}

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
          {players.map((p) => (
            <tr key={p.id}>
              <td>
                {p.firstName} {p.lastName}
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

export default App;