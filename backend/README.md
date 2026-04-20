# PF Chang's Backend

.NET 9 Web API backing the PF Chang's website clone. Three-layer clean architecture: domain core, infrastructure, and HTTP API.

---

## Projects

```
backend/
├── pfchangs.Core/           Domain entities, interfaces, shared types, validators
├── pfchangs.Infrastructure/ EF Core data access, repositories, service implementations
├── pfchangs.Api/            ASP.NET Core Web API — controllers, DI wiring, Swagger
├── PFChangs.Tests/          xUnit unit tests — controllers, services, validators
└── pfchangs website 4.0.sln Solution file
```

### pfchangs.Core

Pure domain layer. References FluentValidation only.

| File | Purpose |
|---|---|
| `Entities/Page.cs` | CMS page — slug, title, hero JSON, sections JSON, 6 hero text fields, published flag |
| `Entities/Promotion.cs` | Marketing promotion — title, body, image URL, domain tag, active window |
| `Entities/AuditLogEntry.cs` | Admin audit trail — action, entityType, entityId, performedBy, detail, timestamp |
| `Entities/SearchConfig.cs` | Single-row search configuration — per-category toggles, maxResultsPerCategory, minQueryLength |
| `Entities/LtoSection.cs` | Singleton LTO section header — title, subheadLine1, subheadLine2, updatedAt |
| `Entities/LtoItem.cs` | LTO food item — sortOrder, isEnabled, name, imageUrl, orderNowUrl, seeDetailsUrl |
| `Common/ApiResponse<T>` | Uniform envelope record with `Ok(data)` and `Fail(errors)` factory methods |
| `DTOs/LoginRequest.cs` | `LoginRequest`, `ForgotPasswordRequest`, `AuthUserDto`, `LocalSessionDto` records |
| `DTOs/AuthConfigDto.cs` | `AuthConfigDto`, `EntraConfigDto` — public auth provider config returned by `GET /api/auth/config` |
| `DTOs/AadCallbackRequest.cs` | `AadCallbackRequest(string Token)` — body for `POST /api/auth/aad-callback` |
| `DTOs/AuditLogDto.cs` | Audit log read model returned from `GET /api/admin/audit` |
| `DTOs/SearchResultsDto.cs` | `SearchResultsDto`, `PageSearchResultDto`, `PromotionSearchResultDto`, `LocationSearchResultDto`, `SearchMeta` |
| `Repositories/IPageRepository` | `GetBySlugAsync`, `UpdateHeroAsync` |
| `Repositories/IPromotionRepository` | `GetActiveByDomainAsync(string domain)` |
| `Repositories/IAuditLogRepository` | `AddAsync`, `GetAllAsync(page, pageSize)` |
| `Repositories/ISearchConfigRepository` | `GetAsync()`, `UpdateAsync(config)` |
| `Repositories/ILtoRepository` | `GetSectionAsync`, `UpdateSectionAsync`, `GetAllItemsAsync`, `GetEnabledItemsAsync`, `UpdateItemAsync` |
| `Requests/CreateAuditLogRequest.cs` | FluentValidation — action/entityType max-length |
| `Requests/UpdateSearchConfigRequest.cs` | FluentValidation — maxResultsPerCategory 1–50, minQueryLength 1–10 |
| `Services/IEmailService` | `SendAsync(to, subject, htmlBody)` |
| `Services/IPunchhService` | `GetMemberAsync`, `GetOffersAsync` |
| `Services/IOloService` | `GetRestaurantsAsync` |
| `Services/IJwtService` | `GenerateToken(userId, email, name, role)` — issues HS256 JWT with `iss='pfchangs-local'` |
| `Services/IAuthConfigService` | `GetConfig()` — reads `Auth:LocalAuthEnabled` and `Auth:Entra:*` from `IConfiguration` |
| `Services/ISearchService` | `SearchAsync(query)` — returns grouped `SearchResultsDto` |
| `Validators/UpdatePageRequestValidator` | FluentValidation — URL format, headline max-length |
| `Validators/LoginRequestValidator` | FluentValidation — email format, password min-length |

### pfchangs.Infrastructure

Data access and service implementation layer. References Core only.

| File | Purpose |
|---|---|
| `Data/AppDbContext.cs` | EF Core 9 `DbContext`; unique index on `Page.Slug`; DbSets for Pages, Promotions, AuditLog, SearchConfig, LtoSections, LtoItems |
| `Data/DataSeeder.cs` | Idempotent seed: home page + 3 homepage promotions + 1 LTO section + 8 LTO items |
| `Repositories/PageRepository.cs` | Queries published pages by slug |
| `Repositories/PromotionRepository.cs` | Queries active promotions in date window by domain |
| `Repositories/AuditLogRepository.cs` | Writes entries; paged read ordered by timestamp descending |
| `Repositories/SearchConfigRepository.cs` | Singleton read with lazy-init default row; atomic update |
| `Repositories/LtoRepository.cs` | LTO section (singleton row, lazy-init on first read) + item CRUD; enabled items filtered by `IsEnabled` flag |
| `Services/MigrationHostedService.cs` | `IHostedService` that runs `MigrateAsync` + `DataSeeder` on startup |
| `Services/NullEmailService.cs` | `IEmailService` no-op — registered when `Email:SmtpHost` is absent |
| `Services/MockPunchhService.cs` | `IPunchhService` stub — registered when `Punchh:BaseUrl` is absent |
| `Services/OloService.cs` | `IOloService` stub — caches restaurant list, uses `IHttpClientFactory` |
| `Services/JwtService.cs` | `IJwtService` — signs HS256 tokens from `Jwt:Secret` config; sets `iss='pfchangs-local'` |
| `Services/AuthConfigService.cs` | `IAuthConfigService` — reads `Auth:LocalAuthEnabled` and `Auth:Entra:*`; derives `provider` enum (`Local`/`Entra`/`Both`) |
| `Services/SearchService.cs` | `ISearchService` — EF Core `Contains()` across Pages and Promotions; respects `SearchConfig` toggles |
| `Migrations/` | EF-generated migration history |

**NuGet packages**
- `Microsoft.EntityFrameworkCore.SqlServer` 9.0
- `Microsoft.EntityFrameworkCore.Design` 9.0 (design-time only, `PrivateAssets=all`)
- `Microsoft.Extensions.Hosting.Abstractions` 9.0
- `Microsoft.Extensions.Caching.Memory` 9.0
- `Microsoft.Extensions.Http` 9.0
- `System.IdentityModel.Tokens.Jwt` 8.9
- `Microsoft.IdentityModel.Tokens` 8.9

### pfchangs.Api

ASP.NET Core Web API. References Core and Infrastructure.

| File | Purpose |
|---|---|
| `Program.cs` | DI registration, CORS, Swagger, JWT bearer auth, `MigrationHostedService` |
| `Controllers/PagesController.cs` | `GET /api/pages/{slug}`, `PUT /api/pages/{slug}` |
| `Controllers/PromotionsController.cs` | `GET /api/promotions?domain=&active=` |
| `Controllers/AuthController.cs` | `GET /api/auth/config` (public), `POST /api/auth/login` (local only, 403 if disabled), `POST /api/auth/aad-callback` (Entra only), `POST /api/auth/forgot-password` |
| `Controllers/AuditController.cs` | `POST /api/admin/audit` (Admin+), `GET /api/admin/audit` (SuperAdmin) |
| `Controllers/SearchController.cs` | `GET /api/search?q=` (public), `GET/PUT /api/admin/search-config` (Admin+) |
| `Controllers/LtoController.cs` | `GET /api/lto/section`, `PUT /api/lto/section`, `GET /api/lto/items`, `GET /api/lto/items/enabled`, `PUT /api/lto/items/{id}` |

**NuGet packages**
- `Swashbuckle.AspNetCore` 7
- `Microsoft.AspNetCore.OpenApi` 9.0.7
- `Microsoft.EntityFrameworkCore.Design` 9.0 (design-time only)

---

## Prerequisites

| Tool | Version |
|---|---|
| .NET SDK | 9.0+ |
| SQL Server LocalDB | Ships with Visual Studio; or install [SQL Server Express](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) |
| `dotnet-ef` global tool | `dotnet tool install --global dotnet-ef` |

---

## Running locally

```bash
cd backend
dotnet run --project pfchangs.Api --launch-profile http
```

The API binds to **http://localhost:5000**.

On first start `MigrationHostedService` will:
1. Create the `PFChangsDev` LocalDB database if it does not exist
2. Apply the `InitialCreate` migration
3. Seed one `Page` (slug `home`) and three `Promotion` rows (domain `homepage`)

---

## Endpoints

### Pages

```
GET /api/pages/{slug}
```

Returns the published page matching `slug`.

**200 OK**
```json
{
  "success": true,
  "data": {
    "id": 1,
    "slug": "home",
    "title": "P.F. Chang's | Asian Inspired | Chinese Food Restaurant",
    "heroJson": "{ \"headline\": \"...\", \"subheading\": \"...\" }",
    "sectionsJson": "[]"
  }
}
```

**404 Not Found**
```json
{
  "success": false,
  "data": null,
  "meta": null,
  "errors": { "general": ["Page 'home' not found."] }
}
```

---

### Promotions

```
GET /api/promotions?domain={domain}&active={true|false}
```

| Query param | Required | Default | Description |
|---|---|---|---|
| `domain` | yes | — | Filters by promotion domain tag (e.g. `homepage`) |
| `active` | no | `true` | Reserved for future inactive lookups; filtering is currently always by active+date window |

**200 OK**
```json
{
  "success": true,
  "data": [
    {
      "id": 1,
      "title": "Happy Hour",
      "body": "Join us Monday–Friday from 3–6 PM...",
      "imageUrl": "/images/promos/happy-hour.jpg",
      "domain": "homepage",
      "isActive": true,
      "startsAt": null,
      "endsAt": null
    }
  ]
}
```

**400 Bad Request** — when `domain` is missing
```json
{
  "success": false,
  "data": null,
  "meta": null,
  "errors": { "general": ["domain query parameter is required."] }
}
```

---

### Auth

```
GET  /api/auth/config
POST /api/auth/login
POST /api/auth/aad-callback
POST /api/auth/forgot-password
```

#### GET /api/auth/config

Public — no authentication required. Returns the auth provider configuration so the frontend login page
can decide which UI elements to render.

**200 OK**
```json
{
  "success": true,
  "data": {
    "localAuthEnabled": true,
    "provider": "Both",
    "entra": {
      "clientId": "...",
      "tenantId": "...",
      "redirectUri": "http://localhost:5173/auth/callback",
      "scopes": ["openid", "profile", "email"]
    }
  }
}
```

`provider` is one of `"Local"`, `"Entra"`, or `"Both"`. `entra` is `null` when Entra is not configured.

#### POST /api/auth/login

Local authentication. Returns HTTP 403 when `Auth:LocalAuthEnabled` is `false` (production).

**Request body**
```json
{ "email": "admin@pfchangs.com", "password": "secret" }
```

**200 OK**
```json
{
  "success": true,
  "data": {
    "user": { "id": "1", "email": "admin@pfchangs.com", "name": "Admin", "role": "SuperAdmin", "punchhUserId": null, "authProvider": "Local" },
    "token": "<jwt>",
    "refreshToken": "<opaque-token>"
  }
}
```

**403 Forbidden** — when `Auth:LocalAuthEnabled` is `false`
```json
{ "success": false, "errors": { "general": ["Local authentication is disabled."] } }
```

#### POST /api/auth/aad-callback

Entra ID callback. Returns HTTP 503 when `Auth:Entra:TenantId` is not configured.

**Request body**
```json
{ "token": "<aad-bearer-token-from-microsoft>" }
```

Returns the same `LocalSessionDto` shape as `/api/auth/login`, with `user.authProvider = "Entra"`.

#### POST /api/auth/forgot-password

Always returns 200 regardless of whether the email exists (prevents user enumeration).

```json
{ "success": true, "data": null }
```

---

### Search

```
GET /api/search?q={query}
```

Public — no authentication required. Returns grouped results across Pages and Promotions. Locations returns an empty array until the Location entity is built.

**Query parameters**

| Param | Required | Description |
|---|---|---|
| `q` | yes | Search term. Minimum length enforced by `SearchConfig.MinQueryLength` (default 2). |

**200 OK**
```json
{
  "success": true,
  "data": {
    "pages": [{ "id": 1, "title": "Home", "slug": "home" }],
    "promotions": [{ "id": 2, "title": "Happy Hour", "imageUrl": "...", "domain": "homepage" }],
    "locations": [],
    "meta": { "query": "happy", "totalResults": 2 }
  }
}
```

**400 Bad Request** — missing or too-short `q`
```json
{ "success": false, "errors": { "general": ["Search query must be at least 2 characters."] } }
```

---

### Search Config (Admin)

```
GET  /api/admin/search-config    — requires Admin or SuperAdmin JWT
PUT  /api/admin/search-config    — requires Admin or SuperAdmin JWT
```

Controls which content categories appear in search results and enforces query length limits. Stored in the single-row `SearchConfig` table — defaults are inserted on first access if the row is missing.

**PUT request body**
```json
{
  "pagesEnabled": true,
  "promotionsEnabled": true,
  "locationsEnabled": false,
  "maxResultsPerCategory": 10,
  "minQueryLength": 2
}
```

Validation: `maxResultsPerCategory` must be 1–50; `minQueryLength` must be 1–10.

---

### Audit Log (Admin)

```
POST /api/admin/audit    — requires Admin or SuperAdmin JWT
GET  /api/admin/audit    — requires SuperAdmin JWT
```

**POST body**
```json
{ "action": "DELETE_PAGE", "entityType": "Page", "entityId": "42", "detail": "Optional context" }
```

`performedBy` is extracted from the JWT `email` claim automatically — do not pass it in the body. The frontend calls `POST /api/admin/audit` inside every `onconfirm` callback on the `ConfirmModal` component (PRD §6.8).

---

### LTO (Limited Time Offer)

```
GET  /api/lto/section
PUT  /api/lto/section
GET  /api/lto/items
GET  /api/lto/items/enabled
PUT  /api/lto/items/{id}
```

`GET /api/lto/section` and `GET /api/lto/items/enabled` are public — called by the homepage to render the "Flavor in Bloom" section. `PUT` endpoints require an Admin+ JWT. The section is a singleton row (id=1) that is lazy-initialised on first read. There are always exactly 8 items, seeded by `DataSeeder`.

**PUT /api/lto/section body**
```json
{ "title": "Flavor in Bloom Menu", "subheadLine1": "Celebrate the season...", "subheadLine2": "Fresh flavors..." }
```

**PUT /api/lto/items/{id} body**
```json
{ "isEnabled": true, "name": "Miso Lobster Dumplings", "imageUrl": "/images/live/dish.jpg", "orderNowUrl": "https://order.pfchangs.com/", "seeDetailsUrl": "/menu" }
```

**404 Not Found** — when `id` does not match any item
```json
{ "success": false, "errors": { "general": ["LTO item 99 not found."] } }
```

---

### Swagger UI

```
GET /swagger
```

Available in Development only.

---

## API Contract

### ApiResponse\<T\> envelope

Every .NET API endpoint returns this JSON envelope:

```json
{
  "success": boolean,
  "data": T | null,
  "meta": { "page": number, "pageSize": number, "total": number } | null,
  "errors": { "[fieldName]": ["message"] } | null
}
```

The SvelteKit API client in `frontend/src/lib/server/api.ts` parses this envelope and throws a typed `ApiError` when `success` is `false`. The `errors` dictionary is keyed by field name for validation errors, or `"general"` for non-field errors.

### Verifying the contract locally

With both services running:

```bash
curl http://localhost:5000/api/pages/home
curl "http://localhost:5000/api/promotions?domain=homepage&active=true"
```

Both should return `{ "success": true, "data": { ... }, "meta": null, "errors": null }`.

### Seed data verification

The homepage hero fields (`heroHeadline`, `heroSubheading`, `heroCTAPrimaryText`, `heroCTAPrimaryUrl`, `heroCTASecondaryText`, `heroCTASecondaryUrl`) are populated with real content from `recon/content.md`. If they are empty, drop and recreate the local database to trigger a fresh seed:

```bash
# Drop and recreate (loses all local data)
sqllocaldb stop PFChangsDev15
sqllocaldb delete PFChangsDev15
sqllocaldb create PFChangsDev15
sqllocaldb start PFChangsDev15
# Then restart the API — MigrationHostedService re-applies migrations and reseeds
dotnet run --project pfchangs.Api
```

---

## Architecture rules

- Controllers depend on Core interfaces only — never on `AppDbContext` directly.
- `IPageRepository` and `IPromotionRepository` are the only seams between Api and Infrastructure.
- `MigrationHostedService` owns database lifecycle; nothing else calls `MigrateAsync`.
- `appsettings.Development.json` is gitignored and holds the LocalDB connection string. Production secrets live in Azure Key Vault.

---

## Adding a migration

```bash
cd backend
dotnet ef migrations add <MigrationName> \
  --project pfchangs.Infrastructure/pfchangs.Infrastructure.csproj \
  --startup-project pfchangs.Api/pfchangs.Api.csproj
```

Migrations are applied automatically on next startup via `MigrationHostedService`.

---

## Environment Configuration

### Required files

| File | Committed? | Purpose |
|---|---|---|
| `pfchangs.Api/appsettings.Example.json` | Yes | Template — copy to `appsettings.Development.json` |
| `pfchangs.Api/appsettings.Development.json` | No (gitignored) | Real local dev values |
| `frontend/.env.example` | Yes | Template — copy to `frontend/.env` |
| `frontend/.env` | No (gitignored) | Real local dev values |

### First-time setup

```bash
# Backend
cp backend/pfchangs.Api/appsettings.Example.json backend/pfchangs.Api/appsettings.Development.json
# Fill in the values marked REPLACE_WITH_... before running the API

# Frontend
cp frontend/.env.example frontend/.env
# Only PUBLIC_API_URL=http://localhost:5000 is required to start
```

### Key behaviours controlled by configuration

| Setting | Empty / false | Non-empty / true |
|---|---|---|
| `Auth:LocalAuthEnabled` | `POST /api/auth/login` returns 403; local auth services not registered | Email+password login active; JWT bearer registered at startup |
| `Auth:Entra:TenantId` | `POST /api/auth/aad-callback` returns 503; no Microsoft.Identity.Web registration | Entra ID SSO active; `GET /api/auth/config` returns `entra` block |
| `Punchh:BaseUrl` | `MockPunchhService` active — fixture data, no certification needed | `PunchhService` active — real loyalty API |
| `Email:SmtpHost` | `NullEmailService` active — emails silently dropped | `SmtpEmailService` active — real SMTP delivery |
| `RateLimiting:Disabled` | Rate limits enforced (production default) | All rate limit policies skipped (dev only) |
| `Preview:Secret` | Preview bypass disabled | Correct secret in query string unlocks unpublished pages |

### What never goes in source control

- Real JWT secrets
- Real Olo API keys
- Real Punchh credentials
- Real SMTP passwords
- Real Google Maps server API key
- Any value from Azure Key Vault

---

## Running Unit Tests

```bash
cd backend
dotnet test PFChangs.Tests/PFChangs.Tests.csproj
```

Runs all 274 tests across suites. All must pass. CI runs this on every push.

### Test suites

| File | Tests | What it covers |
|---|---|---|
| `Api/ApiResponseEnvelopeTests.cs` | 4 | `ApiResponse<T>` camelCase serialisation, `Ok`/`Fail` shape, errors keyed by field |
| `Frontend/AppTypesTests.cs` | 25 | `app.d.ts`, `src/lib/types/api.ts`, `src/lib/types/auth.ts`, `src/lib/server/api.ts` — file existence, Locals shape, all four roles, `authProvider`, `ApiResponse` fields, six hero fields, `MicrosoftJwtPayload`, `LocalJwtPayload`, type guards, `AuthConfigDto`, `LocalSessionDto`, `AadSessionDto`, `AuthUser.authProvider`, auth functions, `LtoSectionDto`, `LtoItemDto` |
| `Frontend/ApiClientTests.cs` | 37 | `src/lib/server/api.ts` — file location, imports, auth/content functions, 204 handling, `ApiError` throwing, Bearer header, safety checks, LTO functions (`fetchLtoSection`, `updateLtoSection`, `fetchLtoItems`, `fetchEnabledLtoItems`, `updateLtoItem`) |
| `Frontend/HooksTests.cs` | 28 | `src/hooks.server.ts` — file existence, type guard imports, cookie constants, httpOnly/secure/sameSite, cookie helpers, locals initialisation, locals population, `normalisedUser` (oid, preferred_username, Viewer default), local-only refresh rotation, new cookies on refresh, 302 admin redirect, `ADMIN_PUBLIC_ROUTES`, `/auth/callback`, preview mode from search param, no `Preview:Secret` in hooks |
| `Frontend/PageMetaTests.cs` | 21 | `PageMeta.svelte` (title/description/canonical/noindex/previewMode props, org name append, canonical link, robots index/noindex, OG tags, Twitter Card, JSON-LD @html), `jsonLd.ts` (buildRestaurantJsonLd, buildFaqJsonLd with 4 questions, buildWebsiteJsonLd with SearchAction), homepage usage |
| `Frontend/LayoutTests.cs` | 26 | `+layout.server.ts` (user/previewMode/authProvider), `+layout.svelte` (app.css, Nav, Footer, CookieConsentBanner, preview banner, main landmark, aria-label), `Nav.svelte` (user prop, no offers/beverages, transparent header, #000000 nav, admin link), `Footer.svelte` (privacy-policy, cookie-policy, terms-of-use, also-of-interest bar), `CookieConsentBanner.svelte` (file exists) |
| `Frontend/CookieConsentTests.cs` | 21 | `CookieConsentBanner.svelte` — file existence, consent_preferences cookie name, 365-day expiry, getCookie/setCookie helpers, analytics=false default, /admin hidden, tracking notice copy, privacy-policy/terms-of-use links, here. link, acceptAll(), black accept button, fixed position, bottom: 0, z-index: 1000, prefsModalOpen, analyticsEnabled toggle, savePreferences(), no hardcoded hex |
| `Frontend/ConfirmModalTests.cs` | 12 | `ConfirmModal.svelte` — runes mode, title/message/variant/onconfirm/oncancel props, role=dialog, aria-modal, Escape key, fixed overlay, var(--pfc-red) danger variant |
| `Frontend/SearchPageTests.cs` | 10 | `search/+page.server.ts` (q param, fetchSearch, query passthrough), `search/+page.svelte` (form, no-results state, PageMeta), `SearchResultGroup.svelte` (heading/items props) |
| `Controllers/PagesControllerTests.cs` | 5 | `GET /api/pages/{slug}` happy path, 404, `PUT` update, all 6 hero fields forwarded |
| `Controllers/PromotionsControllerTests.cs` | 2 | 200 with DTOs, 400 on empty domain |
| `Controllers/AuthControllerTests.cs` | 13 | `GetConfig` (2), `Login` (5 incl. LocalAuthDisabled → 403), `ForgotPassword` (2), `AadCallback` (3 incl. Entra disabled → 503) |
| `Services/AuthConfigServiceTests.cs` | 4 | LocalOnly, EntraOnly, Both, Neither (fallback to Local) |
| `Frontend/AuthLoginPageTests.cs` | 9 | Server/Svelte file existence, `redirectTo` param, `access_token` cookie, `refresh_token` cookie, email input, password input, `PageMeta`, Microsoft button |
| `Frontend/AuthCallbackPageTests.cs` | 6 | Server/Svelte file existence, `code` param extraction, `redirect(302`, error param, `PageMeta` |
| `Controllers/AuditControllerTests.cs` | 7 | POST 200 with valid body, 400 on empty action/entityType, performedBy from JWT email, GET paged results, out-of-range pageSize normalised, detail >1000 chars fails |
| `Controllers/SearchControllerTests.cs` | 8 | Null/empty q → 400, too-short q → 400 with message, valid query → 200, whitespace trimmed, GetConfig returns current config, UpdateConfig saves, invalid maxResults → 400 |
| `Controllers/CarouselSlidesControllerTests.cs` | 10 | `GET /api/carousel` (all 8), `GET /api/carousel/enabled`, `PUT /api/carousel/{slot}` (valid + 404 + 400 placement), textPlacement/buttonPlacement forwarded |
| `Controllers/LtoControllerTests.cs` | 11 | `GetSection` (200, all fields), `UpdateSection` (200, repo forwarded), `GetItems` (200, 8 items, all fields), `GetEnabledItems` (200, filtered, correct repo method), `UpdateItem` (200, 404 when missing, repo forwarded) |
| `Frontend/CarouselAdminPageTests.cs` | 18 | Server/Svelte file existence, `fetchCarouselSlides`, `saveSlide` action, placement fields, `isEnabled`, `tab-bar`, `tab-panel`, `activeTab`, homepage `fetchEnabledCarouselSlides` |
| `Frontend/LtoAdminPageTests.cs` | 21 | Server/Svelte file existence, `fetchLtoSection`, `fetchLtoItems`, parallel load, `saveSection`/`saveItem` actions, all form fields, `PageMeta`, `AdminPageHead`, tab UI, `reset: false`, homepage `fetchEnabledLtoItems` |
| `Services/MockPunchhServiceTests.cs` | 4 | Known/unknown member lookup, known/unknown offers |
| `Services/NullEmailServiceTests.cs` | 2 | `SendAsync` never throws, completes successfully |
| `Services/OloServiceCacheTests.cs` | 1 | Second call returns cached result, `IHttpClientFactory` not called twice |
| `Validators/UpdatePageRequestValidatorTests.cs` | 2 | Valid payload passes, headline >200 chars fails |
| `Validators/LoginRequestValidatorTests.cs` | 3 | Valid credentials pass, bad email fails, short password fails |
| `Configuration/ConfigurationTests.cs` | 4 | `appsettings.Example.json` valid JSON, all 8 keys present, empty service credentials |
| `Static/RobotsTxtTests.cs` | 6 | `robots.txt` exists, disallows `/admin` `/api` `/account`, `User-agent: *` |
| `Infrastructure/DockerComposeTests.cs` | 5 | `docker-compose.yml` has SQL Server service, healthcheck, port 1433, named volume |
| `Infrastructure/AzurePipelineTests.cs` | 7 | `azure-pipelines.yml` structure — stages, main-only deploy, coverage threshold, warnings |

### Coverage

```bash
dotnet test PFChangs.Tests/PFChangs.Tests.csproj \
  --collect:"XPlat Code Coverage" \
  --results-directory ./coverage
```

Coverage report is written to `./coverage/`. CI requires ≥70% line coverage on `pfchangs.Core`.

---

## Building

```bash
cd backend
dotnet build "pfchangs website 4.0.sln"
```

Must produce **0 errors, 0 warnings**. CI enforces this on every push.
