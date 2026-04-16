# PF Chang's — backend/CLAUDE.md

Rules for every Claude Code agent working inside `/backend`. Read this file
before writing any C# code. The root `/CLAUDE.md` also applies — this file
adds backend-specific rules on top of it.

---

## Solution Structure

```
backend/
├── PFChangs.sln
├── PFChangs.Core/              Domain layer — zero framework dependencies
│   ├── Entities/               EF Core entity classes (POCOs)
│   ├── Interfaces/             Repository interfaces, service interfaces
│   ├── DTOs/                   Request/response record types
│   ├── Validators/             FluentValidation validators
│   └── Enums/                  Shared enum types
├── PFChangs.Infrastructure/    Data + external services layer
│   ├── Data/
│   │   ├── AppDbContext.cs
│   │   ├── Migrations/         NEVER edit these files by hand — see EF Core rules
│   │   ├── DataSeeder.cs
│   │   └── AuditLogInterceptor.cs
│   ├── Repositories/           IRepository implementations
│   ├── Services/
│   │   ├── OloService.cs       Implements IOloService
│   │   ├── MockPunchhService.cs Implements IPunchhService (fixture data)
│   │   ├── PunchhService.cs    Implements IPunchhService (real Punchh API)
│   │   ├── NullEmailService.cs Implements IEmailService (no-op)
│   │   ├── SmtpEmailService.cs Implements IEmailService (MailKit)
│   │   ├── LocalImageStorage.cs
│   │   └── AzureBlobImageStorage.cs
│   └── MigrationHostedService.cs
├── PFChangs.Api/               Presentation layer — ASP.NET Core
│   ├── Controllers/
│   ├── Middleware/
│   │   ├── GlobalExceptionMiddleware.cs
│   │   └── RateLimitRejectionHandler.cs
│   ├── Auth/
│   │   └── AppAuthorizationMiddlewareResultHandler.cs  (403 logging)
│   ├── Program.cs
│   ├── appsettings.json
│   ├── appsettings.Development.json   (gitignored — contains dev secrets)
│   └── appsettings.Example.json       (committed — placeholder values only)
└── PFChangs.Tests/
    ├── Unit/
    └── Integration/
```

---

## Clean Architecture — Layer Rules

### PFChangs.Core
- Contains: entity POCOs, repository interfaces (`ILocationRepository`, etc.),
  service interfaces (`IOloService`, `IPunchhService`, `IEmailService`,
  `IImageStorageService`), DTO records, FluentValidation validators, enums.
- Must not reference: EF Core, ASP.NET Core, MailKit, ImageSharp, HttpClient,
  or any infrastructure concern. Zero NuGet packages beyond
  `FluentValidation` and `Microsoft.Extensions.Logging.Abstractions`.
- If you find yourself writing `using Microsoft.EntityFrameworkCore` in Core,
  stop and move the code to Infrastructure.

### PFChangs.Infrastructure
- Contains: `AppDbContext`, EF Core repository implementations, migration files,
  `DataSeeder`, concrete service implementations (Olo, Punchh, email, image).
- May reference: `PFChangs.Core`, EF Core, MailKit, SixLabors.ImageSharp,
  `System.Net.Http.HttpClient`, Azure.Storage.Blobs.
- Must not reference: `PFChangs.Api`, ASP.NET Core controllers or routing.

### PFChangs.Api
- Contains: ASP.NET Core controllers, `Program.cs`, middleware, auth handlers.
- Controllers contain zero business logic. They: validate the request (via
  FluentValidation), call a service or repository from Core, map the result to a
  DTO, and return an `ApiResponse<T>`.
- May reference: `PFChangs.Core`, `PFChangs.Infrastructure` (for DI wiring in
  `Program.cs` only — controllers depend on interfaces, not concrete classes).

---

## API Response Envelope — Always Use This

Every controller action returns `ApiResponse<T>`. Never return raw objects,
`IActionResult` with anonymous types, or bare `Ok(data)` without the envelope.

```csharp
// PFChangs.Core/DTOs/ApiResponse.cs
public record ApiResponse<T>
{
    public bool Success { get; init; }
    public T? Data { get; init; }
    public PaginationMeta? Meta { get; init; }
    public Dictionary<string, string[]>? Errors { get; init; }

    public static ApiResponse<T> Ok(T data, PaginationMeta? meta = null)
        => new() { Success = true, Data = data, Meta = meta };

    public static ApiResponse<T> Fail(Dictionary<string, string[]> errors)
        => new() { Success = false, Errors = errors };
}
```

```csharp
// CORRECT controller action
[HttpGet("{slug}")]
public async Task<ActionResult<ApiResponse<PageDto>>> GetPage(string slug)
{
    var page = await _pageRepository.GetBySlugAsync(slug);
    if (page is null) return NotFound(ApiResponse<PageDto>.Fail(
        new() { ["slug"] = ["Page not found."] }));
    return Ok(ApiResponse<PageDto>.Ok(page.ToDto()));
}
```

---

## IOloService — Critical Rules

`IOloService` is defined in `PFChangs.Core/Interfaces/IOloService.cs`.
`OloService` in `PFChangs.Infrastructure` implements it.

**Controllers never call the Olo API directly.** Always inject `IOloService`.

```csharp
// CORRECT
public class OrdersController(IOloService oloService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<ApiResponse<OrderConfirmationDto>>> Submit(
        SubmitOrderRequest request)
    {
        var result = await oloService.SubmitOrderAsync(request);
        return Ok(ApiResponse<OrderConfirmationDto>.Ok(result));
    }
}
```

```csharp
// WRONG — never do this
public class OrdersController(HttpClient http) : ControllerBase
{
    var response = await http.PostAsync("https://api.olo.com/v1.1/baskets/...", ...); // ❌
}
```

There is no `MenuItem` entity in the database. Menu data comes from Olo
exclusively. `OloService` caches the menu response for 5 minutes using
`IMemoryCache`. Do not attempt to create a `MenuItem` EF Core entity.

---

## IPunchhService — Registration Pattern

```csharp
// Program.cs — conditional registration
if (string.IsNullOrEmpty(builder.Configuration["Punchh:BaseUrl"]))
    builder.Services.AddScoped<IPunchhService, MockPunchhService>();
else
    builder.Services.AddScoped<IPunchhService, PunchhService>();
```

`MockPunchhService` returns fixture data:
- Balance: 1,250 points, Gold tier, 20% to Jade
- History: 3 sample transactions
- Offers: 2 sample offers ("Free Lettuce Wraps", "10% off your next order")

Never hardcode Punchh credentials in source. They come from Key Vault via the
`Punchh:ApiKey`, `Punchh:BaseUrl`, `Punchh:ClientId`, `Punchh:ClientSecret`
configuration keys.

---

## IEmailService — Registration Pattern

```csharp
// Program.cs — conditional registration
if (string.IsNullOrEmpty(builder.Configuration["Email:SmtpHost"]))
    builder.Services.AddScoped<IEmailService, NullEmailService>();
else
    builder.Services.AddScoped<IEmailService, SmtpEmailService>();
```

`NullEmailService.SendAsync` logs a debug message and returns `Task.CompletedTask`.
It never throws. This means email-related features work correctly in development
without an SMTP server configured.

`SmtpEmailService` uses MailKit. SMTP credentials come from Key Vault via
`Email:SmtpHost`, `Email:SmtpPort`, `Email:Username`, `Email:Password`,
`Email:FromAddress`, `Email:FromName`.

Three templates exist in `EmailTemplates.cs` (static HTML strings):
`ReservationConfirmation`, `CateringInquiryConfirmation`, `PasswordReset`.

Email sends are fire-and-forget for reservations and catering (the DB record is
saved first; if email fails, the user still gets a 201). Password reset email is
synchronous (the endpoint waits for SendAsync before returning). Always log
`EmailSendFailed` to App Insights on exception — never let an email failure
propagate as a 500 to the caller.

---

## IImageStorageService — Registration Pattern

```csharp
if (builder.Configuration["ImageStorage:Provider"] == "azure")
    builder.Services.AddScoped<IImageStorageService, AzureBlobImageStorage>();
else
    builder.Services.AddScoped<IImageStorageService, LocalImageStorage>();
```

Image upload pipeline (applies to both implementations):
1. Validate MIME type — accept only `image/jpeg`, `image/png`, `image/webp`
2. Resize to max 1200px wide using SixLabors.ImageSharp, preserving aspect ratio
3. Convert to WebP
4. Generate thumbnail at 400px wide with `-thumb` suffix
5. Save both variants. Return `{ url, thumbnailUrl }` to the controller.
6. The controller then creates an `ImageAsset` entity with the returned URLs plus
   the `AltText`, `AriaLabel`, `AriaHidden`, `AriaDescribedBy` from the request.

**ImageAsset.AltText is required when AriaHidden is false.** The
`ImageAssetValidator` in Core enforces this. If the request has `AriaHidden=false`
and an empty `AltText`, return HTTP 422.

---

## FluentValidation — Required for All Inputs

Every controller input DTO has a corresponding validator in `PFChangs.Core/Validators/`.
Validators are registered automatically via `AddValidatorsFromAssembly`.

```csharp
// Program.cs
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<IAssemblyMarker>();
```

Validation failures automatically return HTTP 422 Unprocessable Entity with the
standard `ApiResponse<T>` envelope where `Errors` is keyed by field name. The
SvelteKit frontend reads the field-keyed errors and maps them to inline form
error display.

Never do manual validation in controllers (`if (string.IsNullOrEmpty(...))`).
All validation logic belongs in a `AbstractValidator<T>` class in Core.

---

## EF Core Conventions

### CRITICAL: Never write migration files by hand

**This is the most important rule in this file.** Hand-written migration files
compile without errors but are silently skipped by the EF Core runtime migrator.
The result is a mismatch between the C# entity model and the actual database
schema — a class of bug that is extremely difficult to diagnose because no error
is thrown at startup or at query time.

```bash
# CORRECT — always generate migrations with the CLI
dotnet ef migrations add AddLocationContentFields \
  --project PFChangs.Infrastructure \
  --startup-project PFChangs.Api

# WRONG — never create files in Migrations/ directly
# Never copy-paste from another migration and edit it
# Never write EF Core migration syntax by hand
```

**Recovery procedure** if a hand-written migration exists:
1. Delete the hand-written `.cs` file from `Migrations/`
2. Run `dotnet ef migrations add {SameName} --project PFChangs.Infrastructure --startup-project PFChangs.Api`
3. Review the generated `Up()` and `Down()` to confirm they match the intended change
4. Commit the generated file

### Migration naming
Migration names must be descriptive PascalCase describing the schema change:

| Correct | Wrong |
|---|---|
| `AddLocationContentFields` | `Update` |
| `AddFullTextSearchIndexes` | `Fix` |
| `AddPunchhUserIdToIdentity` | `Migration1` |
| `AddImageAssetTable` | `Change` |

### Complete migration list (in order)
1. `InitialCreate`
2. `AddLocationContentFields`
3. `AddFullTextSearchIndexes`
4. `AddPunchhUserIdToIdentity`
5. `AddImageAssetTable`

### Auto-migration on startup
`MigrationHostedService` calls `context.Database.MigrateAsync()` on startup.
This is idempotent — running it on a database that is already up to date does
nothing. Do not call `EnsureCreated()` anywhere — it bypasses migrations.

### No raw SQL
Use EF Core LINQ queries for all standard operations. The only exception is
full-text search, which uses `EF.Functions.Contains()` (not raw SQL string
interpolation). If you find yourself writing `context.Database.ExecuteSqlRawAsync`
with string interpolation, stop — use parameterised raw SQL or a LINQ approach.

### Audit log interceptor
`AuditLogInterceptor` overrides `SaveChangesAsync`. For every entity in
`Added`, `Modified`, or `Deleted` state, it writes one row to `AdminAuditLog`
with: `UserId`, `UserEmail`, `Action`, `EntityType`, `EntityId`,
`ChangesJson` (before/after snapshot), `Timestamp`.

Audit log rows are immutable. There is no `UPDATE` or `DELETE` on `AdminAuditLog`.
The repository for audit log is read-only (`IReadOnlyList<AdminAuditLog>`).

---

## Page Entity — Homepage CMS Fields

The `Page` entity includes these fields to support the homepage CMS proof of
concept. All six are editable via the admin and must be exposed in `PageDto`:

```csharp
// PFChangs.Core/Entities/Page.cs — CMS-editable hero fields
public string HeroHeadline { get; set; } = string.Empty;
public string HeroSubheading { get; set; } = string.Empty;
public string HeroCTAPrimaryText { get; set; } = string.Empty;
public string HeroCTAPrimaryUrl { get; set; } = string.Empty;
public string HeroCTASecondaryText { get; set; } = string.Empty;
public string HeroCTASecondaryUrl { get; set; } = string.Empty;
```

`PagesController` must expose both GET and PUT for these fields:

```csharp
// GET /api/pages/{slug} — already exists, returns PageDto including hero fields

// PUT /api/pages/{slug} — add this action
[HttpPut("{slug}")]
public async Task<ActionResult<ApiResponse<PageDto>>> UpdatePage(
    string slug, UpdatePageRequest request)
{
    var page = await _pageRepo.GetBySlugIncludingUnpublishedAsync(slug);
    if (page is null) return NotFound(ApiResponse<PageDto>.Fail(
        new() { ["slug"] = ["Page not found."] }));

    page.HeroHeadline       = request.HeroHeadline;
    page.HeroSubheading     = request.HeroSubheading;
    page.HeroCTAPrimaryText = request.HeroCTAPrimaryText;
    page.HeroCTAPrimaryUrl  = request.HeroCTAPrimaryUrl;
    page.HeroCTASecondaryText = request.HeroCTASecondaryText;
    page.HeroCTASecondaryUrl  = request.HeroCTASecondaryUrl;

    await _pageRepo.SaveAsync();
    return Ok(ApiResponse<PageDto>.Ok(page.ToDto()));
}
```

The `DataSeeder` must populate these fields for the `home` slug with the exact
text values from `recon/content.md`.

---

## ASP.NET Core Identity + 2FA

Four roles are seeded by `DataSeeder.cs` using `RoleManager<IdentityRole>`:
`SuperAdmin`, `ContentEditor`, `LocationManager`, `Viewer`.

TOTP 2FA is built into ASP.NET Core Identity. It is required only for
`SuperAdmin` accounts. The 2FA enforcement check happens in the login action:
after password validation, if the user is in the `SuperAdmin` role and
`TwoFactorEnabled` is false, return HTTP 403 with
`{ "errors": { "2fa": ["SuperAdmin accounts must set up 2FA before logging in."] } }`.

Recovery codes are generated by `UserManager.GenerateNewTwoFactorRecoveryCodesAsync`.
The `/admin/users` page shows a "Reset 2FA" button (SuperAdmin only) which calls
`UserManager.ResetAuthenticatorKeyAsync`.

---

## JWT Configuration

```json
// appsettings.Example.json
{
  "Jwt": {
    "Secret": "REPLACE_WITH_64_CHAR_RANDOM_STRING",
    "Issuer": "https://api.pfchangs.com",
    "Audience": "https://pfchangs.com",
    "ExpiryMinutes": 60
  }
}
```

JWT expiry is 1 hour. Refresh tokens are opaque strings stored in
`AspNetUserTokens` (provider: `PFChangs`, name: `RefreshToken`). They are
single-use and rotated on every call to `POST /api/auth/refresh`. Invalidate all
refresh tokens for a user on password change.

The JWT secret comes from Key Vault in production (`Jwt--Secret`). Never commit
a real secret to `appsettings.Example.json`.

---

## Verifying API Endpoints Locally

Use one of these three methods to verify endpoints are working — no additional
tooling required:

**Swagger UI (recommended):** `http://localhost:5000/swagger`
Click an endpoint, "Try it out", enter params, "Execute". Shows the full request
and response including status codes and headers.

**Browser address bar (GET requests only):**
```
http://localhost:5000/api/pages/home
http://localhost:5000/api/promotions?domain=homepage&active=true
```

**curl (built into Windows 10/11):**
```cmd
curl http://localhost:5000/api/pages/home
curl "http://localhost:5000/api/promotions?domain=homepage&active=true"
```

The API port is whatever appears in the `Now listening on:` line in the terminal
where `dotnet run` is running. Check `Properties/launchSettings.json` →
`applicationUrl` if the terminal output has scrolled away.

---

## Application Insights Logging

### Setup in Program.cs
```csharp
builder.Services.AddApplicationInsightsTelemetry();
```
Connection string is read automatically from `APPLICATIONINSIGHTS_CONNECTION_STRING`
environment variable. No code change needed between dev and production.

### Custom event structure
Every custom App Insights event must include these properties:

```csharp
var properties = new Dictionary<string, string>
{
    ["UserId"]      = userId ?? "anonymous",
    ["UserEmail"]   = userEmail ?? "anonymous",
    ["UserRole"]    = userRole ?? "none",
    ["Route"]       = httpContext.Request.Path,
    ["HttpMethod"]  = httpContext.Request.Method,
    ["StatusCode"]  = statusCode.ToString(),
    ["Timestamp"]   = DateTimeOffset.UtcNow.ToString("O"),
};
telemetryClient.TrackEvent(eventName, properties);
```

### Named events — use these exact strings
| Event name | When to fire |
|---|---|
| `AuthorisationDenied` | 403 from any `[Authorize]` attribute |
| `RateLimitBreached` | Any 429 rejection |
| `OloApiError` | Any exception thrown by `OloService` |
| `PunchhApiError` | Any exception thrown by `PunchhService` |
| `PunchhTokenFetchFailed` | When loyalty token fetch fails during order submit |
| `EmailSendFailed` | Any exception thrown by `SmtpEmailService.SendAsync` |
| `ImageUploadFailed` | Any exception in `IImageStorageService.SaveAsync` |
| `PreviewSecretInvalid` | Wrong preview secret on `PagesController` |

### Production error responses — never leak internals
```csharp
// GlobalExceptionMiddleware.cs
var isDev = env.IsDevelopment();
var message = isDev ? exception.Message : "An unexpected error occurred.";
// Stack trace: only in dev, never in prod
```

All exception detail — stack traces, SQL error messages, Olo API error bodies —
goes to App Insights only. The client always receives the sanitised message.

---

## Rate Limiting — Program.cs Configuration

```csharp
builder.Services.AddRateLimiter(options =>
{
    options.AddPolicy("auth",      httpContext => RateLimitPartition.GetFixedWindowLimiter(
        GetClientIp(httpContext), _ => new() { PermitLimit = 10,  Window = TimeSpan.FromMinutes(1) }));
    options.AddPolicy("olo-menu",  httpContext => RateLimitPartition.GetFixedWindowLimiter(
        GetClientIp(httpContext), _ => new() { PermitLimit = 30,  Window = TimeSpan.FromMinutes(1) }));
    options.AddPolicy("search",    httpContext => RateLimitPartition.GetFixedWindowLimiter(
        GetClientIp(httpContext), _ => new() { PermitLimit = 20,  Window = TimeSpan.FromMinutes(1) }));
    options.AddPolicy("proximity", httpContext => RateLimitPartition.GetFixedWindowLimiter(
        GetClientIp(httpContext), _ => new() { PermitLimit = 30,  Window = TimeSpan.FromMinutes(1) }));
    options.AddPolicy("public",    httpContext => RateLimitPartition.GetFixedWindowLimiter(
        GetClientIp(httpContext), _ => new() { PermitLimit = 120, Window = TimeSpan.FromMinutes(1) }));

    options.OnRejected = async (context, token) =>
    {
        context.HttpContext.Response.StatusCode = 429;
        context.HttpContext.Response.Headers.RetryAfter = "60";
        // Log RateLimitBreached event to App Insights here
        await context.HttpContext.Response.WriteAsJsonAsync(
            ApiResponse<object>.Fail(new() { ["rateLimit"] = ["Too many requests. Please try again later."] }),
            token);
    };
});
```

Disable in development by checking `builder.Configuration.GetValue<bool>("RateLimiting:Disabled")`.

---

## Content Preview

```csharp
// PagesController.cs
[HttpGet("{slug}")]
public async Task<ActionResult<ApiResponse<PageDto>>> GetPage(
    string slug,
    [FromQuery] bool preview = false,
    [FromQuery] string? secret = null)
{
    if (preview)
    {
        var expectedSecret = _configuration["Preview:Secret"];
        if (secret != expectedSecret)
            return Unauthorized(ApiResponse<PageDto>.Fail(
                new() { ["secret"] = ["Invalid preview secret."] }));
        // Return page regardless of IsPublished
        var page = await _pageRepo.GetBySlugIncludingUnpublishedAsync(slug);
        return page is null ? NotFound(...) : Ok(ApiResponse<PageDto>.Ok(page.ToDto()));
    }

    // Normal path — published only
    var publishedPage = await _pageRepo.GetBySlugAsync(slug);
    return publishedPage is null ? NotFound(...) : Ok(ApiResponse<PageDto>.Ok(publishedPage.ToDto()));
}
```

`Preview:Secret` comes from Key Vault (`Preview--Secret`). The preview secret
must never appear in any API response body, log message, or error message.
If the wrong secret is provided, return 401 with a generic message only.

---

## DataSeeder.cs Rules

- Check for empty tables before seeding (idempotent)
- Seed passwords for dev users come from `appsettings.Development.json`
  under `Seed:AdminPassword` and `Seed:EditorPassword` — never hardcoded
- Seed data must populate all 22 Location columns for all 5 seeded locations
- Seed data must include ImageAsset records with `AltText` populated
- Seed data must populate the `home` Page slug with the exact hero text from
  `recon/content.md` — do not invent placeholder text
- Never call `DataSeeder` in production (check `env.IsDevelopment()`)

---

## Controller Naming Conventions

| Concern | Convention |
|---|---|
| Controller class | `{Resource}Controller` (e.g. `LocationsController`) |
| GET list | `GetAll` or `Get` + query params |
| GET single | `Get{Resource}` (e.g. `GetPage`) |
| POST create | `Create` |
| PUT full update | `Update` |
| PATCH partial | `Update{Field}` (e.g. `UpdateHours`, `UpdateStatus`) |
| DELETE | `Delete` |
| Route prefix | `[Route("api/[controller]")]` lowercased (e.g. `/api/locations`) |

All admin-only actions must have `[Authorize(Roles = "SuperAdmin,ContentEditor")]`
(or the appropriate role subset) on the action or the controller class. Never
rely on client-side role checks as the only guard.

---

## Prohibited Patterns

| Pattern | Why it's banned |
|---|---|
| `context.Database.ExecuteSqlRawAsync($"... {userInput}")` | SQL injection risk — use parameterised queries or EF LINQ |
| `new OloService(...)` in a controller | Always inject via `IOloService` |
| `new PunchhService(...)` anywhere except `Program.cs` | Always inject via `IPunchhService` |
| `new SmtpEmailService(...)` anywhere except `Program.cs` | Always inject via `IEmailService` |
| `context.EnsureCreated()` | Bypasses migrations — use `MigrateAsync()` |
| Entity with name `MenuItem` | No MenuItem entity — Olo is the source of truth for menu data |
| `exception.Message` or `exception.StackTrace` in a production API response | Leaks internals — log to App Insights only |
| `Console.WriteLine` in committed code | Use `ILogger<T>` or `TelemetryClient` |
| Hardcoded API keys, connection strings, or secrets | All config via appsettings / Key Vault |
| `[AllowAnonymous]` on any admin endpoint | Admin endpoints are always authenticated |
| Audit log rows with UPDATE or DELETE | Audit log is append-only |
| `DataSeeder` running in production | Gate behind `env.IsDevelopment()` |
| Hand-written migration files in `Migrations/` | Use `dotnet ef migrations add` — see EF Core section |
| Placeholder text in seed data | Use exact content from `recon/content.md` |
