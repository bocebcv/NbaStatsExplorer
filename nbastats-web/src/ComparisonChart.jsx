import {
  Bar,
  BarChart,
  CartesianGrid,
  Legend,
  ResponsiveContainer,
  Tooltip,
  XAxis,
  YAxis,
} from "recharts";

// Counting stats shown on the chart. Percentages are left out on purpose:
// they are on a different scale (about 45) than steals or blocks (about 1).
const CHART_STATS = [
  { label: "PTS", field: "pointsPerGame" },
  { label: "REB", field: "reboundsPerGame" },
  { label: "AST", field: "assistsPerGame" },
  { label: "STL", field: "stealsPerGame" },
  { label: "BLK", field: "blocksPerGame" },
];

const COLORS = ["#2563eb", "#dc2626", "#16a34a", "#9333ea"];

function ComparisonChart({ players }) {
  // One row per stat, with one field per player: { stat: "PTS", "John Collins": 15.2, ... }
  const data = CHART_STATS.map((stat) => {
    const row = { stat: stat.label };

    players.forEach((p) => {
      row[`${p.firstName} ${p.lastName}`] = p[stat.field];
    });

    return row;
  });

  return (
    <div style={{ maxWidth: 800 }}>
      <h2>Per game averages</h2>

      <ResponsiveContainer width="100%" height={350}>
        <BarChart data={data}>
          <CartesianGrid strokeDasharray="3 3" />
          <XAxis dataKey="stat" />
          <YAxis />
          <Tooltip />
          <Legend />
          {players.map((p, index) => (
            <Bar
              key={p.id}
              dataKey={`${p.firstName} ${p.lastName}`}
              fill={COLORS[index % COLORS.length]}
            />
          ))}
        </BarChart>
      </ResponsiveContainer>
    </div>
  );
}

export default ComparisonChart;