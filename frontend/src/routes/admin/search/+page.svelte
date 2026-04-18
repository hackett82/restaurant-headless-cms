<svelte:options runes={true} />

<script lang="ts">
  import PageMeta from '$lib/components/ui/PageMeta.svelte';
  import type { PageData, ActionData } from './$types';

  let { data, form }: { data: PageData; form: ActionData } = $props();
</script>

<PageMeta title="Search Settings — Admin" noindex={true} />

<div class="admin-shell">
  <header class="admin-header">
    <span class="admin-title">P.F. Chang's CMS</span>
    <nav class="admin-nav">
      <a href="/admin">← Dashboard</a>
      <a href="/search" target="_blank" rel="noopener">View Search ↗</a>
    </nav>
  </header>

  <main class="admin-main">
    <h1 class="page-heading">Search Settings</h1>
    <p class="page-sub">Control which content types appear in site search results.</p>

    {#if form?.saved}
      <div class="alert alert--success" role="status">Settings saved successfully.</div>
    {/if}

    {#if form?.error}
      <div class="alert alert--error" role="alert">{form.error}</div>
    {/if}

    <form method="POST" action="?/save" class="settings-form">

      <fieldset class="fieldset">
        <legend class="fieldset-legend">Result Categories</legend>

        <label class="toggle-row">
          <span class="toggle-label">
            <span class="toggle-name">Pages</span>
            <span class="toggle-desc">CMS pages (home, menu, etc.)</span>
          </span>
          <input
            type="checkbox"
            name="pagesEnabled"
            checked={data.config.pagesEnabled}
            class="toggle-checkbox"
          />
        </label>

        <label class="toggle-row">
          <span class="toggle-label">
            <span class="toggle-name">Promotions</span>
            <span class="toggle-desc">Active promotions within their date window</span>
          </span>
          <input
            type="checkbox"
            name="promotionsEnabled"
            checked={data.config.promotionsEnabled}
            class="toggle-checkbox"
          />
        </label>

        <label class="toggle-row">
          <span class="toggle-label">
            <span class="toggle-name">Locations</span>
            <span class="toggle-desc">Restaurant locations (requires Location entity)</span>
          </span>
          <input
            type="checkbox"
            name="locationsEnabled"
            checked={data.config.locationsEnabled}
            class="toggle-checkbox"
          />
        </label>
      </fieldset>

      <fieldset class="fieldset">
        <legend class="fieldset-legend">Limits</legend>

        <div class="field-row">
          <label for="maxResultsPerCategory" class="field-label">
            Max results per category
            <span class="field-hint">1–50. Controls how many pages/promotions appear per section.</span>
          </label>
          <input
            id="maxResultsPerCategory"
            type="number"
            name="maxResultsPerCategory"
            value={data.config.maxResultsPerCategory}
            min="1"
            max="50"
            class="field-input"
          />
        </div>

        <div class="field-row">
          <label for="minQueryLength" class="field-label">
            Minimum query length
            <span class="field-hint">1–10 characters. Shorter queries are rejected before hitting the database.</span>
          </label>
          <input
            id="minQueryLength"
            type="number"
            name="minQueryLength"
            value={data.config.minQueryLength}
            min="1"
            max="10"
            class="field-input"
          />
        </div>
      </fieldset>

      <div class="form-actions">
        <button type="submit" class="btn-save">Save Settings</button>
      </div>
    </form>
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
  .alert--error { background: #fff5f5; border: 1px solid #fca5a5; color: #991b1b; }

  .settings-form { display: flex; flex-direction: column; gap: 1.5rem; }

  .fieldset {
    border: 1px solid #e4e4e7;
    border-radius: 10px;
    background: #fff;
    padding: 1.25rem 1.5rem;
    margin: 0;
  }

  .fieldset-legend {
    font-size: 13px;
    font-weight: 700;
    text-transform: uppercase;
    letter-spacing: 0.05em;
    color: #555;
    padding: 0 4px;
  }

  .toggle-row {
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 1rem;
    padding: 0.75rem 0;
    border-bottom: 1px solid #f0f0f0;
    cursor: pointer;
  }
  .toggle-row:last-child { border-bottom: none; }

  .toggle-label { display: flex; flex-direction: column; gap: 2px; }
  .toggle-name { font-size: 0.95rem; font-weight: 600; }
  .toggle-desc { font-size: 0.8rem; color: #888; }

  .toggle-checkbox {
    width: 20px;
    height: 20px;
    cursor: pointer;
    accent-color: #a6262f;
    flex-shrink: 0;
  }

  .field-row {
    display: flex;
    flex-direction: column;
    gap: 0.4rem;
    padding: 0.75rem 0;
    border-bottom: 1px solid #f0f0f0;
  }
  .field-row:last-child { border-bottom: none; }

  .field-label {
    display: flex;
    flex-direction: column;
    gap: 2px;
    font-size: 0.95rem;
    font-weight: 600;
  }

  .field-hint { font-size: 0.8rem; font-weight: 400; color: #888; }

  .field-input {
    width: 100px;
    height: 36px;
    padding: 0 0.75rem;
    border: 1.5px solid #d1d5db;
    border-radius: 6px;
    font-size: 0.95rem;
  }
  .field-input:focus {
    outline: none;
    border-color: #a6262f;
  }

  .form-actions { display: flex; justify-content: flex-end; }

  .btn-save {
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
  .btn-save:hover { background: #8b1e26; }
</style>
