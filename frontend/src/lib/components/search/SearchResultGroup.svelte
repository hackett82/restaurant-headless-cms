<svelte:options runes={true} />

<script lang="ts">
  interface ResultItem {
    id: number;
    title: string;
    slug?: string;
    href?: string;
    subtitle?: string;
    imageUrl?: string | null;
  }

  interface Props {
    heading: string;
    items: ResultItem[];
    baseHref?: string;
  }

  const { heading, items, baseHref = '' }: Props = $props();
</script>

{#if items.length > 0}
  <section class="result-group" aria-label={heading}>
    <h2 class="group-heading">{heading}</h2>
    <ul class="result-list">
      {#each items as item (item.id)}
        <li class="result-item">
          <a
            href={item.href ?? `${baseHref}/${item.slug}`}
            class="result-link"
          >
            {#if item.imageUrl}
              <img
                src={item.imageUrl}
                alt={item.title}
                class="result-thumb"
                loading="lazy"
              />
            {/if}
            <div class="result-text">
              <span class="result-title">{item.title}</span>
              {#if item.subtitle}
                <span class="result-subtitle">{item.subtitle}</span>
              {/if}
            </div>
          </a>
        </li>
      {/each}
    </ul>
  </section>
{/if}

<style>
  .result-group {
    margin-bottom: 2.5rem;
  }

  .group-heading {
    font-family: var(--pfc-font-heading, serif);
    font-size: 1.1rem;
    font-weight: 700;
    text-transform: uppercase;
    color: var(--pfc-red, #a6262f);
    border-bottom: 2px solid var(--pfc-red, #a6262f);
    padding-bottom: 0.4rem;
    margin: 0 0 1rem;
    letter-spacing: 0.05em;
  }

  .result-list {
    list-style: none;
    margin: 0;
    padding: 0;
    display: flex;
    flex-direction: column;
    gap: 0.5rem;
  }

  .result-item {
    border-radius: 6px;
    overflow: hidden;
    border: 1px solid #e4e4e7;
    background: #fff;
    transition: border-color 0.15s;
  }

  .result-item:hover {
    border-color: var(--pfc-red, #a6262f);
  }

  .result-link {
    display: flex;
    align-items: center;
    gap: 1rem;
    padding: 0.75rem 1rem;
    text-decoration: none;
    color: inherit;
  }

  .result-thumb {
    width: 72px;
    height: 48px;
    object-fit: cover;
    border-radius: 4px;
    flex-shrink: 0;
  }

  .result-text {
    display: flex;
    flex-direction: column;
    gap: 0.2rem;
  }

  .result-title {
    font-weight: 600;
    font-size: 0.95rem;
    color: #111;
  }

  .result-subtitle {
    font-size: 0.82rem;
    color: #666;
  }
</style>
