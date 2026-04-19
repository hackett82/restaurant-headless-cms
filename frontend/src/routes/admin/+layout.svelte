<script lang="ts">
	import type { Snippet } from 'svelte';
	import type { LayoutData } from './$types';

	let { data, children }: { data: LayoutData; children: Snippet } = $props();
</script>

{#if data.user}
	<header class="admin-header">
		<span class="admin-brand">P.F. Chang's CMS</span>
		<a href="/auth/logout" class="sign-out-link">Sign out →</a>
	</header>
{/if}

{@render children()}

<style>
	.admin-header {
		display: flex;
		align-items: center;
		justify-content: space-between;
		background: #111;
		color: #fff;
		padding: 0 24px;
		height: 52px;
		position: sticky;
		top: 0;
		z-index: 100;
	}

	.admin-brand {
		font-size: 15px;
		font-weight: 600;
		letter-spacing: 0.01em;
	}

	.sign-out-link {
		font-size: 13px;
		color: #aaa;
		text-decoration: none;
	}

	.sign-out-link:hover {
		color: #fff;
		text-decoration: underline;
	}
</style>
