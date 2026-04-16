# PF Chang's — frontend/CLAUDE.md

Rules for every Claude Code agent working inside `/frontend`. Read this file
before writing any SvelteKit code. The root `/CLAUDE.md` also applies — this
file adds frontend-specific rules on top of it.

---

## Tech Stack (do not change without PRD approval)

| Concern | Choice |
|---|---|
| Framework | SvelteKit (TypeScript strict mode) |
| Adapter | `@sveltejs/adapter-node` — required for SSR and httpOnly cookies on Azure App Service. Never swap to `adapter-static`. |
| Styling | Tailwind CSS v4 via `@tailwindcss/vite` plugin |
| Validation | Zod — client-side on blur, and for parsing .NET API responses |
| Maps | `@googlemaps/js-api-loader` — lazy-loaded on `/locations` only |
| Payments | `@olo/pay` JS SDK — loaded on checkout page only |
| Rich text | `@tiptap/core` + free MIT extensions — admin pages only |
| Testing | Vitest + `@testing-library/svelte` |
| API mocking | MSW (Mock Service Worker) — local dev when .NET API is not running |

---

## Project Structure

```
src/
├── routes/
│   ├── +layout.svelte          Root layout (Nav, Footer, CookieConsentBanner)
│   ├── +layout.server.ts       Root load (auth state from JWT cookie)
│   ├── +page.svelte            Homepage
│   ├── +page.server.ts         Homepage load
│   ├── +error.svelte           Public error page (branded, static, no logic)
│   ├── search/                 Full-site search results
│   ├── order/                  Ordering domain (Olo)
│   ├── reserve/                Reservations domain
│   ├── rewards/                Rewards domain (Punchh)
│   ├── catering/               Catering domain
│   ├── locations/              Locations domain
│   │   ├── +page.svelte        All-locations listing + map
│   │   └── [state]/[city]/[slug]/
│   │       └── +page.svelte    Location detail (12 components)
│   ├── account/                Accounts domain (auth required)
│   └── admin/                  Admin backend (JWT required)
│       ├── +layout.server.ts   Admin auth guard — redirect to /admin/login if no valid JWT
│       ├── +error.svelte       Admin error page (retains sidebar chrome)
│       ├── pages/
│       │   └── home/           Homepage CMS editor (proves the edit→save→view loop)
│       └── ...
├── lib/
│   ├── server/
│   │   └── api.ts              Typed API client — ALL .NET API calls go here
│   ├── components/
│   │   ├── ui/                 Shared public components (Nav, Footer, PageMeta, etc.)
│   │   ├── locations/          12 LocationDetail components
│   │   └── admin/              Admin-only components (DataTable, ConfirmModal, RichEditor, etc.)
│   ├── stores/
│   │   ├── cart.ts             Cart items, count, total (localStorage-persisted)
│   │   ├── auth.ts             Current user object and role
│   │   └── location.ts         Selected location for reservations/ordering
│   └── types/                  Shared TypeScript types derived from Zod schemas
├── app.css                     Tailwind import + PF Chang's brand tokens
└── app.d.ts                    SvelteKit ambient types (Locals, PageData, etc.)
```

---

## API Client — The Most Important Rule

**All fetch calls to the .NET API go through `src/lib/server/api.ts`.
Never call the .NET API from a `.svelte` file or from client-side code.**

`api.ts` is a server-only module (it lives in `src/lib/server/`). It:
- Reads `PUBLIC_API_URL` from the environment
- Injects `Authorization: Bearer {token}` on authenticated requests, sourcing
  the token from the SvelteKit `locals` object (set by `hooks.server.ts`)
- Parses the `{ success, data, meta, errors }` envelope
- Throws typed `ApiError` instances that `+page.server.ts` can catch

```typescript
// CORRECT — data loading in +page.server.ts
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
// WRONG — never do this in a .svelte file
<script>
  const res = await fetch(`${PUBLIC_API_URL}/api/pages/home`); // ❌
</script>
```

The `PUBLIC_API_URL` environment variable is available client-side (it has the
`PUBLIC_` prefix) but that does not mean it should be used client-side. The API
client is server-only by design.

---

## Error Handling Rules

The error handling strategy is fully defined in PRD Section 6. The key rules:

### No toast store
There is no `toast.ts` store in this project. Do not create one.
Async operation feedback is provided via SvelteKit form action return values
(`ActionResult`) rendered as inline messages on the page that initiated the
action.

```typescript
// CORRECT — form action returns success/error state
export const actions = {
  save: async ({ request, locals }) => {
    // ... call API ...
    if (!result.success) {
      return fail(422, { errors: result.errors }); // rendered inline on the form
    }
    return { success: true };
  }
};
```

```typescript
// WRONG — never dispatch to a toast store
import { toasts } from '$lib/stores/toast'; // ❌ this store does not exist
toasts.add({ message: 'Saved!', type: 'success' }); // ❌
```

### +error.svelte pages
`src/routes/+error.svelte` handles all unrecoverable errors (503, 500, 404).
It reads `$page.error` and `$page.status`. It has no fetch calls, no store
imports, and no reactive logic beyond selecting a message string from the
status code. Approximately 40 lines.

`src/routes/admin/+error.svelte` is the admin variant. It imports the admin
layout chrome (sidebar + top bar) so the admin feels consistent when broken.

### 403 handling in hooks.server.ts
`src/hooks.server.ts` intercepts all .NET API responses. On 403, it logs a
structured event to App Insights then redirects silently:
- Public routes → `/`
- Admin routes → `/admin/login`

### ConfirmModal before every admin DELETE
`src/lib/components/admin/ConfirmModal.svelte` accepts `title: string` and
`message: string` props and emits `confirm` and `cancel` CustomEvents. It must
be shown before every DELETE or deactivate API call in the admin. Never skip it.

---

## Brand Tokens (src/app.css)

These values were confirmed against the live site using computed styles during
Phase 1 recon. Do not change them without re-running Playwright recon.

```css
@import 'tailwindcss';

:root {
  /* Colors — confirmed from live site computed styles */
  --pfc-red:          #a6262f;   /* button--solid-red and button-red */
  --pfc-gold:         #a17c32;   /* gold button background (rgb(161,124,50)) */
  --pfc-dark:         #1A1A1A;
  --pfc-cream:        #F5F0E8;
  --pfc-nav-bg:       #000000;   /* nav child background — NOT the header */

  /* Typography — confirmed from live site computed styles */
  --pfc-font-heading: 'Playfair Display', serif;
  --pfc-font-body:    'Source Sans 3', sans-serif;
}

/* Typography rules — confirmed from live site, applied globally */
h1, h2 { text-transform: uppercase; }
h1     { line-height: 60px; }
h2     { line-height: 54px; }
p, body { font-weight: 500; line-height: 27px; }
nav a  { font-weight: 700; }
```

Always reference these custom properties via Tailwind's arbitrary value syntax
(`text-[var(--pfc-red)]`) or directly in `<style>` blocks. Never hardcode the
hex values inline.

---

## Homepage Page Entity — Editable Fields

The homepage CMS proof of concept established the following Page entity fields
for the homepage (`slug: 'home'`). These are editable via the admin and must
be loaded server-side in `+page.server.ts`:

```typescript
// Editable fields on the Page entity for slug='home'
interface HomePageData {
  heroHeadline: string;        // e.g. "Flavor in Bloom"
  heroSubheading: string;      // e.g. "Explore our spring menu"
  heroCTAPrimaryText: string;  // e.g. "Order Now"
  heroCTAPrimaryUrl: string;   // e.g. "/order"
  heroCTASecondaryText: string;
  heroCTASecondaryUrl: string;
}
```

Static content (nav links, promotion cards, footer) is hardcoded from
`recon/content.md` — it is NOT stored in the database in the PoC phase.
Only the hero fields are CMS-managed to prove the edit→save→view loop.

---

## Admin Edit Page Pattern (PoC — /admin/pages/home)

The minimal admin editor for the homepage CMS loop follows this pattern:

```
GET  /admin/pages/home  → loads current heroHeadline, heroSubheading, CTAs
                          from GET /api/pages/home via +page.server.ts
POST /admin/pages/home  → SvelteKit form action calls PUT /api/pages/home
                          with updated field values, redirects on success
```

The admin editor at `/admin/pages/home` must:
1. Pre-populate each textarea/input with the current value from the API
2. Show inline validation errors on submit failure (no toast store)
3. Show a success message in the same page on save (via form action return value)
4. Include a "View Homepage" link that opens `localhost:5173` in a new tab

No JWT auth required in the PoC phase for this page — the auth layer is added
in the full build. The CMS loop proof does not depend on auth.

---

## PageMeta.svelte — Required on Every Public Route

Every public `+page.svelte` must include `<PageMeta>` in its markup.

```svelte
<PageMeta
  title="P.F. Chang's Kierland | 15169 N Scottsdale Rd, Scottsdale, AZ | Asian & Chinese Food Restaurant"
  description="Come to P.F. Chang's Kierland..."
  canonical="https://pfchangs.com/locations/az/scottsdale/kierland"
  ogImage="https://cdn.pfchangs.com/images/kierland-hero.webp"
/>
```

Rules for `PageMeta`:
- All `/admin/*` pages pass `noindex={true}` — no exceptions
- All `?preview=true` pages pass `noindex={true}`
- Location pages must include the full Restaurant JSON-LD and FAQPage JSON-LD
  schemas (see PRD Section 12 for exact patterns)
- Never set a `<title>` tag anywhere except inside `PageMeta`

---

## Olo Pay JS — Checkout Only

`@olo/pay` is loaded only on the checkout page. It initialises a Stripe-hosted
card input iframe. What returns from Olo Pay JS is a `billingToken` (an opaque
string — no card data). The frontend POSTs this token to
`POST /api/orders/submit` on the .NET API. The .NET API passes it to Olo.

```
Browser → Olo Pay JS → Stripe (tokenization)
                     ← billingToken
Browser → POST /api/orders/submit { ..., billingToken }
.NET API → Olo Ordering API (with billingToken)
```

Never attempt to handle raw card numbers, CVV, or expiry dates anywhere in
SvelteKit. The Stripe iframe is the PCI boundary.

The Olo Pay JS integration requires HTTPS even in local development. Use
`mkcert` to generate a local certificate and configure SvelteKit's Vite server
to use it (`server.https` in `vite.config.ts`).

---

## Google Maps — Locations Domain Only

`@googlemaps/js-api-loader` is loaded lazily inside `GoogleMap.svelte`. It must
not be imported in any component outside the `/locations` route tree.

The client-side API key is `PUBLIC_GOOGLE_MAPS_API_KEY` (available in the
browser via the `PUBLIC_` prefix). It must be HTTP-referrer-restricted in Google
Cloud Console before production. It is never used server-side.

---

## Admin Auth Guard

`src/routes/admin/+layout.server.ts` must validate the JWT on every request to
any `/admin/*` route. If the token is missing, expired (and refresh fails), or
has an insufficient role, redirect to `/admin/login`.

```typescript
// src/routes/admin/+layout.server.ts
import { redirect } from '@sveltejs/kit';

export const load = async ({ locals }) => {
  if (!locals.user) {
    throw redirect(302, '/admin/login');
  }
  return { user: locals.user };
};
```

Role checks for specific admin sections (e.g. `/admin/users` requires
`SuperAdmin`) are done in the individual `+page.server.ts` load functions for
those pages, not in the layout guard.

**PoC exception:** `/admin/pages/home` does not require JWT auth in the PoC
phase. This exception is removed when the full auth layer is added.

---

## Image Assets — ARIA Rules

Images rendered from `ImageAssetDto` must respect the ARIA fields:

```svelte
{#if image.ariaHidden}
  <img src={image.url} alt="" aria-hidden="true" />
{:else if image.ariaDescribedBy}
  <img src={image.url} alt={image.altText} aria-describedby={image.ariaDescribedBy} />
{:else}
  <img src={image.url} alt={image.altText} />
{/if}
```

Never hardcode `alt=""` on a decorative image unless `ariaHidden` is `true` in
the DTO. Never omit `alt` entirely.

### Static images during PoC
During the PoC phase, when `ImageAssetDto` is not yet available, use images
from `frontend/static/images/live/` (downloaded by the Playwright recon agent).
Reference them as `/images/live/{filename}`. SvelteKit serves everything in
`static/` as static assets with no extra configuration.

For the hero video, reference the live site directly:
```svelte
<video src="https://www.pfchangs.com/videos/default-source/pfc-bloom-web.mp4"
       autoplay muted loop playsinline />
```

---

## Cookie Consent

The `CookieConsentBanner.svelte` component reads and writes the
`consent_preferences` cookie (365-day expiry, `SameSite=Lax`). Consent state
must never be stored in localStorage or a Svelte store — it must survive
server-side rendering, which requires a cookie.

Analytics scripts (GA4 / Plausible — post-launch) are gated behind the
`analytics` consent flag from this cookie. Do not load any tracking script
without checking consent first.

---

## Recon-Driven Build Rule

**Before writing any homepage or location page component, read `recon/content.md`
and `recon/homepage-notes.md` in full.** Every visible string, every color,
every font property, and every structural decision must trace back to the recon
output or the PRD. If neither source covers a decision, stop and ask — do not
guess.

The logo is a static asset placed manually at `frontend/static/images/logo.png`
(or `.svg`). It is not captured by Playwright and not in the database. Save it
from the live site manually via right-click → Save image, then reference it as
`/images/logo.png` in the Nav component.

---

## Prohibited Patterns

| Pattern | Why it's banned |
|---|---|
| `fetch()` in a `.svelte` `<script>` calling the .NET API | JWT leaks to client; use `+page.server.ts` |
| `import { ... } from '$lib/server/api'` in a `.svelte` file | Server-only module; will cause a build error |
| `localStorage.setItem('jwt', ...)` | JWT must stay in httpOnly cookie |
| `import toast from '$lib/stores/toast'` | This store does not exist |
| `<title>` tag outside `PageMeta.svelte` | Duplicate titles break SEO |
| `@googlemaps/js-api-loader` outside `/locations` routes | Unnecessary bundle bloat |
| Hardcoded hex colours in components | Use CSS custom properties from app.css |
| `any` or `@ts-ignore` in TypeScript | Strict mode — fix the type properly |
| Direct DB queries from SvelteKit | There is no DB connection on the frontend |
| `adapter-static` in `svelte.config.js` | SSR required for httpOnly cookies |
| Placeholder images (placehold.co, picsum, etc.) | Use real assets from recon/static |
| Invented copy, colors, or layout | Everything must come from recon/ or PRD |
| `--pfc-red: #C8102E` | Wrong value — use confirmed `#a6262f` |
| `--pfc-gold: #B8962E` | Wrong value — use confirmed `#a17c32` |
