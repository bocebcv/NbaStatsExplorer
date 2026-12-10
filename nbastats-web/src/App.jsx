import { useEffect, useState } from "react";
import { getPlayers } from "./api";

// Table headers; sortKey is the value the API accepts in the "sortBy" parameter.
const COLUMNS = [
  { label: "Player", sortKey: "name" },
  { label: "GP", sortKey: "games" },
  { label: "MIN", sortKey: "minutes" },
  { label: "PTS", sortKey: "points" },
  { label: "REB", sortKey: "rebounds" },
  { label: "AST", sortKey: "assists" },
  { label: "FG%", sortKey: "fg" },
  { label: "3P%", sortKey: "3p" },
  { label: "FT%", sortKey: "ft" },
];

function App() {
  const [players, setPlayers] = useState([]);
  const [search, setSearch] = useState("");
  const [sortBy, setSortBy] = useState("points");
  const [descending, setDescending] = useState(true);
  const [error, setError] = useState(null);

  // Reload the list whenever the search text or the sorting changes.
  useEffect(() => {
    let cancelled = false;

    getPlayers({ season: 2022, pageSize: 20, search, sortBy, descending })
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
  }, [search, sortBy, descending]);

  function handleSort(sortKey) {
    if (sortKey === sortBy) {
      // Same column clicked again: flip the direction.
      setDescending(!descending);
    } else {
      // New column: names start A-Z, numbers start with the highest value.
      setSortBy(sortKey);
      setDescending(sortKey !== "name");
    }
  }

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
            {COLUMNS.map((column) => (
              <th
                key={column.sortKey}
                onClick={() => handleSort(column.sortKey)}
                style={{ cursor: "pointer" }}
              >
                {column.label}
                {column.sortKey === sortBy && (descending ? " ▼" : " ▲")}
              </th>
            ))}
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