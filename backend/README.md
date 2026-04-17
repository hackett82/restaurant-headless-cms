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
| `Common/ApiResponse<T>` | Uniform envelope record with `Ok(data)` and `Fail(error)` factory methods |
| `DTOs/LoginRequest.cs` | `LoginRequest`, `ForgotPasswordRequest`, `LoginResponse` records |
| `Repositories/IPageRepository` | `GetBySlugAsync`, `UpdateHeroAsync` |
| `Repositories/IPromotionRepository` | `GetActiveByDomainAsync(string domain)` |
| `Services/IEmailService` | `SendAsync(to, subject, htmlBody)` |
| `Services/IPunchhService` | `GetMemberAsync`, `GetOffersAsync` |
| `Services/IOloService` | `GetRestaurantsAsync` |
| `Services/IJwtService` | `GenerateToken(userId, email, role)` |
| `Validators/UpdatePageRequestValidator` | FluentValidation — URL format, headline max-length |
| `Validators/LoginRequestValidator` | FluentValidation — email format, password min-length |

### pfchangs.Infrastructure

Data access and service implementation layer. References Core only.

| File | Purpose |
|---|---|
| `Data/AppDbContext.cs` | EF Core 9 `DbContext`; unique index on `Page.Slug` |
| `Data/DataSeeder.cs` | Idempotent seed: home page + 3 homepage promotions |
| `Repositories/PageRepository.cs` | Queries published pages by slug |
| `Repositories/PromotionRepository.cs` | Queries active promotions in date window by domain |
| `Services/MigrationHostedService.cs` | `IHostedService` that runs `MigrateAsync` + `DataSeeder` on startup |
| `Services/NullEmailService.cs` | `IEmailService` no-op — registered when `Email:SmtpHost` is absent |
| `Services/MockPunchhService.cs` | `IPunchhService` stub — registered when `Punchh:BaseUrl` is absent |
| `Services/OloService.cs` | `IOloService` stub — caches restaurant list, uses `IHttpClientFactory` |
| `Services/JwtService.cs` | `IJwtService` — signs HS256 tokens from `Jwt:Secret` config |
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
| `Program.cs` | DI registration, CORS, Swagger, `MigrationHostedService` |
| `Controllers/PagesController.cs` | `GET /api/pages/{slug}`, `PUT /api/pages/{slug}` |
| `Controllers/PromotionsController.cs` | `GET /api/promotions?domain=&active=` |
| `Controllers/AuthController.cs` | `POST /api/auth/login`, `POST /api/auth/forgot-password` |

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
{ "success": false, "error": "Page 'home' not found." }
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
{ "success": false, "error": "domain query parameter is required." }
```

---

### Swagger UI

```
GET /swagger
```

Available in Development only.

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

Runs all 24 tests across three suites. All must pass. CI runs this on every push.

### Test suites

| File | Tests | What it covers |
|---|---|---|
| `Controllers/PagesControllerTests.cs` | 5 | `GET /api/pages/{slug}` happy path, 404, `PUT` update, all 6 hero fields forwarded |
| `Controllers/PromotionsControllerTests.cs` | 2 | 200 with DTOs, 400 on empty domain |
| `Controllers/AuthControllerTests.cs` | 4 | Login 200, login 400 on empty fields, forgot-password calls `IEmailService` |
| `Services/MockPunchhServiceTests.cs` | 4 | Known/unknown member lookup, known/unknown offers |
| `Services/NullEmailServiceTests.cs` | 2 | `SendAsync` never throws, completes successfully |
| `Services/OloServiceCacheTests.cs` | 1 | Second call returns cached result, `IHttpClientFactory` not called twice |
| `Validators/UpdatePageRequestValidatorTests.cs` | 2 | Valid payload passes, headline >200 chars fails |
| `Validators/LoginRequestValidatorTests.cs` | 3 | Valid credentials pass, bad email fails, short password fails |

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
