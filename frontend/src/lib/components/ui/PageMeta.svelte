<svelte:options runes={false} />

<script lang="ts">
	// Props — all public routes must pass title, description, and canonical.
	// Admin pages must pass noindex=true — no exceptions.
	// Preview pages automatically get noindex via the previewMode prop.
	export let title: string;
	export let description: string = '';
	export let canonical: string = '';
	export let ogImage: string = '/og-default.jpg';
	export let noindex: boolean = false;
	export let previewMode: boolean = false;
	export let jsonLd: Record<string, unknown> | null = null;

	// Append site name to every title unless it is already present
	const fullTitle = title.includes('P.F. Chang') ? title : `${title} | P.F. Chang's`;
</script>

<svelte:head>
	<title>{fullTitle}</title>
	{#if description}
		<meta name="description" content={description} />
	{/if}
	{#if canonical}
		<link rel="canonical" href={canonical} />
	{/if}

	{#if noindex || previewMode}
		<meta name="robots" content="noindex,nofollow" />
	{:else}
		<meta name="robots" content="index,follow" />
	{/if}

	<!-- Open Graph -->
	<meta property="og:title" content={fullTitle} />
	{#if description}
		<meta property="og:description" content={description} />
	{/if}
	{#if canonical}
		<meta property="og:url" content={canonical} />
	{/if}
	<meta property="og:image" content={ogImage} />
	<meta property="og:type" content="website" />
	<meta property="og:site_name" content="P.F. Chang's" />

	<!-- Twitter Card -->
	<meta name="twitter:card" content="summary_large_image" />
	<meta name="twitter:title" content={fullTitle} />
	{#if description}
		<meta name="twitter:description" content={description} />
	{/if}
	<meta name="twitter:image" content={ogImage} />

	<!-- JSON-LD structured data -->
	{#if jsonLd}
		{@html `<script type="application/ld+json">${JSON.stringify(jsonLd)}<\/script>`}
	{/if}
</svelte:head>
