<svelte:options runes={true} />

<script lang="ts">
  import { enhance } from '$app/forms';
  import PageMeta from '$lib/components/ui/PageMeta.svelte';
  import ConfirmModal from '$lib/components/admin/ConfirmModal.svelte';
  import type { PageData, ActionData } from './$types';

  let { data, form }: { data: PageData; form: ActionData } = $props();

  let showFillConfirm = $state(false);

  const status = $derived(form?.status ?? data.status);

  const hasEmpty = $derived(
    status !== null &&
    (status.homePage.status === 'empty' || status.promotions.status === 'empty')
  );
</script>

<PageMeta title="Seed Status — Admin" noindex={true} />

<div class="admin-shell">
  <header class="admin-header">
    <span class="admin-title">P.F. Chang's CMS</span>
    <nav class="admin-nav">
      <a href="/admin">← Dashboard</a>
    </nav>
  </header>

  <main class="admin-main">
    <h1 class="page-heading">Seed Data Status</h1>
    <p class="page-sub">
      Review whether required seed data is present. Use "Fill Missing" to insert
      default POC content into any empty categories.
    </p>

    {#if form?.filled}
      <div class="alert alert--success" role="status">Seed data filled successfully.</div>
    {/if}

    {#if data.error || form?.error}
      <div class="alert alert--error" role="alert">{data.error ?? form?.error}</div>
    {/if}

    {#if status?.isProductionEnvironment}
      <div class="alert alert--warning" role="note">
        Running in <strong>Production</strong>. Seed fill is disabled — content is owned by the
        CMS and must not be overwritten by the seeder.
      </div>
    {/if}

    {#if status}
      <div class="status-card">
        <table class="status-table">
          <thead>
            <tr>
              <th>Category</th>
              <th>Status</th>
              <th>Count</th>
            </tr>
          </thead>
          <tbody>
            <tr>
              <td>{status.homePage.category}</td>
              <td>
                <span class="badge badge--{status.homePage.status}">
                  {status.homePage.status}
                </span>
              </td>
              <td>{status.homePage.count}</td>
            </tr>
            <tr>
              <td>{status.promotions.category}</td>
              <td>
                <span class="badge badge--{status.promotions.status}">
                  {status.promotions.status}
                </span>
              </td>
              <td>{status.promotions.count}</td>
            </tr>
          </tbody>
        </table>
      </div>

      {#if !status.isProductionEnvironment && hasEmpty}
        <div class="actions">
          <button
            type="button"
            class="btn-fill"
            onclick={() => (showFillConfirm = true)}
          >
            Fill Missing Data
          </button>
        </div>
      {/if}
    {/if}

    {#if showFillConfirm}
      <form
        method="POST"
        action="?/fill"
        use:enhance
        id="fill-form"
        style="display:none"
      ></form>

      <ConfirmModal
        title="Fill Missing Seed Data"
        message="This will insert default POC content (Wine Wednesday, Flavor in Bloom, Lunch Specials) into any empty categories. Existing content will not be overwritten."
        confirmLabel="Fill Data"
        variant="warning"
        onconfirm={() => {
          showFillConfirm = false;
          (document.getElementById('fill-form') as HTMLFormElement).requestSubmit();
        }}
        oncancel={() => (showFillConfirm = false)}
      />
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

  .admin-nav { display: flex; gap: 1rem; }
  .admin-nav a { font-size: 13px; color: #aaa; text-decoration: none; }
  .admin-nav a:hover { color: #fff; }

  .admin-main {
    max-width: 680px;
    margin: 0 auto;
    padding: 40px 24px;
  }

  .page-heading { font-size: 24px; font-weight: 700; margin: 0 0 6px; }
  .page-sub { font-size: 14px; color: #666; margin: 0 0 28px; }

  .alert {
    padding: 0.75rem 1rem;
    border-radius: 6px;
    font-size: 0.9rem;
    margin-bottom: 1.25rem;
  }
  .alert--success { background: #f0fdf4; border: 1px solid #86efac; color: #166534; }
  .alert--error   { background: #fff5f5; border: 1px solid #fca5a5; color: #991b1b; }
  .alert--warning { background: #fffbeb; border: 1px solid #fcd34d; color: #92400e; }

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
    font-size: 0.95rem;
  }

  .status-table th {
    background: #f9f9fb;
    padding: 10px 16px;
    text-align: left;
    font-size: 12px;
    font-weight: 700;
    text-transform: uppercase;
    letter-spacing: 0.05em;
    color: #666;
    border-bottom: 1px solid #e4e4e7;
  }

  .status-table td {
    padding: 14px 16px;
    border-bottom: 1px solid #f0f0f0;
  }

  .status-table tr:last-child td { border-bottom: none; }

  .badge {
    display: inline-block;
    padding: 3px 10px;
    border-radius: 20px;
    font-size: 12px;
    font-weight: 600;
    text-transform: uppercase;
    letter-spacing: 0.04em;
  }

  .badge--seeded { background: #f0fdf4; color: #166534; border: 1px solid #86efac; }
  .badge--empty  { background: #fff5f5; color: #991b1b; border: 1px solid #fca5a5; }
  .badge--locked { background: #f4f4f5; color: #555;    border: 1px solid #d4d4d8; }

  .actions { display: flex; justify-content: flex-end; }

  .btn-fill {
    background: #a6262f;
    color: #fff;
    border: none;
    border-radius: 6px;
    padding: 0.625rem 1.5rem;
    font-size: 0.95rem;
    font-weight: 600;
    cursor: pointer;
    transition: background 0.15s;
  }
  .btn-fill:hover { background: #8b1e26; }
</style>
