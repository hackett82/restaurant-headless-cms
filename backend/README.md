# PF Chang's Backend

.NET 9 Web API backing the PF Chang's website clone. Three-layer clean architecture: domain core, infrastructure, and HTTP API.

---

## Projects

```
backend/
├── pfchangs.Core/           Domain entities, interfaces, shared types (no framework deps)
├── pfchangs.Infrastructure/ EF Core data access, repositories, startup services
├── pfchangs.Api/            ASP.NET Core Web API — controllers, DI wiring, Swagger
└── pfchangs website 4.0.sln Solution file
```

### pfchangs.Core

Pure domain layer. No NuGet dependencies outside the .NET BCL.

| File | Purpose |
|---|---|
| `Entities/Page.cs` | CMS page — slug, title, hero JSON, sections JSON, published flag |
| `Entities/Promotion.cs` | Marketing promotion — title, body, image URL, domain tag, active window |
| `Common/ApiResponse<T>` | Uniform envelope record with `Ok(data)` and `Fail(error)` factory methods |
| `Repositories/IPageRepository` | `GetBySlugAsync(string slug)` |
| `Repositories/IPromotionRepository` | `GetActiveByDomainAsync(string domain)` |

### pfchangs.Infrastructure

Data access layer. References Core only.

| File | Purpose |
|---|---|
| `Data/AppDbContext.cs` | EF Core 9 `DbContext`; unique index on `Page.Slug` |
| `Data/DataSeeder.cs` | Idempotent seed: home page + 3 homepage promotions |
| `Repositories/PageRepository.cs` | Queries published pages by slug |
| `Repositories/PromotionRepository.cs` | Queries active promotions in date window by domain |
| `Services/MigrationHostedService.cs` | `IHostedService` that runs `MigrateAsync` + `DataSeeder` on startup |
| `Migrations/` | EF-generated migration history |

**NuGet packages**
- `Microsoft.EntityFrameworkCore.SqlServer` 9.0
- `Microsoft.EntityFrameworkCore.Design` 9.0 (design-time only, `PrivateAssets=all`)
- `Microsoft.Extensions.Hosting.Abstractions` 9.0

### pfchangs.Api

ASP.NET Core Web API. References Core and Infrastructure.

| File | Purpose |
|---|---|
| `Program.cs` | DI registration, CORS, Swagger, `MigrationHostedService` |
| `Controllers/PagesController.cs` | `GET /api/pages/{slug}` |
| `Controllers/PromotionsController.cs` | `GET /api/promotions?domain=&active=` |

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

## Building

```bash
cd backend
dotnet build "pfchangs website 4.0.sln"
```

Must produce **0 errors, 0 warnings**. CI enforces this on every push.
