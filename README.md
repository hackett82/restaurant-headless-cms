# Restaurant Website Clone

Originally a functional structural clone of pfchangs.com built with SvelteKit (TypeScript) and .NET 9 C# Web API. Headless CMS for page and promotion content, Olo ordering integration, PAR Punchh loyalty, and Azure App Service deployment.

> **Pipeline badge** — after completing the one-time Azure DevOps setup in [`.azure/PIPELINE_SETUP.md`](.azure/PIPELINE_SETUP.md), replace this line with the badge snippet from Azure DevOps → Pipelines → your pipeline → ⋯ → Status badge.

---

## Quick Start

**Prerequisites:** Node.js 20+, .NET 9 SDK, Docker Desktop

### 1. Clone and configure

```bash
git clone {repo-url}
cd pfchangs-website

# Backend — copy the example config and fill in the REPLACE_WITH_ values
cp backend/pfchangs.Api/appsettings.Example.json backend/pfchangs.Api/appsettings.Development.json

# Frontend — only PUBLIC_API_URL=http://localhost:5000 is required to start
cp frontend/.env.example frontend/.env
```

### 2. Start SQL Server

```bash
docker compose up -d sqlserver
```

If Docker is not available, SQL Server LocalDB works instead — update `DefaultConnection` in `appsettings.Development.json` to use `Server=(localdb)\\mssqllocaldb;Database=PFChangsDb;Trusted_Connection=True;` and skip this step.

### 3. Start the .NET API (Terminal 1)

```bash
cd backend && dotnet run --project pfchangs.Api
```

Wait for `Now listening on: http://localhost:5000`. On first start, `MigrationHostedService` automatically creates the database, applies all EF Core migrations, and seeds the home page and homepage promotions.

> If the API fails to connect immediately after `docker compose up`, SQL Server may still be initialising. Wait 30 seconds and try again — the healthcheck retries 10 times at 10-second intervals.

### 4. Start the SvelteKit frontend (Terminal 2)

```bash
cd frontend && npm install && npm run dev
```

### 5. Open the app

| URL | What |
|---|---|
| `http://localhost:5173` | Public site |
| `http://localhost:5173/admin/login` | Admin CMS login |
| `http://localhost:5173/admin` | Admin dashboard (authenticated) |
| `http://localhost:5000/swagger` | API docs (Swagger UI) |
| `http://localhost:5000/api/pages/home` | Raw API response |

---

## Repository Structure

```
/
├── frontend/          SvelteKit TypeScript application (public site + admin)
├── backend/           .NET 9 C# solution (Web API + Core + Infrastructure + Tests)
├── recon/             Phase 1 reconnaissance output (screenshots, design tokens, notes)
│   ├── screenshots/           Playwright captures at 1280px, 768px, 375px
│   ├── homepage-full.html     Complete rendered HTML from live site
│   ├── homepage-notes.md      Design tokens, layout structure, corrections
│   ├── computed-styles.css    Computed CSS values from live site
│   ├── content.md             Exact text content from live site
│   └── image-urls.txt         All image URLs extracted from live site
├── specs/             Component specifications per domain
├── docker-compose.yml Local dev: SQL Server container
├── azure-pipelines.yml Azure DevOps CI/CD pipeline definition
├── .azure/            Pipeline setup notes and one-time configuration guide
└── CLAUDE.md          Mono-repo rules for Claude Code agents
```

---

## Tech Stack

| Layer | Technology |
|---|---|
| Frontend | SvelteKit 2, TypeScript, Vite |
| Backend | .NET 9, ASP.NET Core Web API, EF Core 9 |
| Database | SQL Server (Docker or LocalDB for dev, Azure SQL in prod) |
| Ordering | Olo Ordering API via `IOloService` |
| Loyalty | PAR Punchh via `IPunchhService` |
| Email | SMTP via `IEmailService` (`NullEmailService` in dev) |
| Auth | Dual-auth: local JWT (HS256) for dev, Entra ID SSO for production; stored in httpOnly SvelteKit session cookies |
| Deployment | Azure App Service (Linux) — API + Frontend as separate App Services |
| CI/CD | Azure DevOps Pipelines (`azure-pipelines.yml`) |
| Secrets | Azure Key Vault with Managed Identity |

---

## Environment Configuration

### Files to copy on first setup

| Source (committed) | Destination (gitignored) | Required fields |
|---|---|---|
| `backend/pfchangs.Api/appsettings.Example.json` | `backend/pfchangs.Api/appsettings.Development.json` | `DefaultConnection`, `Jwt:Secret` |
| `frontend/.env.example` | `frontend/.env` | `PUBLIC_API_URL` |

### Behaviour-controlling flags

Empty string means the stub/no-op is active — safe for local development without external credentials.

| Setting | Empty / false | Non-empty / true |
|---|---|---|
| `Auth:LocalAuthEnabled` | Local login disabled — production mode; `POST /api/auth/login` returns 403 | Local email+password login active — development/testing |
| `Auth:Entra:TenantId` | Entra SSO disabled; `POST /api/auth/aad-callback` returns 503 | Entra ID SSO active; frontend shows "Sign in with Microsoft" |
| `Punchh:BaseUrl` | `MockPunchhService` — returns fixture loyalty data | `PunchhService` — calls real Punchh API |
| `Email:SmtpHost` | `NullEmailService` — emails silently dropped | `SmtpEmailService` — real SMTP delivery |
| `RateLimiting:Disabled` | Rate limits enforced (production default) | All rate limit policies skipped (dev only) |
| `Preview:Secret` | Preview bypass disabled | Correct secret in query string unlocks unpublished pages |

### What never goes in source control

Real JWT secrets, Olo API keys, Punchh credentials, SMTP passwords, Google Maps server key, or any Azure Key Vault value. See [`backend/README.md`](backend/README.md) for the full list.

---

## Running Locally

The startup order matters — the frontend reads `PUBLIC_API_URL` from `frontend/.env` and the API must be reachable before the SvelteKit server-side load functions run.

**Terminal 1 — API**

```bash
cd backend
dotnet run --project pfchangs.Api
# Starts on http://localhost:5000
```

**Terminal 2 — Frontend**

```bash
cd frontend
npm run dev
# Starts on http://localhost:5173
```

**Finding the API port if it differs from 5000**

The exact port is printed on startup: `Now listening on: http://localhost:XXXX`. If it differs from 5000, update `PUBLIC_API_URL` in `frontend/.env` before starting the frontend. You can also check `backend/pfchangs.Api/Properties/launchSettings.json` → `applicationUrl`.

### Database connection strings

**Docker (recommended)**

```bash
docker compose up -d sqlserver
```
Use in `appsettings.Development.json`:
```json
"DefaultConnection": "Server=localhost,1433;Database=PFChangsDb;User Id=sa;Password=PFChangs_Dev_2024!;TrustServerCertificate=True;"
```

**SQL Server LocalDB (no Docker required)**

```json
"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=PFChangsDb;Trusted_Connection=True;"
```

---

## Running Tests

```bash
cd backend
dotnet test PFChangs.Tests
```

50 tests across 13 files — all must pass. See [`backend/README.md`](backend/README.md) for the full test suite breakdown and coverage instructions.

```bash
# With coverage report
dotnet test PFChangs.Tests \
  --collect:"XPlat Code Coverage" \
  --results-directory ./coverage
```

CI requires **≥70% line coverage** on `pfchangs.Core`. Coverage drops below this threshold fail the pipeline.

**Frontend type check**

```bash
cd frontend
npm run check
```

Zero TypeScript errors required. CI runs this on every push.

---

## CI/CD Pipeline

The pipeline is defined in [`azure-pipelines.yml`](azure-pipelines.yml).

| Trigger | Behaviour |
|---|---|
| Push to `main` | Full build, test, and deploy |
| Pull request targeting `main` | Build and test only — no deploy |
| Changes to `*.md`, `recon/`, or `specs/` | Pipeline skipped |

**Stage 1 — BuildAndTest** (parallel jobs)
- .NET API: restore → build (`TreatWarningsAsErrors=true`) → test → coverage gate (≥70%)
- SvelteKit: `npm ci` → type check → production build

**Stage 2 — Deploy** (main branch only, after BuildAndTest passes)
- Deploy .NET API to Azure App Service
- Deploy SvelteKit frontend to Azure App Service (sequential, after API)

See [`.azure/PIPELINE_SETUP.md`](.azure/PIPELINE_SETUP.md) for the complete one-time setup: service connection creation, required Marketplace extensions (`reportgenerator` by danielpalme, `Build Quality Checks` by mspremier), App Service variable substitution, and Managed Identity → Key Vault access.

---

## SEO

`frontend/static/robots.txt` disallows `/admin`, `/api`, and `/account` from all crawlers and references the sitemap at `https://pfchangs.com/sitemap.xml`. This file is served automatically by SvelteKit's static asset handling — no server configuration required.

---

## Architecture Decisions

- **All Olo Ordering API calls go through `IOloService`** — controllers and SvelteKit never call the Olo API directly. The sole exception is Olo Pay JS card tokenisation, which goes browser → Stripe iframe (PCI DSS compliance — routing card data through the server would create liability).

- **All Punchh calls go through `IPunchhService`** — `MockPunchhService` activates when `Punchh:BaseUrl` is empty; `PunchhService` activates when credentials are present. Neither layer calls Punchh directly.

- **All email goes through `IEmailService`** — `NullEmailService` is registered in development; `SmtpEmailService` activates automatically when `Email:SmtpHost` is set. Never instantiate email services directly.

- **JWT tokens stay server-side** — the token issued by the .NET API is stored in an httpOnly SvelteKit session cookie. It is forwarded as `Authorization: Bearer {token}` from `+page.server.ts` only. It never reaches client-side JavaScript, `localStorage`, or any `.svelte` file.

- **Never write EF Core migrations by hand** — hand-written migrations compile but are silently skipped by the runtime migrator, corrupting database state. Always use `dotnet ef migrations add {PascalCaseName} --project pfchangs.Infrastructure --startup-project pfchangs.Api`.

---

## Contributing

### Commit message format

```
type(scope): short description

Types:  feat, fix, chore, docs, test, refactor
Scopes: frontend, backend, infra, recon, ci
```

One concern per commit. Do not combine frontend and backend changes in a single commit unless they are inseparable (e.g. adding a new API endpoint and the SvelteKit page that consumes it).

Examples:
```
feat(frontend): add LocationHero component
feat(backend): add PagesController with preview bypass
fix(frontend): correct PageMeta canonical URL construction
chore(infra): add robots.txt to SvelteKit static directory
test(backend): add xUnit tests for OloService basket creation
```

### Branch strategy

- `main` — always deployable; CI must pass before merge
- `feat/{name}` — feature branches; short-lived; merge via PR
- `fix/{name}` — bug fix branches

Agents working in parallel on different domains must work on separate feature branches to avoid merge conflicts.

### Testing requirement

Every new controller must have a corresponding test file in `backend/PFChangs.Tests/Controllers/`. The CI coverage gate will fail if untested controllers reduce `pfchangs.Core` coverage below 70%.

---

## Further Reading

- [`backend/README.md`](backend/README.md) — .NET API architecture, all endpoints, migrations, test suite breakdown
- [`CLAUDE.md`](CLAUDE.md) — Hard rules for all Claude Code agents working in this repo
- [`.azure/PIPELINE_SETUP.md`](.azure/PIPELINE_SETUP.md) — One-time Azure DevOps pipeline setup guide
