// Base address of the NbaStats API (the "https" launch profile).
const API_URL = "https://localhost:7121";

export async function getPlayers({ season, pageSize, search, sortBy, descending }) {
  const params = new URLSearchParams({ season, pageSize, sortBy, descending });

  // Only send the search term when the user typed something.
  if (search) {
    params.set("search", search);
  }

  const response = await fetch(`${API_URL}/api/players?${params}`);

  if (!response.ok) {
    throw new Error(`Request failed with status ${response.status}`);
  }

  return response.json();
}

export async function getComparison({ playerIds, season }) {
  const params = new URLSearchParams({ season });

  // The API expects one "playerIds" entry per player.
  playerIds.forEach((id) => params.append("playerIds", id));

  const response = await fetch(`${API_URL}/api/compare?${params}`);

  if (!response.ok) {
    throw new Error(`Request failed with status ${response.status}`);
  }

  return response.json();
}
export async function getStandings({ season }) {
  const response = await fetch(`${API_URL}/api/standings?season=${season}`);

  if (!response.ok) {
    throw new Error(`Request failed with status ${response.status}`);
  }

  return response.json();
}