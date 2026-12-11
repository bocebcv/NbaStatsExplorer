import { useEffect, useState } from "react";
import { getComparison, getPlayers } from "./api";
import ComparisonTable from "./ComparisonTable";
import ComparisonChart from "./ComparisonChart";
import { Link } from "react-router-dom";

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

// The API compares between 2 and 4 players.
const MIN_COMPARE = 2;
const MAX_COMPARE = 4;

function PlayersPage({ season }) {
  const [players, setPlayers] = useState([]);
  const [search, setSearch] = useState("");
  const [sortBy, setSortBy] = useState("points");
  const [descending, setDescending] = useState(true);
  const [selectedIds, setSelectedIds] = useState([]);
  const [comparison, setComparison] = useState(null);
  const [compareError, setCompareError] = useState(null);
  const [error, setError] = useState(null);

  // Reload the list whenever the season, the search text or the sorting changes.
  useEffect(() => {
    let cancelled = false;

    getPlayers({ season, pageSize: 20, search, sortBy, descending })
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
  }, [season, search, sortBy, descending]);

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

  function toggleSelected(id) {
    if (selectedIds.includes(id)) {
      // Build a new array without this id (never modify state in place).
      setSelectedIds(selectedIds.filter((selectedId) => selectedId !== id));
    } else {
      setSelectedIds([...selectedIds, id]);
    }
  }

  async function handleCompare() {
    try {
      setCompareError(null);
      const result = await getComparison({ playerIds: selectedIds, season });
      setComparison(result);
    } catch (err) {
      setCompareError(err.message);
    }
  }

  return (
    <div>
      <h1>
        NBA Stats - Season {season}-{String(season + 1).slice(2)}
      </h1>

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
            <th></th>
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
          {players.map((p) => {
            const isSelected = selectedIds.includes(p.id);

            return (
              <tr key={p.id}>
                <td>
                  <input
                    type="checkbox"
                    checked={isSelected}
                    disabled={!isSelected && selectedIds.length >= MAX_COMPARE}
                    onChange={() => toggleSelected(p.id)}
                  />
                </td>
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
            );
          })}
        </tbody>
      </table>

      <p>
        Selected: {selectedIds.length} / {MAX_COMPARE}
      </p>

      <button disabled={selectedIds.length < MIN_COMPARE} onClick={handleCompare}>
        Compare
      </button>

      {compareError && <p>Error: {compareError}</p>}

      {comparison && (
        <>
          <ComparisonTable comparison={comparison} />
          <ComparisonChart players={comparison.players} />
        </>
      )}
    </div>
  );
}

export default PlayersPage;