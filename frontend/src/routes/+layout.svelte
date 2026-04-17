<script lang="ts">
	import type { LayoutData } from './$types';
	import Nav from '$lib/components/ui/Nav.svelte';
	import Footer from '$lib/components/ui/Footer.svelte';
	import CookieConsentBanner from '$lib/components/ui/CookieConsentBanner.svelte';
	import '../app.css';

	let { data, children }: { data: LayoutData; children: import('svelte').Snippet } = $props();
</script>

{#if data.previewMode}
	<div class="preview-banner" role="region" aria-label="Content preview notice">
		<span>
			You are previewing an unpublished page. This content is not visible to the public.
		</span>
		<a
			href={`${typeof window !== 'undefined' ? window.location.pathname : ''}`}
			class="preview-banner__close"
		>
			Close preview
		</a>
	</div>
{/if}

<Nav user={data.user} />

<main id="main-content">
	{@render children()}
</main>

<Footer />

<CookieConsentBanner />

<style>
	:global(*) {
		box-sizing: border-box;
		margin: 0;
		padding: 0;
	}

	:global(body) {
		font-family: var(--pfc-font-body, 'Avenir Next Condensed', sans-serif);
		color: var(--pfc-dark, #1a1a1a);
		background-color: #ffffff;
	}

	#main-content {
		min-height: 60vh;
	}

	.preview-banner {
		display: flex;
		align-items: center;
		justify-content: center;
		gap: 1.5rem;
		background: #fef3cd;
		color: #633806;
		padding: 0.75rem 1.5rem;
		font-family: var(--pfc-font-body, 'Avenir Next Condensed', sans-serif);
		font-size: 0.875rem;
		font-weight: 500;
		border-bottom: 2px solid #f59e0b;
		position: sticky;
		top: 0;
		z-index: 200;
	}

	.preview-banner__close {
		color: #633806;
		font-weight: 700;
		text-decoration: underline;
		white-space: nowrap;
	}

	.preview-banner__close:hover {
		color: #431f00;
	}
</style>
