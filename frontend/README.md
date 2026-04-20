# PF Chang's Website — Frontend

SvelteKit TypeScript application. Renders the public-facing website and the internal CMS admin. All data comes from the .NET API at `/backend` — there is no direct database access from this layer.

---

## Tech Stack

| Concern | Choice |
|---|---|
| Framework | SvelteKit 2 + Svelte 5 (runes mode) |
| Language | TypeScript (strict) |
| Styling | Tailwind CSS v4 via `@tailwindcss/vite` |
| Unit tests | Vitest + `@testing-library/svelte` |
| E2E tests | Playwright |
| Linting | ESLint + `eslint-plugin-svelte` |
| Formatting | Prettier + `prettier-plugin-svelte` |

---

## Prerequisites

- Node.js 20+
- The .NET API running on `http://localhost:5000` (see `/backend/README.md`)
- A `.env` file in this directory (see setup below)

---

## Environment Setup

Create `frontend/.env` (gitignored):

```
PUBLIC_API_URL=http://localhost:5000
```

An `.env.example` is committed with placeholder values. Copy it to get started:

```bash
cp .env.example .env
```

---

## Running Locally

```bash
npm install
npm run dev        # SvelteKit dev server → http://localhost:5173
```

Start the .NET API first. SvelteKit's `+page.server.ts` load functions call it on every request — the site will throw on load if the API is unreachable.

---

## Scripts

| Command | What it does |
|---|---|
| `npm run dev` | Start dev server with HMR on port 5173 |
| `npm run build` | Production build (output in `.svelte-kit/output`) |
| `npm run preview` | Preview the production build locally |
| `npm run check` | TypeScript + Svelte type check (zero errors required) |
| `npm run lint` | Prettier + ESLint check |
| `npm run format` | Auto-format all files |
| `npm run test:unit` | Vitest unit + component tests |
| `npm run test:e2e` | Playwright end-to-end tests |

CI runs `npm run check` and `npm run build` on every push. Both must pass cleanly.

---

## Project Structure

```
src/
├── app.css                         Tailwind entry + PF Chang's brand tokens
├── app.d.ts                        SvelteKit ambient types
├── hooks.server.ts                 ★ JWT decode, dual-auth normalisation, admin guard
├── lib/
│   ├── server/
│   │   └── api.ts                  ★ Typed API client — all .NET API calls go here
│   ├── types/
│   │   ├── api.ts                  ApiResponse<T>, DTO interfaces, ApiError, SearchResultsDto
│   │   └── auth.ts                 AuthUser, JwtPayload, type guards, session DTOs
│   ├── components/
│   │   ├── ui/
│   │   │   ├── Nav.svelte          Fixed black nav bar — auth-aware, admin link
│   │   │   ├── Footer.svelte       Footer columns + also-of-interest bar
│   │   │   ├── CookieConsentBanner.svelte  Cookie consent (consent_preferences, 365 days, /admin hidden)
│   │   │   └── PageMeta.svelte     <svelte:head> wrapper (title, description, noindex, OG, JSON-LD)
│   │   ├── admin/
│   │   │   └── ConfirmModal.svelte ★ Delete confirmation dialog (danger/warning variant, Escape key, ARIA)
│   │   └── search/
│   │       └── SearchResultGroup.svelte  Grouped search result list (heading + result cards)
│   └── vitest-examples/            Scaffold examples (can be deleted)
└── routes/
    ├── +layout.server.ts           Exposes user, previewMode, authProvider to all pages
    ├── +layout.svelte              Root layout — Nav, Footer, CookieConsentBanner, preview banner
    ├── +page.svelte                Homepage (hero carousel, LTO cards, rewards)
    ├── +page.server.ts             Homepage load — fetches page, promotions, carousel slides, LTO section + items
    ├── +error.svelte               Branded error page (404 / 5xx variants)
    ├── search/
    │   ├── +page.svelte            ★ Search results page — grouped by Pages, Promotions, Locations
    │   └── +page.server.ts         SSR load: reads ?q=, calls fetchSearch(), handles short/empty query
    ├── admin/
    │   ├── +page.svelte            CMS dashboard — links to page editors, SuperAdmin tools
    │   ├── login/
    │   │   ├── +page.svelte        ★ Dual-auth login — local form + Microsoft SSO button
    │   │   ├── +page.server.ts     load (fetchAuthConfig) + login form action (sets httpOnly cookies)
    │   │   └── login.svelte.test.ts  Vitest browser component tests (8 tests)
    │   ├── auth-settings/
    │   │   ├── +page.svelte        Read-only auth provider status table (SuperAdmin only)
    │   │   └── +page.server.ts     SuperAdmin guard; fetches authConfig from API
    │   ├── seed-status/
    │   │   ├── +page.svelte        Seed data health check + fill missing content (SuperAdmin only)
    │   │   └── +page.server.ts     GET /api/admin/seed-status + POST fill action
    │   ├── carousel/
    │   │   ├── +page.svelte        ★ Home - Carousel Slides editor — 8-tab slide manager
    │   │   ├── +page.server.ts     load (fetchCarouselSlides) + saveSlide action → PUT /api/carousel/{slot}
    │   │   └── carousel.svelte.test.ts  Vitest browser component tests (34 tests)
    │   ├── lto/
    │   │   ├── +page.svelte        ★ Home - LTO Section editor — section header + 8-tab item manager
    │   │   ├── +page.server.ts     load (fetchLtoSection + fetchLtoItems) + saveSection/saveItem actions
    │   │   └── lto.svelte.test.ts  Vitest browser component tests (11 tests)
    │   ├── pages/
    │   │   └── home/
    │   │       ├── +page.svelte    Homepage hero editor (6 text inputs)
    │   │       └── +page.server.ts load + save form action → PUT /api/pages/home
    │   └── search/
    │       ├── +page.svelte        ★ Search settings — toggle categories, set limits
    │       └── +page.server.ts     load (GET /api/admin/search-config) + save action (PUT)
    ├── auth/
    │   ├── callback/
    │   │   ├── +page.svelte        Entra redirect target — shows "Completing sign-in…" or error card
    │   │   └── +page.server.ts     Reads `code` param; calls exchangeAadToken(); sets cookies
    │   └── logout/
    │       └── +server.ts          POST handler — clears access_token + refresh_token; redirects to /admin/login
    └── demo/                       Scaffold demo pages (can be deleted)
```

---

## Brand Tokens (`src/app.css`)

```css
:root {
  --pfc-red:   #c8102e;   /* primary red — buttons, links, accents */
  --pfc-gold:  #b8962e;   /* gold — hero CTA buttons */
  --pfc-dark:  #1a1a1a;   /* near-black — nav, footer backgrounds */
  --pfc-cream: #f5f0e8;   /* warm off-white — section backgrounds */
}
```

> **Note:** Recon from the live site confirms the actual button red is `#a6262f` (`rgb(166, 38, 47)`). The homepage `+page.svelte` overrides `--pfc-red` in its own `<style>` block with the recon value. `app.css` should be updated to `#a6262f` before production.

Always reference tokens via CSS custom properties (`var(--pfc-red)`) or Tailwind arbitrary values (`text-[var(--pfc-red)]`). Never hardcode hex values in components.

---

## API Client

### src/lib/server/api.ts

The typed API client is the single file that makes HTTP calls to the .NET API. It is server-only — SvelteKit enforces this because it lives in `src/lib/server/`. Importing it from a `.svelte` file or client-side module causes a build error.

### Usage pattern

Always call from `+page.server.ts` load functions or `+server.ts` endpoints:

```typescript
import { fetchPage, fetchPromotions } from '$lib/server/api';

export const load = async ({ locals }) => {
  const [page, promotions] = await Promise.all([
    fetchPage('home', locals.token),
    fetchPromotions({ domain: 'homepage', active: true }, locals.token),
  ]);
  return { page, promotions };
};
```

```typescript
// ❌ Wrong — never call the API from a .svelte file
const res = await fetch(`${PUBLIC_API_URL}/api/pages/home`);
```

### Auth functions

| Function | Auth path | Notes |
|---|---|---|
| `fetchAuthConfig()` | Both | Reads `Auth:LocalAuthEnabled` from API |
| `login(email, password)` | Local only | Returns 403 in production |
| `rotateRefreshToken(token)` | Local only | Entra handles its own refresh |
| `exchangeAadToken(aadToken)` | Entra only | Called from `/auth/callback` |
| `forgotPassword(email)` | Local only | Always returns 200 (no enumeration) |

### Content functions

| Function | Endpoint |
|---|---|
| `fetchPage(slug, token?, preview?, secret?)` | `GET /api/pages/{slug}` |
| `updatePage(slug, data, token)` | `PUT /api/pages/{slug}` |
| `fetchPromotions({ domain?, active? }, token?)` | `GET /api/promotions` |
| `fetchLocations({ active?, state?, near?, limit? }, token?)` | `GET /api/locations` |
| `fetchLocation(slug, token?)` | `GET /api/locations/{slug}` |
| `fetchRewardsTiers(token?)` | `GET /api/rewards/tiers` |
| `fetchSearch(query, token?)` | `GET /api/search?q=` — returns `SearchResultsDto` |
| `fetchSearchConfig(token)` | `GET /api/admin/search-config` — Admin+ only |
| `updateSearchConfig(config, token)` | `PUT /api/admin/search-config` — Admin+ only |
| `createAuditLog(action, entityType, token, entityId?, detail?)` | `POST /api/admin/audit` — Admin+ only |
| `fetchMenu(restaurantId?, token?)` | `GET /api/menu` |
| `fetchCarouselSlides(token)` | `GET /api/carousel` — Admin+ only, all 8 slots |
| `fetchEnabledCarouselSlides()` | `GET /api/carousel/enabled` — homepage only |
| `updateCarouselSlide(slotIndex, data, token)` | `PUT /api/carousel/{slot}` — Admin+ only |
| `fetchLtoSection(token?)` | `GET /api/lto/section` — public; homepage + admin |
| `updateLtoSection(data, token)` | `PUT /api/lto/section` — Admin+ only |
| `fetchLtoItems(token)` | `GET /api/lto/items` — Admin+ only, all 8 items |
| `fetchEnabledLtoItems()` | `GET /api/lto/items/enabled` — homepage only |
| `updateLtoItem(id, data, token)` | `PUT /api/lto/items/{id}` — Admin+ only |

### Error handling

All functions throw `ApiError` (from `src/lib/types/api.ts`) when the .NET API returns `success: false`. In `+page.server.ts` load functions:

```typescript
import { ApiError } from '$lib/types/api';
import { fail } from '@sveltejs/kit';

export const load = async ({ locals }) => {
  try {
    const page = await fetchPage('home', locals.token);
    return { page };
  } catch (e) {
    if (e instanceof ApiError) {
      return fail(e.status, { errors: e.errors });
    }
    throw e;
  }
};
```

---

## Homepage (`src/routes/+page.svelte`)

Rebuilt from live-site recon (`recon/content.md`, `recon/computed-styles.css`). Key sections:

| Section | Implementation |
|---|---|
| Nav | Fixed black bar, 80px, pure HTML + Svelte state for mobile/dropdown |
| Hero | Pure CSS radio-input carousel — 3 slides (video, Wine Wednesday, Lunch Specials) |
| LTO cards | "Flavor in Bloom Menu" — horizontal scroll, 8 dishes, `/images/live/` assets |
| Wine Wednesday | Two-column editorial promo |
| Rewards | `.celebration-container` with badge image |
| Footer | 4 columns + social icons + legal row |

**Hero video slide text** (headline, subheading, CTA labels and URLs) is loaded from the API (`GET /api/pages/home`) so it is editable via the CMS admin. All other content is hardcoded from recon.

Downloaded live-site assets are in `static/images/live/`. Recon screenshots are in `static/images/recon/`.

---

## Layout and Navigation

### Root layout (`+layout.svelte`)

Every page in the app renders inside the root layout which provides:

- **Nav** component with auth-aware links
- **Footer** component with legal page links
- **CookieConsentBanner** on every public page
- **PreviewBanner** when `?preview=true` is active (amber sticky bar)
- `app.css` brand tokens available globally

### Preview banner

Shown as a sticky amber bar at the top of the page when `locals.previewMode` is true. Includes a "Close preview" link that reloads the page without the preview params.

### Nav component (`src/lib/components/ui/Nav.svelte`)

Built from `recon/homepage-notes.md` confirmed link list. Key properties:

- Accepts a `user` prop (`AuthUser | null`) — `null` when logged out
- Shows an **Admin** link (desktop CTA + mobile menu) for `SuperAdmin` and `ContentEditor` roles only
- The `<header>` element is **transparent** (`rgba(0,0,0,0)`) — per recon
- The `<nav>` child has `background-color: #000000` — two separate elements per recon
- `/offers` and `/beverages` are **absent** — not in the live DOM per confirmed recon
- All nav links are `font-weight: 700` per computed styles

### Footer component (`src/lib/components/ui/Footer.svelte`)

Built from `recon/content.md` footer column structure. Contains:

- **"Also of interest" link bar** above the footer columns (confirmed in `recon/homepage-notes.md`)
- Restaurant, Company, Useful Links columns
- Social icons (Facebook, X, Instagram, TikTok)
- App store badges (App Store, Google Play)
- Legal row including seeded static pages: `/privacy-policy`, `/cookie-policy`, `/terms-of-use`

---

## CMS Admin (`src/routes/admin/`)

All `/admin/*` routes are auth-guarded by `hooks.server.ts`. Unauthenticated requests are
302-redirected to `/admin/login?redirectTo={path}`. No additional guard is needed in individual
`+page.server.ts` files except for role-level restrictions (e.g. SuperAdmin-only pages).

| Route | Role required | Purpose |
|---|---|---|
| `/admin/login` | Public | Dual-auth login — local email+password and/or Microsoft SSO |
| `/admin` | Any authenticated | Dashboard — links to page editors and SuperAdmin tools |
| `/admin/pages/home` | Any authenticated | Homepage hero editor — 6 text inputs |
| `/admin/carousel` | Any authenticated | Home - Carousel Slides — 8-tab slide editor (headline, subhead, CTA, background, placement) |
| `/admin/lto` | Any authenticated | Home - LTO Section — section header editor + 8-tab food item editor |
| `/admin/search` | Any authenticated | Search settings — toggle content categories, set limits |
| `/admin/seed-status` | Any authenticated | Seed data health check — fill missing default content |
| `/admin/auth-settings` | SuperAdmin | Read-only view of active authentication providers |

### Admin login flow

1. Navigate to `/admin/login` (or any `/admin/*` route — hook redirects automatically)
2. On the login page, `GET /api/auth/config` determines which login methods are available
3. **Local auth:** submit email + password → `POST /api/auth/login` → cookies set → redirect to dashboard
4. **Entra SSO:** click "Sign in with Microsoft" → OAuth redirect → `/auth/callback` → cookies set → redirect to dashboard

### CMS loop
1. Sign in at `/admin/login`
2. Edit hero fields at `/admin/pages/home`
3. Click **Save**
4. Reload `/` — hero video slide reflects the change immediately

---

## Error Pages (`src/routes/+error.svelte`)

Standalone branded page — **no nav, no footer** (matching live pfchangs.com 404 behaviour confirmed via recon).

| Status | Headline | CTA |
|---|---|---|
| 404 | Page Not Found | Home → `/` |
| 5xx | We Will Be Right Back | Go Home → `/` |

Always `noindex`. Zero fetch calls. Renders correctly even when the API is unreachable.

---

## PageMeta Component

Required on every public route. Wraps `<svelte:head>`.

```svelte
<PageMeta
  title="P.F. Chang's | Handcrafted Food"
  description="..."
  canonical="https://pfchangs.com/"
/>

<!-- Admin and error pages always noindex -->
<PageMeta title="Edit Home Page — Admin" noindex={true} />
```

---

## Static Assets

```
static/
├── images/
│   ├── live/        35 images downloaded from pfchangs.com during recon
│   ├── recon/       Playwright screenshots at 1280px, 768px, 375px
│   └── ui/          App UI icons (rice-bowl.png, info.png — LTO card buttons)
└── favicon.png
```

---

## SEO and PageMeta

### PageMeta.svelte

Every public `+page.svelte` must include `PageMeta`. Admin pages must pass `noindex={true}`. Preview pages pass `previewMode={true}`.

```svelte
import PageMeta from '$lib/components/ui/PageMeta.svelte';

<PageMeta
  title="Page title here"
  description="150-160 character description"
  canonical="https://pfchangs.com/path"
  ogImage="/images/og-image.jpg"
  noindex={false}
  jsonLd={buildRestaurantJsonLd(location)}
/>
```

**Title behaviour:** if the title already contains `'P.F. Chang'` it is used as-is. Otherwise `' | P.F. Chang's'` is appended automatically.

### JSON-LD utilities (`src/lib/utils/jsonLd.ts`)

| Function | Schema type | Used on |
|---|---|---|
| `buildRestaurantJsonLd(location)` | `Restaurant` + `PostalAddress` + `GeoCoordinates` | Location detail pages |
| `buildFaqJsonLd(location)` | `FAQPage` with 4 Q&As | Location detail pages |
| `buildWebsiteJsonLd()` | `WebSite` + `SearchAction` | Homepage |

### noindex rules

- All `/admin/*` pages: `noindex={true}`
- All `?preview=true` pages: `previewMode={true}` (auto noindex)
- All public content pages: no `noindex` prop (defaults to `false`)
- Error pages (`+error.svelte`): no noindex (Google handles 404s naturally)

---

## Cookie Consent

### CookieConsentBanner.svelte

Built from Playwright recon of the live pfchangs.com banner. Recon output is in `recon/cookie-banner-notes.md`.

### Behaviour

- Appears on first visit when no `consent_preferences` cookie exists
- Does **not** appear on `/admin/*` routes (checked via `$page.url.pathname`)
- **Accept (✕):** sets `consent_preferences=analytics=false` for 365 days, removes banner
- **Manage Preferences ("here." link):** modal with analytics toggle (disabled — post-launch)
- **Save Preferences:** writes cookie and closes modal and banner

### Cookie specification

| Property | Value |
|---|---|
| Name | `consent_preferences` |
| Value | `analytics=false` (post-launch: `analytics=true/false`) |
| Expiry | 365 days |
| Path | `/` |
| SameSite | `Lax` |
| HttpOnly | `false` (must be JS-readable to gate analytics) |

### Visual spec (from recon)

| Property | Value |
|---|---|
| Position | `fixed; bottom: 0` |
| Background | `var(--pfc-red)` = `#a6262f` |
| Text | white, 10px |
| z-index | 1000 |
| Accept button | black background, white `✕`, 12px, sharp corners |

### Adding analytics post-launch

1. Enable the analytics toggle in the Manage Preferences modal (`analyticsEnabled` state)
2. Change `setCookie` value to `analytics=true` when user accepts
3. In `+layout.svelte` check `getCookie('consent_preferences')` before loading the analytics script
4. The cookie infrastructure is already in place

---

## SEO Configuration

### robots.txt

`frontend/static/robots.txt` is served automatically by SvelteKit at `/robots.txt` with no extra configuration required. It disallows crawling of `/admin`, `/api`, and `/account`, and allows all public content.

To verify it is working locally:

```bash
npm run dev
curl http://localhost:5173/robots.txt
```

The `Sitemap` directive references `https://pfchangs.com/sitemap.xml` which is a post-v1 item. It is safe to have it pointing to a non-existent file — crawlers will simply ignore the 404.

---

## TypeScript Types

### Shared type definitions

All shared TypeScript types live in `frontend/src/lib/types/`:

| File | Contents |
|---|---|
| `api.ts` | `ApiResponse<T>` envelope, all DTO interfaces matching .NET response shapes, `ApiError` class, `PaginationMeta` |
| `auth.ts` | `AuthUser`, `UserRole` union, `JwtPayload` |

### SvelteKit ambient types (`app.d.ts`)

`frontend/src/app.d.ts` defines `App.Locals`, `App.PageData`, and `App.Error`. `App.Locals.user` is the decoded JWT payload available in every `+page.server.ts` via the `locals` object.

### Adding new DTOs

When a new .NET API endpoint is added, add the corresponding response DTO interface to `frontend/src/lib/types/api.ts` before building the SvelteKit page that consumes it. DTO field names must be camelCase to match the .NET `JsonNamingPolicy.CamelCase` serialisation.

---

## Authentication

The project uses a dual-auth pattern controlled by appsettings configuration.

### Auth providers

| Environment | Provider | Local login | Entra login |
|---|---|---|---|
| Development | Both | ✅ enabled | ✅ if TenantId set |
| Testing/CI | Local | ✅ enabled | ❌ skipped |
| Production | Entra | ❌ disabled | ✅ required |

### Turning local auth on and off

Controlled by `Auth:LocalAuthEnabled` in appsettings:
- `true` in `appsettings.Development.json` (dev and test)
- `false` in `appsettings.json` (committed production default)
- Never needs a code deployment to change — only a config change

### Local auth flow (development/testing)

1. `POST /api/auth/login` with email and password
2. .NET API validates against ASP.NET Core Identity
3. Issues JWT with `iss='pfchangs-local'`
4. Stored in `access_token` httpOnly cookie

### Entra ID flow (production)

1. Frontend fetches `GET /api/auth/config`
2. User is redirected to Microsoft login
3. Microsoft redirects back to `/auth/callback` with AAD token
4. Frontend POSTs token to `POST /api/auth/aad-callback`
5. .NET API validates AAD token, looks up user, returns session
6. Session stored in `access_token` httpOnly cookie

### Role assignment

- **Local:** roles stored in ASP.NET Core Identity, seeded by `DataSeeder.cs`
- **Entra:** roles assigned in AAD app registration under App roles
- Both paths produce the same `UserRole` values in the JWT

### Disabling local auth for production

Set `Auth:LocalAuthEnabled=false` in Azure App Service configuration. The frontend reads `GET /api/auth/config` and hides the email/password form automatically — no code change or deployment needed.

---

## Authentication Flow (`src/hooks.server.ts`)

`hooks.server.ts` runs on every server request before any `+page.server.ts` load function. It is the only place that reads auth cookies and populates `locals`.

### What hooks does on every request

1. Initialises `locals.user`, `locals.token`, `locals.previewMode`, `locals.authProvider` to safe defaults
2. Reads the `access_token` cookie and base64url-decodes the JWT payload
3. Discriminates the token provider using the `iss` claim
4. Normalises the raw JWT claims into a unified `AuthUser` shape and writes it to `locals`
5. For local auth tokens expiring within 5 minutes, silently calls `rotateRefreshToken()` and writes fresh cookies
6. For expired local tokens with a valid `refresh_token` cookie, attempts a full refresh before giving up
7. Detects `?preview=true` in the URL and sets `locals.previewMode = true`
8. Enforces the admin route guard (see below)

### Token normalisation

| JWT claim | Local (`iss='pfchangs-local'`) | Entra (`iss='https://login.microsoftonline.com/...'`) |
|---|---|---|
| `locals.user.id` | `sub` (database user ID) | `oid` (stable AAD object ID) |
| `locals.user.email` | `email` claim | `preferred_username` (UPN) |
| `locals.user.name` | `name` claim | `name` claim |
| `locals.user.role` | `role` (direct `UserRole` value) | `roles[0]` mapped to `UserRole`; defaults to `Viewer` |
| `locals.user.punchhUserId` | `punchhUserId` claim | `null` (not in AAD token) |
| `locals.authProvider` | `'Local'` | `'Entra'` |

### Cookie spec

| Cookie | `httpOnly` | `secure` | `sameSite` | `maxAge` |
|---|---|---|---|---|
| `access_token` | ✅ | ✅ | `lax` | 1 hour |
| `refresh_token` | ✅ | ✅ | `lax` | 30 days |

Both cookies are inaccessible to client-side JavaScript. The JWT is never exposed to the browser.

### Admin route protection

All routes under `/admin/*` require an authenticated user. Unauthenticated requests are 302-redirected to `/admin/login?redirectTo={path}`.

Exceptions (no auth required):

```
/admin/login
/admin/login/2fa
/auth/callback      ← Entra redirect target — must be reachable without a session
```

### Token refresh (local auth only)

Entra ID tokens are issued and refreshed entirely by Microsoft — hooks does not rotate them.

For **local auth** tokens:
- If the token expires within **5 minutes**, hooks silently calls `rotateRefreshToken()` and overwrites both cookies in the same response. The user never sees a session interruption.
- If the token has already expired and a `refresh_token` cookie is present, hooks attempts a full refresh before proceeding. On failure, both cookies are cleared and the user is treated as unauthenticated.

### Session expiry warning

`SESSION_WARN_MS = 5 * 60 * 1000` (5 minutes). When a local access token has less than this time remaining, the silent refresh fires. Adjust the constant in `hooks.server.ts` to change the window.

---

## Key Rules (see also `frontend/CLAUDE.md`)

- **Never call the API from `.svelte` files** — use `+page.server.ts` only
- **Never store the JWT in localStorage** — `access_token` and `refresh_token` httpOnly cookies only
- **No toast store** — use SvelteKit form action return values for feedback
- **No `adapter-static`** — SSR is required for httpOnly cookies
- **All admin pages** must have `noindex={true}` on `PageMeta`
