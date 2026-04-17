# PF Chang's Backend — CLAUDE.md

Rules specific to the `backend/` directory. Read in conjunction with the root `CLAUDE.md`.

---

## JWT Configuration

The .NET API issues JWTs configured via the `Jwt` section of appsettings:

- `Jwt:Secret` — HS256 signing key (≥64 chars). Never committed. Lives in Azure Key Vault in production and in `appsettings.Development.json` locally.
- `Jwt:Issuer` — token issuer claim. Local tokens use `pfchangs-local`.
- `Jwt:Audience` — token audience claim.
- `Jwt:ExpiryMinutes` — token lifetime.

---

### Dual-Auth Pattern

The API supports two authentication providers simultaneously:

**Local auth (development/testing):**
- Controlled by `Auth:LocalAuthEnabled` in appsettings
- When `true`: `POST /api/auth/login` accepts email + password
- When `false`: `POST /api/auth/login` returns HTTP 403 immediately
- Issues our own JWT with `iss='pfchangs-local'`
- Used for development, testing, and CI pipeline test users

**Entra ID auth (production):**
- Controlled by `Auth:Entra:TenantId` being non-empty
- When empty: AAD paths are skipped (same pattern as `Punchh:BaseUrl`)
- `POST /api/auth/aad-callback` validates Microsoft token, returns session
- `GET /api/auth/config` returns public config for the frontend login page

**Registration pattern in Program.cs:**

```csharp
var localAuthEnabled = builder.Configuration
    .GetValue<bool>("Auth:LocalAuthEnabled");
var entraTenantId = builder.Configuration["Auth:Entra:TenantId"];
var entraEnabled = !string.IsNullOrEmpty(entraTenantId);

if (localAuthEnabled)
    // Register local auth services
if (entraEnabled)
    // Register Microsoft.Identity.Web services
```

**Turning off local auth for production:**

Set `Auth:LocalAuthEnabled = false` in Azure App Service configuration
or in `appsettings.json` (committed default should always be `false`).
The committed default in `appsettings.json` must always be `false` —
local auth is opt-in for dev, not opt-out for production.

---

## Logging

Use structured logging via `ILogger<T>` injection. Never use `Console.WriteLine`.
Application Insights is configured in production — all `ILogger` calls are
forwarded automatically. Use log levels correctly:

- `LogInformation` — normal operational events
- `LogWarning` — unexpected but recoverable situations
- `LogError` — failures that need attention
- `LogDebug` — verbose detail for local debugging only (filtered out in prod)
