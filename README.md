# NbaStats

A full-stack NBA statistics app inspired by basketball-reference.com. Search and sort players, compare them side by side, browse team standings, team rosters, player game logs and league leaders for three seasons. The data comes from the [api-sports NBA API](https://api-sports.io/documentation/nba/v2) and is stored locally in SQL Server, so the app never depends on the external API when you browse it.

Built as a portfolio project to show ASP.NET Core Web API fundamentals: layered architecture, Entity Framework Core, a typed HTTP client with resilience, validation, error handling, caching, logging, unit tests and a React frontend.

## Screenshots

| Players | Comparison |
|---|---|
| ![Players](docs/screenshots/players.png) | ![Comparison](docs/screenshots/comparison.png) |

| Standings | Team |
|---|---|
| ![Standings](docs/screenshots/standings.png) | ![Team](docs/screenshots/team.png) |

| Player | Leaders |
|---|---|
| ![Player](docs/screenshots/player.png) | ![Leaders](docs/screenshots/leaders.png) |

![Swagger](docs/screenshots/swagger.png)

## Features

- **Players:** search by name, sort by any statistic, paging.
- **Player page:** season averages and a game by game chart of points, rebounds or assists with the season average line.
- **Player comparison:** compare 2 to 4 players across 9 categories, with a category-wins summary and a bar chart.
- **Standings:** team records built from game results, filterable by conference.
- **Team page:** team details and roster with per game averages.
- **League leaders:** top 10 players per statistic.
- **Season picker:** seasons 2022-23, 2023-24 and 2024-25 in one place for every page.
- **Data sync:** an admin endpoint that imports one season from the external API.

## Tech stack

**Backend:** .NET 10, ASP.NET Core Web API, Entity Framework Core, SQL Server (LocalDB), Serilog, xUnit, Swagger UI
**Frontend:** React (Vite), React Router, Recharts

## Architecture

The solution is split into five projects with one-way dependencies:

| Project | Responsibility |
|---|---|
| `NbaStats.Domain` | Entities (`Team`, `Player`, `PlayerGameStats`). No dependencies. |
| `NbaStats.Application` | Interfaces, DTOs, pure calculations (averages, standings, player comparison) and the comparison service. |
| `NbaStats.Infrastructure` | EF Core `DbContext`, api-sports client, data sync, player and team services. |
| `NbaStats.Api` | Controllers, exception handling, Serilog, Swagger, DI composition. |
| `NbaStats.Tests` | xUnit unit tests for the calculations and the comparison service. |

Dependencies: `Application → Domain`, `Infrastructure → Application, Domain`, `Api → Application, Infrastructure`, `Tests → Application, Domain`. The React app lives in `nbastats-web`.

### Design decisions

- **Only game-level rows are stored.** Averages, shooting percentages and standings are calculated from the per-game rows instead of being stored, so there is a single source of truth.
- **Calculations are pure functions** in the Application layer (`StatsCalculator`, `StandingsCalculator`, `PlayerComparer`), which makes them easy to unit test without a database.
- **Resumable sync.** The free API plan allows 10 requests per minute and 100 per day. The sync pauses between calls, skips teams that are already imported and can be called repeatedly with `maxTeams`.
- **Regular season only.** The sync reads the game list of the season and keeps only regular season games (`stage = 2`). The NBA Cup finals are marked as regular season by the API, so they are excluded by game id. Preseason and playoff rows are removed from the database.
- **Resilient HTTP client.** The api-sports client is a typed `HttpClient` with the standard resilience handler (retry, timeouts, circuit breaker).
- **Consistent errors.** A global `IExceptionHandler` maps exceptions to RFC 7807 `ProblemDetails` (404 for unknown players, 400 for invalid input, 502 when the data provider is down). Requests cancelled by the client are ignored.
- **Validation** with DataAnnotations on query models, and **in-memory caching** (10 minutes) for expensive aggregations, cleared after every sync.
- **Game order without dates.** Games are ordered by their id, which grows in the order games are played, so the game log needs no date column.

## API endpoints

| Method | Route | Description |
|---|---|---|
| GET | `/api/players` | Search, sort and page players (`search`, `teamId`, `season`, `minGames`, `sortBy`, `descending`, `page`, `pageSize`) |
| GET | `/api/players/{id}` | Season summary of one player |
| GET | `/api/players/{id}/games` | Game by game stats of one player (`season`) |
| GET | `/api/teams` | All teams |
| GET | `/api/teams/{id}` | Team details with roster (`season`) |
| GET | `/api/standings` | Standings (`season`, `conference`) |
| GET | `/api/leaders` | League leaders per statistic (`stat`, `season`, `top`, `minGames`) |
| GET | `/api/compare` | Compare 2 to 4 players (`playerIds`, `season`) |
| POST | `/api/admin/sync` | Import a season from api-sports (`season`, `maxTeams`) |

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org/) 20 or newer
- SQL Server LocalDB (installed with Visual Studio)
- A free API key from [api-sports.io](https://api-sports.io/)

### 1. Configure the API key

The key is stored with [User Secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) and never committed to the repository:

```bash
dotnet user-secrets set "ApiSports:ApiKey" "YOUR_API_KEY" --project NbaStats.Api
```

### 2. Create the database

```bash
dotnet tool install --global dotnet-ef
dotnet ef database update --project NbaStats.Infrastructure --startup-project NbaStats.Api
```

### 3. Run the API

```bash
dotnet run --project NbaStats.Api --launch-profile https
```

Swagger UI is available at `https://localhost:7121/swagger`.

### 4. Import data

In Swagger call `POST /api/admin/sync` with `season = 2022` and `maxTeams = 5`. Repeat the call until `teamsRemaining` is `0`. One season needs about 32 API calls (the first season also imports the teams), so with the free plan limit of 100 calls per day, import one or two seasons per day. Repeat for `2023` and `2024`.

### 5. Run the frontend

```bash
cd nbastats-web
npm install
npm run dev
```

Open `http://localhost:5173`. The frontend expects the API at `https://localhost:7121` (see `nbastats-web/src/api.js`), and the API allows requests from `http://localhost:5173` (CORS).

### Run the tests

```bash
dotnet test
```

## Limitations

- The free api-sports plan only provides seasons 2022 to 2024 and 100 requests per day.
- Season 2022 refers to the 2022-23 NBA season.
- Standings are derived from game results in the imported data, not read from an official standings feed.
- The NBA Cup final of each season has to be added to the exclusion list in `ApiSportsClient` by game id.