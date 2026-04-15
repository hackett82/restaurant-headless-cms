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

## Svelte Stores — Rules

### Cart store (`src/lib/stores/cart.ts`)
- Persisted to localStorage under key `pfc_cart`
- Structure: `{ items: CartItem[], count: number, total: number }`
- Cart items reference Olo `productId` and `optionGroupChoices`, not our DB

### Auth store (`src/lib/stores/auth.ts`)
- Populated by the root `+layout.server.ts` load function reading `locals.user`
- Contains: `{ id, email, role, punchhUserId | null }`
- Client-side components may read this store but must never write to it directly

### Location store (`src/lib/stores/location.ts`)
- Selected location for reservations and ordering flows
- Synced with URL search params where appropriate

### What stores must NOT do
- Stores must never make fetch calls to the .NET API
- Stores must never hold the JWT token
- There is no `toast.ts` store — do not create it

---

## Brand Tokens (src/app.css)

```css
@import 'tailwindcss';

:root {
  --pfc-red:          #C8102E;
  --pfc-gold:         #B8962E;
  --pfc-dark:         #1A1A1A;
  --pfc-cream:        #F5F0E8;
  --pfc-font-heading: 'Playfair Display', serif;
  --pfc-font-body:    'Source Sans 3', sans-serif;
}
```

Always reference these custom properties via Tailwind's arbitrary value syntax
(`text-[var(--pfc-red)]`) or directly in `<style>` blocks. Never hardcode the
hex values inline — if the brand changes, the token is the single source of truth.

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

## Prohibited Patterns

| Pattern | Why it's banned |
|---|---|
| `fetch()` in a `.svelte` `<script>` calling the .NET API | JWT leaks to client; use `+page.server.ts` |
| `import { ... } from '$lib/server/api'` in a `.svelte` file | Server-only module; will cause a build error |
| `localStorage.setItem('jwt', ...)` | JWT must stay in httpOnly cookie |
| `import toast from '$lib/stores/toast'` | This store does not exist |
| `<title>` tag outside `PageMeta.svelte` | Duplicate titles break SEO |
| `@googlemaps/js-api-loader` outside `/locations` routes | Unnecessary bundle bloat |
| Hardcoded hex colours in components | Use CSS custom properties |
| `any` or `@ts-ignore` in TypeScript | Strict mode — fix the type properly |
| Direct DB queries from SvelteKit | There is no DB connection on the frontend |
| `adapter-static` in `svelte.config.js` | SSR required for httpOnly cookies |
