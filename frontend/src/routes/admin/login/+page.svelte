<svelte:options runes={true} />

<script lang="ts">
  import { enhance } from '$app/forms';
  import PageMeta from '$lib/components/ui/PageMeta.svelte';
  import type { PageData, ActionData } from './$types';

  let { data, form }: { data: PageData; form: ActionData } = $props();

  let loading = $state(false);

  const showLocalForm = $derived(
    data.authConfig.localAuthEnabled && data.authConfig.provider !== 'Entra'
  );

  const showMicrosoftButton = $derived(
    data.authConfig.entra !== null
  );

  function buildMicrosoftUrl(): string {
    const entra = data.authConfig.entra;
    if (!entra) return '#';
    const params = new URLSearchParams({
      client_id: entra.clientId,
      response_type: 'code',
      redirect_uri: entra.redirectUri,
      scope: entra.scopes.join(' '),
      response_mode: 'query',
      state: data.redirectTo
    });
    return `https://login.microsoftonline.com/${entra.tenantId}/oauth2/v2.0/authorize?${params}`;
  }
</script>

<PageMeta title="Sign In — P.F. Chang's Admin" noindex={true} />

<div class="login-shell">
  <div class="login-card">
    <div class="login-logo">
      <span class="login-brand">P.F. Chang's</span>
      <span class="login-sub">Admin Portal</span>
    </div>

    {#if form?.error}
      <div class="alert alert--error" role="alert">{form.error}</div>
    {/if}

    {#if showLocalForm}
      <form
        method="POST"
        action="?/login"
        use:enhance={() => {
          loading = true;
          return async ({ update }) => {
            await update();
            loading = false;
          };
        }}
        class="login-form"
      >
        <input type="hidden" name="redirectTo" value={data.redirectTo} />

        <div class="field">
          <label for="email" class="field-label">Email</label>
          <input
            id="email"
            type="email"
            name="email"
            value={form?.email ?? ''}
            placeholder="admin@pfchangs.com"
            class="field-input"
            autocomplete="email"
            required
          />
        </div>

        <div class="field">
          <label for="password" class="field-label">Password</label>
          <input
            id="password"
            type="password"
            name="password"
            placeholder="••••••••"
            class="field-input"
            autocomplete="current-password"
            required
          />
        </div>

        <button type="submit" class="btn-primary" disabled={loading}>
          {loading ? 'Signing in…' : 'Sign In'}
        </button>
      </form>
    {/if}

    {#if showLocalForm && showMicrosoftButton}
      <div class="divider"><span>or</span></div>
    {/if}

    {#if showMicrosoftButton}
      <a href={buildMicrosoftUrl()} class="btn-microsoft">
        <svg width="20" height="20" viewBox="0 0 21 21" aria-hidden="true">
          <rect x="1" y="1" width="9" height="9" fill="#f25022"/>
          <rect x="11" y="1" width="9" height="9" fill="#7fba00"/>
          <rect x="1" y="11" width="9" height="9" fill="#00a4ef"/>
          <rect x="11" y="11" width="9" height="9" fill="#ffb900"/>
        </svg>
        Sign in with Microsoft
      </a>
    {/if}

    {#if !showLocalForm && !showMicrosoftButton}
      <p class="no-auth-warning">No authentication provider is configured. Contact your administrator.</p>
    {/if}
  </div>
</div>

<style>
  :global(body) {
    margin: 0;
    font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', sans-serif;
    background: #f4f4f5;
    color: #111;
  }

  .login-shell {
    min-height: 100vh;
    display: flex;
    align-items: center;
    justify-content: center;
    padding: 24px;
  }

  .login-card {
    width: 100%;
    max-width: 400px;
    background: #fff;
    border: 1px solid #e4e4e7;
    border-radius: 12px;
    padding: 2.5rem 2rem;
    box-shadow: 0 4px 24px rgba(0,0,0,0.06);
  }

  .login-logo {
    display: flex;
    flex-direction: column;
    align-items: center;
    margin-bottom: 2rem;
  }

  .login-brand {
    font-size: 1.25rem;
    font-weight: 900;
    text-transform: uppercase;
    letter-spacing: 0.04em;
    color: #a6262f;
  }

  .login-sub {
    font-size: 0.8rem;
    color: #888;
    margin-top: 2px;
    text-transform: uppercase;
    letter-spacing: 0.08em;
  }

  .alert {
    padding: 0.75rem 1rem;
    border-radius: 6px;
    font-size: 0.875rem;
    margin-bottom: 1.25rem;
  }
  .alert--error { background: #fff5f5; border: 1px solid #fca5a5; color: #991b1b; }

  .login-form { display: flex; flex-direction: column; gap: 1rem; }

  .field { display: flex; flex-direction: column; gap: 0.375rem; }

  .field-label { font-size: 0.875rem; font-weight: 600; color: #374151; }

  .field-input {
    height: 44px;
    padding: 0 0.875rem;
    border: 1.5px solid #d1d5db;
    border-radius: 6px;
    font-size: 0.95rem;
    color: #111;
    transition: border-color 0.15s;
    outline: none;
  }
  .field-input:focus { border-color: #a6262f; }

  .btn-primary {
    height: 44px;
    background: #a6262f;
    color: #fff;
    border: none;
    border-radius: 6px;
    font-size: 0.95rem;
    font-weight: 600;
    cursor: pointer;
    margin-top: 0.25rem;
    transition: background 0.15s;
  }
  .btn-primary:hover:not(:disabled) { background: #8b1e26; }
  .btn-primary:disabled { opacity: 0.6; cursor: not-allowed; }

  .divider {
    display: flex;
    align-items: center;
    gap: 0.75rem;
    margin: 1.25rem 0;
    color: #9ca3af;
    font-size: 0.8rem;
  }
  .divider::before,
  .divider::after {
    content: '';
    flex: 1;
    height: 1px;
    background: #e5e7eb;
  }

  .btn-microsoft {
    display: flex;
    align-items: center;
    justify-content: center;
    gap: 0.75rem;
    height: 44px;
    border: 1.5px solid #d1d5db;
    border-radius: 6px;
    font-size: 0.95rem;
    font-weight: 600;
    color: #374151;
    text-decoration: none;
    transition: border-color 0.15s, background 0.15s;
  }
  .btn-microsoft:hover { border-color: #9ca3af; background: #f9fafb; }

  .no-auth-warning {
    text-align: center;
    color: #666;
    font-size: 0.875rem;
  }
</style>
