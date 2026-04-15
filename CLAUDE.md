# PF Chang's Website Clone — Root CLAUDE.md

This is the authoritative rules file for the entire mono-repo. All Claude Code agents
must read this file before doing any work, regardless of which part of the codebase
they are building.

---

## Repository Structure

```
/
├── frontend/          SvelteKit TypeScript application (public site + admin)
├── backend/           .NET 8 C# solution (Web API + Core + Infrastructure + Tests)
├── recon/             Phase 1 reconnaissance output (screenshots, design tokens, notes)
├── specs/             Component specifications per domain
├── docker-compose.yml Local dev: SQL Server + .NET API containers
├── .github/workflows/ CI: build + test both projects on push to main
└── CLAUDE.md          This file
```

---

## Hard Rules — Non-Negotiable

These rules apply to every agent working anywhere in this repo. Violating them
creates bugs that are difficult to trace and may compromise security or PCI compliance.

### 1. Frontend never calls the database
The SvelteKit frontend (`/frontend`) communicates with the .NET API only via HTTP.
It never imports from `PFChangs.Infrastructure`, never uses EF Core, and never
holds a database connection string. All data loading goes through
`src/lib/server/api.ts`, called from `+page.server.ts` or `+server.ts` only.

### 2. All Olo Ordering API calls go through IOloService
The .NET `OloService` in `PFChangs.Infrastructure` is the sole point of contact
with the Olo Ordering API. Controllers never call the Olo API directly. The
SvelteKit frontend never calls the Olo API directly. The only exception is Olo
Pay JS card tokenization, which goes browser → Stripe iframe by design (PCI
compliance requirement — routing card data through our servers would create PCI
DSS liability).

### 3. All Punchh calls go through IPunchhService
`MockPunchhService` is registered when `Punchh:BaseUrl` is empty.
`PunchhService` is registered when credentials are present. Neither controllers
nor SvelteKit ever call the Punchh API directly.

### 4. All email goes through IEmailService
`NullEmailService` is registered when `Email:SmtpHost` is empty (the default).
`SmtpEmailService` activates automatically when SMTP credentials are added to
Key Vault. Never instantiate email services directly.

### 5. JWT tokens stay server-side
The JWT issued by the .NET API is stored in an httpOnly SvelteKit session cookie.
It is forwarded as `Authorization: Bearer {token}` from `+page.server.ts` only.
It never reaches client-side JavaScript, localStorage, or any `.svelte` file.

### 6. No secrets in source control
All secrets (JWT secret, Olo API key, Punchh credentials, SMTP password, Google
Maps server key, PreviewSecret) live in Azure Key Vault in production and in
`appsettings.Development.json` (gitignored) in local dev. The `.env` file in
`/frontend` is also gitignored. Both `.env.example` and
`appsettings.Example.json` are committed with placeholder values only.

---

## Directory Ownership

| Directory | Owner | May import from |
|---|---|---|
| `/frontend/src` | SvelteKit | npm packages, `src/lib/`, `src/routes/` |
| `/backend/PFChangs.Core` | Domain layer | Nothing (no framework deps) |
| `/backend/PFChangs.Infrastructure` | Data layer | `PFChangs.Core`, EF Core, MailKit, ImageSharp |
| `/backend/PFChangs.Api` | API layer | `PFChangs.Core`, `PFChangs.Infrastructure`, ASP.NET Core |
| `/backend/PFChangs.Tests` | Test layer | All three backend projects, NSubstitute, xUnit |

Cross-directory imports that violate this table are never permitted.

---

## Commit Message Convention

```
type(scope): short description

Types: feat, fix, chore, docs, test, refactor
Scopes: frontend, backend, infra, recon, ci

Examples:
  feat(frontend): add LocationHero component
  feat(backend): add PagesController with preview bypass
  fix(frontend): correct PageMeta canonical URL construction
  chore(infra): add robots.txt to SvelteKit static directory
  test(backend): add xUnit tests for OloService basket creation
```

One concern per commit. Do not combine frontend and backend changes in a single
commit unless they are inseparable (e.g. adding a new API endpoint and the
SvelteKit page that consumes it).

---

## Branch Strategy

- `main` — always deployable; CI must pass before merge
- `feat/{name}` — feature branches; short-lived; merge via PR
- `fix/{name}` — bug fix branches

Agents working in parallel on different domains should work on separate feature
branches to avoid merge conflicts.

---

## Local Development Startup Order

1. `docker compose up` (starts SQL Server on 1433 + .NET API on 5000)
   — OR — `cd backend && dotnet run --project PFChangs.Api` if not using Docker
2. `cd frontend && npm run dev` (starts SvelteKit on 5173)

The SvelteKit dev server reads `PUBLIC_API_URL=http://localhost:5000` from
`frontend/.env`. This must be set before starting the frontend.

---

## CI Pipeline (`.github/workflows/ci.yml`)

On every push to any branch:
1. `dotnet build /backend` — must produce zero errors and zero warnings
2. `dotnet test /backend` — must pass with ≥70% line coverage on `PFChangs.Core`
3. `cd frontend && npm run check` — must produce zero TypeScript errors
4. `cd frontend && npm run build` — must produce a clean production build

No merge to `main` if any step fails.

---

## What Agents Should Not Do

- Do not add new npm packages to `/frontend` without checking whether the package
  is already covered by an existing dependency.
- Do not add new NuGet packages to any backend project without a clear reason.
- Do not add `console.log` or `Console.WriteLine` debug statements to committed
  code. Use the structured App Insights logging patterns defined in
  `/backend/CLAUDE.md`.
- Do not hardcode any URL, API key, secret, or environment-specific value. All
  configuration goes through the env/appsettings pattern.
- Do not create files outside of `/frontend` or `/backend` without a clear reason
  documented in the commit message.
