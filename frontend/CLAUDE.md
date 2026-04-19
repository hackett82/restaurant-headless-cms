# PF Chang's Frontend — CLAUDE.md

Rules specific to the `frontend/` directory. Read in conjunction with the root `CLAUDE.md`.

---

## SvelteKit 5 Runes Mode

All Svelte components use runes mode exclusively. Do not mix Options API patterns.

```svelte
<!-- CORRECT — runes -->
<script lang="ts">
  let { data, form }: { data: PageData; form: ActionData } = $props();
  let loading = $state(false);
  let derived = $derived(data.someValue * 2);
</script>

<!-- WRONG — Options API -->
<script lang="ts">
  export let data: PageData;  // no — use $props()
</script>
```

Use `$state()` for local mutable state. Use `$derived()` for computed values. Use `$effect()` sparingly and only when you need to react to external side-effects. Do not use `onMount` — prefer `$effect` or SSR load functions.

---

## API Calls — Server-Only Rule

The API client (`src/lib/server/api.ts`) is server-only. SvelteKit enforces this because
the file lives in `src/lib/server/`. Importing it from a `.svelte` file or client-side
module causes a build error.

```typescript
// CORRECT — call from +page.server.ts
import { fetchAuthConfig } from '$lib/server/api';
export const load = async ({ locals }) => {
  const authConfig = await fetchAuthConfig();
  return { authConfig };
};

// WRONG — never call the API from a .svelte file
import { fetchAuthConfig } from '$lib/server/api'; // build error
```

All user-facing data must flow: `.NET API` → `api.ts` → `+page.server.ts` → `$props()` in `.svelte`.

---

## Authentication — Cookie Names and Rules

### Cookie names

| Cookie | Value | httpOnly | Path | MaxAge |
|---|---|---|---|---|
| `access_token` | Signed HS256 JWT or Entra bearer | `true` | `/` | 1 hour |
| `refresh_token` | Opaque refresh token (local auth only) | `true` | `/` | 30 days |

These names are constants. Never rename them — `hooks.server.ts` reads them by name on every request.

### Cookie-writing locations

Cookies are written in exactly two places:
1. `src/routes/admin/login/+page.server.ts` — form action after local auth login
2. `src/routes/auth/callback/+page.server.ts` — after Entra AAD token exchange

Cookies must always be set with `{ httpOnly: true, secure: true, sameSite: 'lax', path: '/' }`.
Never set auth cookies in a `.svelte` file or from client-side JavaScript.

### Cookie-clearing location

`src/routes/auth/logout/+server.ts` — POST handler only. Clears both cookies and redirects to `/admin/login`.

---

## Dual-Auth Pattern

The login page reads `GET /api/auth/config` to decide which UI elements to render:

| `authConfig.localAuthEnabled` | `authConfig.entra` | UI shown |
|---|---|---|
| `true` | `null` | Email + password form only |
| `false` | non-null | Microsoft SSO button only |
| `true` | non-null | Both (development / staging) |

`Auth:LocalAuthEnabled=false` is the production default. The frontend adapts without a code change.

### Entra OAuth URL construction

The Microsoft login URL is built manually in `+page.svelte` — no MSAL.js dependency. The
`state` parameter encodes `redirectTo` so the callback route can redirect the user to their
original destination.

---

## Admin Route Guard

`hooks.server.ts` enforces the admin guard before any `+page.server.ts` load function runs.
Do not duplicate the guard in individual `+page.server.ts` files unless a route has additional
role requirements beyond "authenticated".

| Route | Hook behaviour |
|---|---|
| `/admin/*` (general) | Unauthenticated → redirect to `/admin/login?redirectTo={path}` |
| `/admin/login` | Always public — hook skips the guard |
| `/auth/callback` | Always public — Entra redirect must reach it without a session |

Additional role gates (e.g. SuperAdmin-only pages) are enforced in the individual `+page.server.ts`:

```typescript
if (locals.user.role !== 'SuperAdmin') throw redirect(302, '/admin');
```

---

## Component Conventions

### PageMeta — required on every route

```svelte
<!-- Public pages -->
<PageMeta title="Page Title — P.F. Chang's" description="..." />

<!-- Admin pages — always noindex -->
<PageMeta title="Edit Page — Admin" noindex={true} />
```

`PageMeta` must appear in every `+page.svelte`. The CI xUnit tests assert its presence on
all known routes — missing it causes a test failure.

### Form actions with loading state

```svelte
<script lang="ts">
  import { enhance } from '$app/forms';
  let loading = $state(false);
</script>

<form method="POST" use:enhance={() => {
  loading = true;
  return async ({ update }) => { loading = false; await update(); };
}}>
  <button disabled={loading}>{loading ? 'Saving…' : 'Save'}</button>
</form>
```

### Error display

Use SvelteKit form action return values (`form.error`) for error display. Never use a toast store
or a client-side error state that lives in the Svelte component. This keeps state SSR-compatible.

---

## Type Conventions

All shared types live in `src/lib/types/`. When a new .NET API endpoint is added:

1. Add the DTO interface to `src/lib/types/api.ts` with camelCase field names
2. Add the typed fetch function to `src/lib/server/api.ts`
3. Use the typed function from `+page.server.ts`

Never use `any` or raw `fetch` without a typed wrapper.

---

## Vitest Component Tests

Browser component tests live alongside the page file as `*.svelte.test.ts`:

```
src/routes/admin/login/
├── +page.svelte
├── +page.server.ts
└── login.svelte.test.ts    ← co-located with the component
```

Run with:
```bash
npx vitest run --project client
```

Use `await expect.element(screen.getByLabelText('Email')).toBeVisible()` for positive assertions.
Use `await expect.element(screen.getByLabelText('Email')).not.toBeInTheDocument()` for absence
assertions — `queryBy*` methods are not available in browser mode.

---

## What Not to Do

- Never call `fetch()` directly from a `.svelte` file — use `api.ts` functions from `+page.server.ts`
- Never store the JWT in `localStorage` or expose it to client-side JavaScript
- Never import from `src/lib/server/` in a client-side file — build will error
- Never use MSAL.js or other browser-side auth SDKs — Entra flow is server-side only
- Never set auth cookies with `httpOnly: false`
- Never hardcode hex colors — always use `var(--pfc-red)`, `var(--pfc-gold)` etc.
