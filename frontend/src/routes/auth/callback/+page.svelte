<svelte:options runes={true} />

<script lang="ts">
  import PageMeta from '$lib/components/ui/PageMeta.svelte';
  import type { PageData } from './$types';

  let { data }: { data: PageData } = $props();
</script>

<PageMeta title="Signing in… — P.F. Chang's Admin" noindex={true} />

<div class="callback-shell">
  {#if data.error}
    <div class="error-card">
      <h1 class="error-heading">Sign-in failed</h1>
      <p class="error-message">{data.error}</p>
      <a href="/admin/login" class="btn-back">Back to Sign In</a>
    </div>
  {:else}
    <p class="loading">Completing sign-in…</p>
  {/if}
</div>

<style>
  :global(body) {
    margin: 0;
    font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', sans-serif;
    background: #f4f4f5;
  }

  .callback-shell {
    min-height: 100vh;
    display: flex;
    align-items: center;
    justify-content: center;
    padding: 24px;
  }

  .error-card {
    background: #fff;
    border: 1px solid #e4e4e7;
    border-radius: 12px;
    padding: 2rem;
    max-width: 400px;
    text-align: center;
  }

  .error-heading { font-size: 1.25rem; font-weight: 700; margin: 0 0 0.5rem; }
  .error-message { color: #666; font-size: 0.9rem; margin: 0 0 1.5rem; }

  .btn-back {
    display: inline-block;
    padding: 0.625rem 1.5rem;
    background: #a6262f;
    color: #fff;
    border-radius: 6px;
    font-weight: 600;
    text-decoration: none;
    font-size: 0.95rem;
  }

  .loading { color: #666; }
</style>
