<script lang="ts">
	import type { Snippet } from 'svelte';

	let { children }: { children: Snippet } = $props();
</script>

<div class="admin-offset">
	{@render children()}
</div>

<style>
	.admin-offset {
		padding-top: var(--header-height, 80px);
	}
</style>
