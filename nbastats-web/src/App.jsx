import { useState } from "react";
import { BrowserRouter, NavLink, Route, Routes } from "react-router-dom";
import PlayersPage from "./PlayersPage";
import StandingsPage from "./StandingsPage";
import TeamPage from "./TeamPage";
import PlayerPage from "./PlayerPage";
import LeadersPage from "./LeadersPage";
import ChatWidget from "./ChatWidget";

// Seasons available on the free api-sports plan (2022 means the 2022-23 season).
const SEASONS = [2024, 2023, 2022];

function App() {
  const [season, setSeason] = useState(2022);

  return (
    <BrowserRouter>
      <nav>
        <NavLink to="/">Players</NavLink>
        <NavLink to="/standings">Standings</NavLink>
        <NavLink to="/leaders">Leaders</NavLink>

        <label className="season-picker">
          Season:{" "}
          <select value={season} onChange={(e) => setSeason(Number(e.target.value))}>
            {SEASONS.map((s) => (
              <option key={s} value={s}>
                {s}-{String(s + 1).slice(2)}
              </option>
            ))}
          </select>
        </label>
      </nav>

      {/* A new key remounts the page, which clears its selection and comparison. */}
      <Routes>
        <Route path="/" element={<PlayersPage key={season} season={season} />} />
        <Route path="/standings" element={<StandingsPage key={season} season={season} />} />
        <Route path="/leaders" element={<LeadersPage key={season} season={season} />} />
        <Route path="/teams/:id" element={<TeamPage key={season} season={season} />} />
        <Route path="/players/:id" element={<PlayerPage key={season} season={season} />} />
      </Routes>

      {/* Outside the routes, so it stays on every page and keeps the conversation. */}
      <ChatWidget />
    </BrowserRouter>
  );
}

export default App;