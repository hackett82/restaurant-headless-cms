# PF Chang's Website Clone

Full-stack website clone. SvelteKit frontend + .NET 9 Web API backend.

---

## Repository Structure

```
/
├── frontend/          SvelteKit TypeScript application (public site + admin CMS)
├── backend/           .NET 9 C# solution (Web API + Core + Infrastructure + Tests)
├── recon/             Phase 1 reconnaissance output (screenshots, design tokens, notes)
├── specs/             Component specifications per domain
├── docker-compose.yml SQL Server container for local development
├── azure-pipelines.yml Azure DevOps CI/CD pipeline definition
├── .azure/            Pipeline setup notes and one-time configuration guide
└── CLAUDE.md          Mono-repo rules for Claude Code agents
```

---

## Local Development — Database

### Starting SQL Server with Docker

The easiest way to run SQL Server locally is with Docker Compose.
Requires [Docker Desktop](https://www.docker.com/products/docker-desktop/) to be installed and running.

Start SQL Server:

```bash
docker compose up -d sqlserver
```

Stop SQL Server (data is preserved in the named volume):

```bash
docker compose down
```

Destroy SQL Server including all data (fresh start):

```bash
docker compose down -v
```

### Connection strings

When using Docker SQL Server, set this in `backend/pfchangs.Api/appsettings.Development.json`:

```json
"DefaultConnection": "Server=localhost,1433;Database=PFChangsDb;User Id=sa;Password=PFChangs_Dev_2024!;TrustServerCertificate=True;"
```

When using SQL Server LocalDB (no Docker required), use:

```json
"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=PFChangsDb;Trusted_Connection=True;"
```

### First run

After starting SQL Server, run the .NET API once:

```bash
cd backend && dotnet run --project pfchangs.Api
```

EF Core migrations run automatically on startup via `MigrationHostedService`.
`DataSeeder` runs once and populates the database with seed data for local development.

### Troubleshooting

If the .NET API fails to connect on first run, SQL Server may still be starting up.
Wait 30 seconds and try again. The healthcheck in `docker-compose.yml` retries 10 times
with 10-second intervals before reporting unhealthy.

---

## Quick Start

```bash
# 1. Start SQL Server
docker compose up -d sqlserver

# 2. Start the .NET API (applies migrations + seeds on first run)
cd backend && dotnet run --project pfchangs.Api

# 3. Start the SvelteKit dev server (in a second terminal)
cd frontend && npm install && npm run dev
```

- API → http://localhost:5000
- Swagger → http://localhost:5000/swagger
- Frontend → http://localhost:5173
- Admin CMS → http://localhost:5173/admin

---

## CI/CD Pipeline

### Azure DevOps Pipeline

The pipeline is defined in `azure-pipelines.yml` at the repo root.

#### What triggers the pipeline

| Event | Behaviour |
|---|---|
| Push to `main` | Full build, test, and deploy |
| Pull request targeting `main` | Build and test only — no deploy |
| Changes to `*.md`, `recon/`, or `specs/` | Pipeline does not trigger |

#### Pipeline stages

1. **Build and Test**
   - .NET API: restore → build (zero warnings enforced via `TreatWarningsAsErrors=true`) → test (≥70% line coverage)
   - SvelteKit: `npm ci` → type check → production build
2. **Deploy** (main branch only, after Build and Test passes)
   - Deploy .NET API to Azure App Service
   - Deploy SvelteKit frontend to Azure App Service (after API deploy succeeds)

#### First-time setup

See [`.azure/PIPELINE_SETUP.md`](.azure/PIPELINE_SETUP.md) for the complete one-time setup instructions including service connection creation and required Marketplace extensions.

#### Reading the pipeline results

In Azure DevOps → Pipelines → select the run:
- **Green** — all stages passed, deployment completed
- **Red on BuildAndTest** — compilation error, test failure, or coverage dropped below 70%
- **Red on Deploy** — deployment to Azure failed; check App Service logs

---

## Further Reading

- [`backend/README.md`](backend/README.md) — .NET API architecture, endpoints, migrations, tests
- [`frontend/README.md`](frontend/README.md) — SvelteKit structure, brand tokens, API client rules
- [`CLAUDE.md`](CLAUDE.md) — Hard rules for all Claude Code agents working in this repo
