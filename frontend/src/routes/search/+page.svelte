<svelte:options runes={true} />

<script lang="ts">
  import PageMeta from '$lib/components/ui/PageMeta.svelte';
  import SearchResultGroup from '$lib/components/search/SearchResultGroup.svelte';
  import type { PageData } from './+page.server';

  let { data }: { data: PageData } = $props();

  const totalResults = $derived(
    data.results
      ? data.results.pages.length + data.results.promotions.length + data.results.locations.length
      : 0
  );

  const pageItems = $derived(
    data.results?.pages.map((p) => ({
      id: p.id,
      title: p.title,
      slug: p.slug,
      href: p.slug === 'home' ? '/' : `/${p.slug}`
    })) ?? []
  );

  const promoItems = $derived(
    data.results?.promotions.map((p) => ({
      id: p.id,
      title: p.title,
      imageUrl: p.imageUrl,
      href: `/offers/${p.domain}`,
      subtitle: p.domain
    })) ?? []
  );
</script>

<PageMeta
  title={data.query ? `Search results for "${data.query}" — P.F. Chang's` : "Search — P.F. Chang's"}
  description="Search P.F. Chang's for menu items, promotions, locations, and more."
  noindex={true}
/>

<div class="search-page">
  <div class="search-header">
    <h1>Search</h1>

    <form method="GET" action="/search" class="search-form" role="search">
      <label for="search-input" class="sr-only">Search P.F. Chang's</label>
      <div class="search-input-wrap">
        <input
          id="search-input"
          type="search"
          name="q"
          value={data.query}
          placeholder="Search menus, promotions, locations…"
          class="search-input"
          autocomplete="off"
          minlength="2"
          aria-label="Search query"
        />
        <button type="submit" class="search-btn button button-red">Search</button>
      </div>
    </form>
  </div>

  <div class="search-body">
    {#if data.error}
      <p class="search-error" role="alert">{data.error}</p>

    {:else if !data.query}
      <p class="search-prompt">Enter a search term above to find menu items, promotions, and more.</p>

    {:else if data.results && totalResults === 0}
      <div class="no-results">
        <p class="no-results__message">
          No results found for <strong>"{data.query}"</strong>.
        </p>
        <p class="no-results__suggestion">Try a different search term or browse our menu.</p>
        <a href="/menu" class="button button-red pill">Browse Menu</a>
      </div>

    {:else if data.results}
      <p class="results-summary">
        {totalResults} result{totalResults !== 1 ? 's' : ''} for <strong>"{data.query}"</strong>
      </p>

      <SearchResultGroup heading="Pages" items={pageItems} />

      <SearchResultGroup heading="Promotions" items={promoItems} />

      {#if data.results.locations.length > 0}
        <SearchResultGroup
          heading="Locations"
          items={data.results.locations.map((l) => ({
            id: l.id,
            title: l.name,
            slug: l.slug,
            href: `/locations/${l.slug}`,
            subtitle: `${l.city}, ${l.state}`
          }))}
        />
      {/if}
    {/if}
  </div>
</div>

<style>
  .search-page {
    max-width: 800px;
    margin: 0 auto;
    padding: 48px 24px 80px;
  }

  .search-header {
    margin-bottom: 2.5rem;
  }

  .search-header h1 {
    font-family: var(--pfc-font-heading, serif);
    font-size: 2rem;
    font-weight: 900;
    text-transform: uppercase;
    color: #111;
    margin: 0 0 1.25rem;
    line-height: 1.2;
  }

  .search-form {
    display: flex;
    flex-direction: column;
    gap: 0.75rem;
  }

  .search-input-wrap {
    display: flex;
    gap: 0.5rem;
  }

  .search-input {
    flex: 1;
    height: 48px;
    padding: 0 1rem;
    border: 2px solid #d1d5db;
    border-radius: 6px;
    font-family: var(--pfc-font-body, sans-serif);
    font-size: 1rem;
    color: #111;
    transition: border-color 0.15s;
    outline: none;
  }

  .search-input:focus {
    border-color: var(--pfc-red, #a6262f);
  }

  .search-btn {
    height: 48px;
    padding: 0 1.5rem;
    white-space: nowrap;
    border-radius: 6px;
    font-size: 1rem;
  }

  .sr-only {
    position: absolute;
    width: 1px;
    height: 1px;
    overflow: hidden;
    clip: rect(0 0 0 0);
    white-space: nowrap;
  }

  .search-error {
    color: var(--pfc-red, #a6262f);
    font-weight: 600;
    padding: 1rem;
    border: 1px solid var(--pfc-red, #a6262f);
    border-radius: 6px;
    background: #fff5f5;
  }

  .search-prompt {
    color: #555;
    font-size: 1rem;
  }

  .no-results {
    text-align: center;
    padding: 3rem 0;
  }

  .no-results__message {
    font-size: 1.15rem;
    color: #111;
    margin-bottom: 0.5rem;
  }

  .no-results__suggestion {
    color: #666;
    margin-bottom: 1.5rem;
  }

  .results-summary {
    color: #555;
    font-size: 0.95rem;
    margin-bottom: 2rem;
  }

  @media (max-width: 640px) {
    .search-input-wrap {
      flex-direction: column;
    }

    .search-btn {
      width: 100%;
    }
  }
</style>
