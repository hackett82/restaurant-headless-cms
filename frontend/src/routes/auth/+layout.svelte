<script lang="ts">
	import type { LayoutData } from './$types';
	import '../../../app.css';

	let { data, children }: { data: LayoutData; children: import('svelte').Snippet } = $props();
</script>

{@render children()}
