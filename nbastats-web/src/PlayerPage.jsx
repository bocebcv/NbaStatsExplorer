import { useEffect, useState } from "react";
import { useNavigate, useParams } from "react-router-dom";
import {
  CartesianGrid,
  Line,
  LineChart,
  ReferenceLine,
  ResponsiveContainer,
  Tooltip,
  XAxis,
  YAxis,
} from "recharts";
import { getPlayer, getPlayerGames } from "./api";

// Statistics that can be shown on the chart; field is the property of a game row.
const CHART_STATS = [
  { label: "Points", field: "points" },
  { label: "Rebounds", field: "rebounds" },
  { label: "Assists", field: "assists" },
];

function PlayerPage({ season }) {
  const { id } = useParams();
  const navigate = useNavigate();

  const [summary, setSummary] = useState(null);
  const [games, setGames] = useState([]);
  const [statField, setStatField] = useState("points");
  const [error, setError] = useState(null);

  useEffect(() => {
    let cancelled = false;

    // Both requests run at the same time; the results arrive together.
    Promise.all([getPlayer({ id, season }), getPlayerGames({ id, season })])
      .then(([playerSummary, gameLog]) => {
        if (!cancelled) {
          setSummary(playerSummary);
          setGames(gameLog);
          setError(null);
        }
      })
      .catch((err) => {
        if (!cancelled) {
          setSummary(null);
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
          <button className="link-button" onClick={() => navigate(-1)}>
            &larr; Back
          </button>
        </p>
        <p>Error: {error}</p>
      </div>
    );
  }

  if (!summary) {
    return <p>Loading...</p>;
  }

  const tiles = [
    { label: "GP", value: summary.gamesPlayed },
    { label: "MIN", value: summary.minutesPerGame },
    { label: "PTS", value: summary.pointsPerGame },
    { label: "REB", value: summary.reboundsPerGame },
    { label: "AST", value: summary.assistsPerGame },
    { label: "STL", value: summary.stealsPerGame },
    { label: "BLK", value: summary.blocksPerGame },
    { label: "TOV", value: summary.turnoversPerGame },
    { label: "FG%", value: summary.fieldGoalPct },
    { label: "3P%", value: summary.threePointPct },
    { label: "FT%", value: summary.freeThrowPct },
  ];

  const selectedStat = CHART_STATS.find((s) => s.field === statField);

  // Average of the selected statistic over the games shown on the chart.
  const average = games.length
    ? Math.round((games.reduce((sum, g) => sum + g[statField], 0) / games.length) * 10) / 10
    : 0;

  return (
    <div>
      <p>
        <button className="link-button" onClick={() => navigate(-1)}>
          &larr; Back
        </button>
      </p>

      <h1>
        {summary.firstName} {summary.lastName}
      </h1>
      <p>
        Season {season}-{String(season + 1).slice(2)} averages
      </p>

      <div className="stat-tiles">
        {tiles.map((tile) => (
          <div key={tile.label} className="stat-tile">
            <div className="stat-tile-value">{tile.value}</div>
            <div className="stat-tile-label">{tile.label}</div>
          </div>
        ))}
      </div>

      <h2>Game by game</h2>

      <label>
        Statistic:{" "}
        <select value={statField} onChange={(e) => setStatField(e.target.value)}>
          {CHART_STATS.map((s) => (
            <option key={s.field} value={s.field}>
              {s.label}
            </option>
          ))}
        </select>
      </label>

      <div style={{ maxWidth: 900, marginTop: "1rem" }}>
        <ResponsiveContainer width="100%" height={350}>
          <LineChart data={games}>
            <CartesianGrid strokeDasharray="3 3" />
            <XAxis dataKey="gameNumber" label={{ value: "Game", position: "insideBottom", offset: -5 }} />
            <YAxis />
            <Tooltip />
            <ReferenceLine
              y={average}
              stroke="#dc2626"
              strokeDasharray="5 5"
              label={{ value: `Avg ${average}`, position: "insideTopRight" }}
            />
            <Line
              type="monotone"
              dataKey={statField}
              name={selectedStat.label}
              stroke="#2563eb"
              dot={false}
              strokeWidth={2}
            />
          </LineChart>
        </ResponsiveContainer>
      </div>
    </div>
  );
}

export default PlayerPage;