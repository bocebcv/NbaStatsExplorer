import { useEffect, useState } from "react";
import { getPlayers } from "./api";

function App() {
  const [players, setPlayers] = useState([]);
  const [error, setError] = useState(null);

  // Runs once after the first render: load the top 10 players of season 2022.
  useEffect(() => {
    getPlayers({ season: 2022, pageSize: 10 })
      .then((data) => setPlayers(data.items))
      .catch((err) => setError(err.message));
  }, []);

  if (error) {
    return <p>Error: {error}</p>;
  }

  return (
    <div>
      <h1>NBA Stats</h1>
      <ul>
        {players.map((p) => (
          <li key={p.id}>
            {p.firstName} {p.lastName} - {p.pointsPerGame} PPG
          </li>
        ))}
      </ul>
    </div>
  );
}

export default App;