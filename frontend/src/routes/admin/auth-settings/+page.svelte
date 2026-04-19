<svelte:options runes={true} />

<script lang="ts">
  import PageMeta from '$lib/components/ui/PageMeta.svelte';
  import type { PageData } from './$types';

  let { data }: { data: PageData } = $props();
</script>

<PageMeta title="Auth Settings — Admin" noindex={true} />

<div class="admin-shell">
  <header class="admin-header">
    <span class="admin-title">P.F. Chang's CMS</span>
    <nav class="admin-nav">
      <a href="/admin">← Dashboard</a>
      <form method="POST" action="/auth/logout" style="margin:0">
        <button type="submit" class="btn-logout">Sign Out</button>
      </form>
    </nav>
  </header>

  <main class="admin-main">
    <h1 class="page-heading">Auth Settings</h1>
    <p class="page-sub">
      Read-only view of active authentication providers. To change these settings,
      update <code>Auth:LocalAuthEnabled</code> or <code>Auth:Entra:TenantId</code>
      in Azure App Service Configuration (production) or
      <code>appsettings.Development.json</code> (local dev), then restart the API.
    </p>

    {#if data.error}
      <div class="alert alert--error" role="alert">{data.error}</div>
    {/if}

    {#if data.authConfig}
      <div class="status-card">
        <table class="status-table">
          <thead>
            <tr>
              <th>Provider</th>
              <th>Status</th>
              <th>Detail</th>
            </tr>
          </thead>
          <tbody>
            <tr>
              <td>Local Auth</td>
              <td>
                <span class="badge badge--{data.authConfig.localAuthEnabled ? 'enabled' : 'disabled'}">
                  {data.authConfig.localAuthEnabled ? 'Enabled' : 'Disabled'}
                </span>
              </td>
              <td class="detail">
                {data.authConfig.localAuthEnabled
                  ? 'POST /api/auth/login accepts email + password'
                  : 'Disabled — production mode. Local login returns HTTP 403.'}
              </td>
            </tr>
            <tr>
              <td>Entra ID (SSO)</td>
              <td>
                <span class="badge badge--{data.authConfig.entra ? 'enabled' : 'disabled'}">
                  {data.authConfig.entra ? 'Configured' : 'Not configured'}
                </span>
              </td>
              <td class="detail">
                {#if data.authConfig.entra}
                  Tenant: <code>{data.authConfig.entra.tenantId}</code>
                {:else}
                  Set <code>Auth:Entra:TenantId</code> in config to enable SSO.
                {/if}
              </td>
            </tr>
            <tr>
              <td>Active Provider</td>
              <td>
                <span class="badge badge--provider">{data.authConfig.provider}</span>
              </td>
              <td class="detail">
                {data.authConfig.provider === 'Both'
                  ? 'Local and Entra ID both active (development/staging)'
                  : data.authConfig.provider === 'Entra'
                  ? 'Production mode — Entra ID only'
                  : 'Local auth only (development)'}
              </td>
            </tr>
          </tbody>
        </table>
      </div>

      <div class="info-box">
        <strong>SuperAdmin note:</strong> These settings are controlled by server configuration,
        not the database. Changes require a configuration update and API restart.
        This page is visible to SuperAdmin role only.
      </div>
    {/if}
  </main>
</div>

<style>
  :global(body) {
    margin: 0;
    font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', sans-serif;
    background: #f4f4f5;
    color: #111;
  }

  .admin-shell { min-height: 100vh; }

  .admin-header {
    display: flex;
    align-items: center;
    background: #111;
    color: #fff;
    padding: 0 24px;
    height: 56px;
    gap: 1.5rem;
  }

  .admin-title { font-size: 15px; font-weight: 600; flex: 1; }

  .admin-nav { display: flex; align-items: center; gap: 1rem; }
  .admin-nav a { font-size: 13px; color: #aaa; text-decoration: none; }
  .admin-nav a:hover { color: #fff; }

  .btn-logout {
    font-size: 13px;
    color: #aaa;
    background: none;
    border: 1px solid #444;
    border-radius: 4px;
    padding: 4px 10px;
    cursor: pointer;
  }
  .btn-logout:hover { color: #fff; border-color: #aaa; }

  .admin-main {
    max-width: 760px;
    margin: 0 auto;
    padding: 40px 24px;
  }

  .page-heading { font-size: 24px; font-weight: 700; margin: 0 0 6px; }
  .page-sub { font-size: 14px; color: #666; margin: 0 0 28px; line-height: 1.6; }
  .page-sub code { background: #f0f0f2; padding: 1px 4px; border-radius: 3px; font-size: 13px; }

  .alert {
    padding: 0.75rem 1rem;
    border-radius: 6px;
    font-size: 0.9rem;
    margin-bottom: 1.25rem;
  }
  .alert--error { background: #fff5f5; border: 1px solid #fca5a5; color: #991b1b; }

  .status-card {
    background: #fff;
    border: 1px solid #e4e4e7;
    border-radius: 10px;
    overflow: hidden;
    margin-bottom: 1.5rem;
  }

  .status-table {
    width: 100%;
    border-collapse: collapse;
    font-size: 0.9rem;
  }

  .status-table th {
    background: #f9f9fb;
    padding: 10px 16px;
    text-align: left;
    font-size: 11px;
    font-weight: 700;
    text-transform: uppercase;
    letter-spacing: 0.05em;
    color: #666;
    border-bottom: 1px solid #e4e4e7;
  }

  .status-table td {
    padding: 14px 16px;
    border-bottom: 1px solid #f0f0f0;
    vertical-align: top;
  }

  .status-table tr:last-child td { border-bottom: none; }

  .detail { color: #555; font-size: 0.85rem; }
  .detail code { background: #f0f0f2; padding: 1px 4px; border-radius: 3px; }

  .badge {
    display: inline-block;
    padding: 3px 10px;
    border-radius: 20px;
    font-size: 11px;
    font-weight: 700;
    text-transform: uppercase;
    letter-spacing: 0.04em;
    white-space: nowrap;
  }

  .badge--enabled  { background: #f0fdf4; color: #166534; border: 1px solid #86efac; }
  .badge--disabled { background: #f4f4f5; color: #555;    border: 1px solid #d4d4d8; }
  .badge--provider { background: #eff6ff; color: #1d4ed8; border: 1px solid #93c5fd; }

  .info-box {
    background: #fffbeb;
    border: 1px solid #fcd34d;
    border-radius: 8px;
    padding: 1rem 1.25rem;
    font-size: 0.875rem;
    color: #92400e;
    line-height: 1.5;
  }
</style>
