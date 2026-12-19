# ConsultHub

Tidsregistrering og projektoverblik for konsulenter. Konsulenter registrerer timer på projekter og kunder, og en teamleder kan se overblik pr. projekt, kunde og uge.

Projektet er bygget som et portfolioprojekt, hvor jeg lærer og øver moderne fullstack-udvikling med .NET, React, databaser, Docker og CI/CD.

> **Status:** Under udvikling. Backend-grundlaget (kunder, EF Core og PostgreSQL) virker. Resten af funktionerne er planlagt, se [Roadmap](#roadmap).

## Funktioner

**Færdigt**
- REST API til kunder (oprette, hente alle, hente én)
- Data gemmes i PostgreSQL via Entity Framework Core
- Automatisk API-dokumentation og en visuel testside (Scalar)

**Planlagt**
- Projekter og tidsregistreringer med relationer til kunder
- Login med JWT og roller (konsulent / teamleder)
- Ugeskema til timeregistrering og dashboard med overblik
- Aktivitetsfeed i MongoDB ("Anna registrerede 3,5 t på Projekt X")
- Docker, CI/CD og deploy
- CSV/Excel-eksport

## Teknologier

| Område | Teknologi |
|---|---|
| Backend | ASP.NET Core Web API (.NET 10), C# |
| Database | PostgreSQL via Entity Framework Core |
| NoSQL (planlagt) | MongoDB |
| Frontend (planlagt) | React + TypeScript (Vite), TanStack Query, React Router |
| Tests (planlagt) | xUnit, evt. Vitest |
| DevOps | Docker, docker-compose, GitHub Actions (planlagt) |

## Arkitektur

Backend er opdelt i lag, så ansvaret er adskilt, og koden er nem at læse og teste:

```
Controller  →  Service  →  Repository  →  Database
 (HTTP)      (logik)     (dataadgang)    (PostgreSQL)
```

- **Controllers** modtager HTTP-requests og returnerer svar.
- **Services** indeholder forretningslogikken (planlagt, kommer i næste fase).
- **Repositories** håndterer adgang til databasen (planlagt).
- **DTO'er** bestemmer, hvilke data der går ind og ud af API'et, så databasemodellerne ikke vises direkte.

Et arkitekturdiagram tilføjes, når flere dele er på plads.

## Kom i gang

### Krav

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- EF Core-værktøjet: `dotnet tool install --global dotnet-ef --version "10.*"`

### Kør projektet lokalt

1. Hent koden:

```bash
git clone https://github.com/<dit-brugernavn>/ConsultHub.git
cd ConsultHub
```

2. Start databasen:

```bash
docker compose up -d
```

3. Opret tabellerne i databasen:

```bash
cd ConsultHub.Api
dotnet ef database update
```

4. Start API'et:

```bash
dotnet run
```

5. Åbn testsiden i browseren (porten står i terminalen, typisk 5112):

```
http://localhost:5112/scalar/v1
```

Her kan du prøve endpoints af direkte, fx oprette en kunde med `POST /api/customers` og hente dem med `GET /api/customers`.

> Adgangskoden i `appsettings.Development.json` er kun til lokal udvikling. Rigtige hemmeligheder må aldrig ligge i Git.

## API-endpoints

| Metode | Sti | Beskrivelse |
|---|---|---|
| GET | `/api/customers` | Hent alle kunder |
| GET | `/api/customers/{id}` | Hent én kunde (404 hvis den ikke findes) |
| POST | `/api/customers` | Opret en kunde |

## Projektstruktur

```
ConsultHub/
├── docker-compose.yml        # PostgreSQL til lokal udvikling
└── ConsultHub.Api/
    ├── Controllers/          # API-endpoints
    ├── Data/                 # DbContext (forbindelse til databasen)
    ├── Dtos/                 # Data ind og ud af API'et
    ├── Models/               # Entiteter (bliver til tabeller)
    ├── Migrations/           # Databasens struktur som kode
    └── Program.cs            # Opsætning og start af appen
```

## Roadmap

- [x] **Fase 1 (del 1):** Projektopsætning, PostgreSQL i Docker, EF Core, kunde-API
- [ ] **Fase 1 (del 2):** Projekter og tidsregistreringer, relationer, validering
- [ ] **Fase 2:** JWT-login, roller og xUnit-tests
- [ ] **Fase 3:** React-frontend (login, ugeskema, projektoversigt, dashboard)
- [ ] **Fase 4:** Aktivitetsfeed i MongoDB
- [ ] **Fase 5:** Dockerfiles, CI/CD med GitHub Actions og deploy
- [ ] **Fase 6:** Screenshots, arkitekturdiagram og live demo

## Hvad jeg lærer undervejs

- Opbygning af et web-API i C# og forskellene til Java
- Databasedesign og migrations med Entity Framework Core
- Dependency injection, DTO'er og lagdelt arkitektur
- Container-baseret udvikling med Docker
