import { BrowserRouter, NavLink, Route, Routes } from "react-router-dom";
import PlayersPage from "./PlayersPage";
import StandingsPage from "./StandingsPage";

function App() {
  return (
    <BrowserRouter>
      <nav>
        <NavLink to="/">Players</NavLink>
        {" | "}
        <NavLink to="/standings">Standings</NavLink>
      </nav>

      <Routes>
        <Route path="/" element={<PlayersPage />} />
        <Route path="/standings" element={<StandingsPage />} />
      </Routes>
    </BrowserRouter>
  );
}

export default App;