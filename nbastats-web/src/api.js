// Base address of the NbaStats API (the "https" launch profile).
const API_URL = "https://localhost:7121";

export async function getPlayers({ season, page, pageSize, search, sortBy, descending }) {
  const params = new URLSearchParams({ season, page, pageSize, sortBy, descending });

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


export async function getTeam({ id, season }) {
  const response = await fetch(`${API_URL}/api/teams/${id}?season=${season}`);

  if (response.status === 404) {
    throw new Error("No data for this team in the selected season.");
  }

  if (!response.ok) {
    throw new Error(`Request failed with status ${response.status}`);
  }

  return response.json();
}

export async function getPlayer({ id, season }) {
  const response = await fetch(`${API_URL}/api/players/${id}?season=${season}`);

  if (response.status === 404) {
    throw new Error("No data for this player in the selected season.");
  }

  if (!response.ok) {
    throw new Error(`Request failed with status ${response.status}`);
  }

  return response.json();
}

export async function getPlayerGames({ id, season }) {
  const response = await fetch(`${API_URL}/api/players/${id}/games?season=${season}`);

  if (response.status === 404) {
    throw new Error("No data for this player in the selected season.");
  }

  if (!response.ok) {
    throw new Error(`Request failed with status ${response.status}`);
  }

  return response.json();
}

export async function getLeaders({ stat, season }) {
  const params = new URLSearchParams({ stat, season, top: 10 });
  const response = await fetch(`${API_URL}/api/leaders?${params}`);

  if (!response.ok) {
    throw new Error(`Request failed with status ${response.status}`);
  }

  return response.json();
}

export async function sendChat(messages) {
  const response = await fetch(`${API_URL}/api/chat`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    // The API accepts at most 20 messages, so only the latest part of a long chat is sent.
    body: JSON.stringify({ messages: messages.slice(-20) }),
  });

  if (!response.ok) {
    // Error responses are ProblemDetails; show their detail or title when available.
    const problem = await response.json().catch(() => null);
    throw new Error(problem?.detail ?? problem?.title ?? `Request failed with status ${response.status}`);
  }

  return response.json();
}