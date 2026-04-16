<script lang="ts">
	interface Props {
		title: string;
		description?: string;
		canonical?: string;
		noindex?: boolean;
	}

	let { title, description, canonical, noindex = false }: Props = $props();
</script>

<svelte:head>
	<title>{title}</title>
	{#if description}
		<meta name="description" content={description} />
		<meta property="og:description" content={description} />
	{/if}
	{#if canonical}
		<link rel="canonical" href={canonical} />
	{/if}
	{#if noindex}
		<meta name="robots" content="noindex, nofollow" />
	{/if}
	<meta property="og:title" content={title} />
</svelte:head>
