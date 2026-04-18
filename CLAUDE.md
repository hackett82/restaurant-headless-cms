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
│   ├── screenshots/           Playwright captures at 1280px, 768px, 375px
│   ├── homepage-full.html     Complete rendered HTML from live site
│   ├── homepage-notes.md      Design tokens, layout structure, corrections
│   ├── computed-styles.css    Computed CSS values from live site
│   ├── content.md             Exact text content from live site
│   └── image-urls.txt         All image URLs extracted from live site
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

### 7. Never write EF Core migration files by hand
Always use `dotnet ef migrations add {PascalCaseName}` from `backend/`.
Hand-written migrations compile but are silently skipped by the runtime migrator,
corrupting database state in ways that are extremely difficult to diagnose.

```bash
# CORRECT — always generate migrations with the CLI
dotnet ef migrations add AddLocationContentFields \
  --project PFChangs.Infrastructure \
  --startup-project PFChangs.Api

# WRONG — never create or edit files in Migrations/ by hand
```

If a migration was hand-written and needs to be fixed: delete it, run
`dotnet ef migrations add` with the same name, then verify the generated
`Up()` and `Down()` methods match the intended schema change before committing.

---

## Directory Ownership

| Directory | Owner | May import from |
|---|---|---|
| `/frontend/src` | SvelteKit | npm packages, `src/lib/`, `src/routes/` |
| `/backend/PFChangs.Core` | Domain layer | Nothing (no framework deps) |
| `/backend/PFChangs.Infrastructure` | Data layer | `PFChangs.Core`, EF Core, MailKit, ImageSharp |
| `/backend/PFChangs.Api` | API layer | `PFChangs.Core`, `PFChangs.Infrastructure`, ASP.NET Core |
| `/backend/PFChangs.Tests` | Test layer | All three backend projects, NSubstitute, xUnit |
| `/recon` | Read-only reference | Never imported — used only as build agent reference material |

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
  chore(recon): Phase 1 homepage reconnaissance second pass
  test(backend): add xUnit tests for OloService basket creation
```

One concern per commit. Do not combine frontend and backend changes in a single
commit unless they are inseparable (e.g. adding a new API endpoint and the
SvelteKit page that consumes it).

**Never include `Co-Authored-By:` lines in commit messages.** Omit the
Claude authorship trailer entirely — do not add it, even when the default
instructions suggest it.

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

**Finding the .NET API port:** the port is printed to the terminal on startup:
`Now listening on: http://localhost:5000`
If the port shown differs from 5000, update `frontend/.env` to match before
starting the frontend. You can also check
`backend/PFChangs.Api/Properties/launchSettings.json` → `applicationUrl`.

---

## Scaffolding Notes (learned during PoC)

When scaffolding the SvelteKit project, use `minimal` not `skeleton`:

```bash
# CORRECT — current SvelteKit CLI template name
npx sv create frontend --template minimal --types typescript

# WRONG — 'skeleton' was renamed and will error
npx sv create frontend --template skeleton --types typescript
```

The repo directory must have no spaces in its path on Windows. Spaces in folder
names cause CMD path parsing failures with Node, dotnet CLI, and git hooks.

```
# CORRECT
C:\Repos\pfchangs-website\

# WRONG — spaces cause intermittent failures on Windows
C:\Repos\pfchangs website 4.0\
```

The `claude` command must be run from inside the repo directory and from a
terminal opened after `npm install -g @anthropic-ai/claude-code` was run.
PATH changes from a global npm install do not take effect in terminals that
were already open.

---

## CI Pipeline (`.github/workflows/ci.yml`)

On every push to any branch:
1. `dotnet build /backend` — must produce zero errors and zero warnings
2. `dotnet test /backend` — must pass with ≥70% line coverage on `PFChangs.Core`
3. `cd frontend && npm run check` — must produce zero TypeScript errors
4. `cd frontend && npm run build` — must produce a clean production build

No merge to `main` if any step fails.

---

## Phase 1 Recon — Instructions for Build Agents

Before building any public-facing component, the Playwright Chrome MCP recon
agent must have run and populated `/recon`. Build agents must read these files
before writing any component code. **Do not invent layout, colors, copy, or
asset URLs. Everything visible to users must come from recon files or the PRD.**

Key files to read:
- `recon/homepage-notes.md` — corrected design tokens, typography, colors,
  hero structure, nav links. Authoritative source of truth for all visual decisions.
- `recon/computed-styles.css` — computed CSS values captured from live site
- `recon/content.md` — exact text content (hero headline, subheading, CTAs,
  nav links, footer columns, video URL)
- `recon/homepage-full.html` — complete rendered HTML from live site
- `recon/screenshots/` — visual reference at 1280px, 768px, 375px

### Confirmed corrections from second recon pass
These corrections were captured on the second Playwright pass and must override
any earlier assumptions:

```css
/* Typography — was missing entirely from first pass */
h1, h2          { text-transform: uppercase; }
h1              { line-height: 60px; }
h2              { line-height: 54px; }
p, body         { font-weight: 500; line-height: 27px; }
nav a           { font-weight: 700; }
```

```css
/* Corrected brand tokens — these exact values confirmed from computed styles */
--pfc-red:   #a6262f;   /* was incorrectly documented as #C8102E */
--pfc-gold:  #a17c32;   /* was incorrectly documented as #B8962E */
```

Structural corrections:
- `<header>` is transparent (`rgba(0,0,0,0)`). The visible black bar is the
  `<nav>` child (`rgb(0,0,0)`). These are separate elements.
- Hero Slide 1 is the "Flavor in Bloom" campaign (`pfc-bloom-web.mp4`).
  Wine Wednesday is Slide 2.
- Video assets live at `/videos/default-source/…` (separate path from images).
- Mobile (375px): hero video does not autoplay — shows a static branded image.
- Nav does NOT include "Offers" (`/offers`) or "Beverages" (`/beverages`) links.
  They are absent from the live DOM.
- Two red button classes exist: `button button--solid-red` (mobile Order Now)
  and `button button-red` (desktop CTAs). Both use `#a6262f`, `border-radius: 25px`.
- At 768px the cookie banner expands and injects red MENU/OFFERS quick-link
  buttons into the layout.
- An "Also of interest" link bar sits above the footer columns.

### Recon Playwright prompt (for re-running or first run)
If recon has not been run or needs refreshing:

```
claude "Using the Playwright Chrome MCP:
1. Navigate to https://pfchangs.com and wait for full JS load — wait until
   the hero image/video and navigation links are visible before proceeding.
2. Wait at least 3 seconds after initial load for lazy-loaded content.
3. Scroll slowly to trigger scroll-activated content.
4. Save the complete rendered HTML to recon/homepage-full.html.
5. Extract every image URL and save to recon/image-urls.txt.
6. Download every image to frontend/static/images/live/ keeping filenames.
7. Extract computed font-family, font-weight, line-height, and color values
   from: root, h1, h2, p, nav a, primary button, secondary button.
8. Save computed styles to recon/computed-styles.css.
9. Record exact text content (nav links, hero headline, hero subheading,
   hero CTA button labels, each promo card title/body, footer columns)
   and save to recon/content.md. Include video URL.
10. Take full-page screenshots at 1280px, 768px, 375px and save to
    recon/screenshots/."
```

---

## Manual Testing Steps — Required Format

When the user asks for manual testing steps for any fix or feature, the response
**must** include Swagger UI as one of the testing steps for any backend API endpoint
involved.

### Required structure for manual testing steps

1. **Swagger UI** (`http://localhost:5000/swagger`) — use for all API endpoints:
   - Expand the relevant endpoint in Swagger
   - Fill in parameters and execute directly from the browser
   - Verify the response shape, status code, and `success`/`errors` fields
   - Test both the happy path and at least one error case (missing param, bad value, etc.)

2. **Browser / frontend** — navigate to the relevant route and exercise the UI

3. **curl** — include a curl command for any endpoint that is not covered by Swagger
   (e.g. endpoints that require a Bearer token should show how to pass `-H "Authorization: Bearer {token}"`)

Always include Swagger steps even if the fix is primarily frontend — if a frontend
change calls any API endpoint, that endpoint should be verified in Swagger as well.

---

## Search Capability — Required Evaluation for New Pages

Every time a new public-facing route or content type is added to this project, the
build agent **must** evaluate whether it should be included in site search results.
This is not optional — search discoverability is part of the definition of done for
any new page.

### Checklist for new page or content type work

1. **Should this content appear in search results?**
   - Yes for: new CMS pages, new content entities (e.g. Locations, Events, MenuItems)
   - No for: admin-only pages, auth routes, utility pages (`/search`, `/sitemap`, etc.)

2. **If yes — is the entity already covered by `SearchService.cs`?**
   - `SearchService` in `PFChangs.Infrastructure` currently searches `Pages` and `Promotions`.
   - If you add a new entity (e.g. `Location`, `MenuItem`), add a search branch in
     `SearchService.SearchAsync()` gated on the corresponding `SearchConfig` toggle.

3. **Does `SearchConfig` need a new toggle?**
   - Each searchable content category has a bool toggle in the `SearchConfig` entity
     (`PagesEnabled`, `PromotionsEnabled`, `LocationsEnabled`, …).
   - Add a new property + EF migration + admin UI field for each new category.

4. **Does `SearchResultsDto` need a new results list?**
   - C#: add a new `IReadOnlyList<YourResultDto>` property to `SearchResultsDto.cs`.
   - TypeScript: mirror the change in `frontend/src/lib/types/api.ts`.

5. **Does the frontend `/search` page need a new `<SearchResultGroup>`?**
   - Add a new `<SearchResultGroup heading="..." items={...} />` block in
     `src/routes/search/+page.svelte` for the new category.

6. **Does the admin `/admin/search` page need a new toggle?**
   - Add a new `<label class="toggle-row">` in
     `src/routes/admin/search/+page.svelte` so admins can enable/disable the category.

Skipping this evaluation is not permitted. If the new content type genuinely should
not appear in search, note that explicitly in the commit message so future agents
do not re-evaluate it.

---

## What Agents Should Not Do

- Do not add new npm packages to `/frontend` without checking whether the
  package is already covered by an existing dependency.
- Do not add new NuGet packages to any backend project without a clear reason.
- Do not add `console.log` or `Console.WriteLine` debug statements to committed
  code. Use the structured App Insights logging patterns in `/backend/CLAUDE.md`.
- Do not hardcode any URL, API key, secret, or environment-specific value.
- Do not create files outside of `/frontend` or `/backend` without a clear reason
  documented in the commit message.
- **Do not write EF Core migration files by hand.** Always use
  `dotnet ef migrations add`. See Hard Rule 7 above.
- Do not invent any content, colors, font values, or layout. Everything must
  come from `recon/` files or the PRD.
- Do not use placeholder images when real assets are available in
  `frontend/static/images/live/` or referenceable from the live site directly.
- Do not seed fake content (placeholder text, random URLs, invented copy) when
  real content is available in `recon/content.md`.
