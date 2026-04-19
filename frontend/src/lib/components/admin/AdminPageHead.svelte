<script lang="ts">
	let { title, back = true }: { title: string; back?: boolean } = $props();
</script>

<div class="page-head">
	<div class="page-head__left">
		{#if back}
			<a href="/admin" class="back-link">← Dashboard</a>
		{/if}
		<h1 class="page-heading">{title}</h1>
	</div>
	<a href="/auth/logout" class="sign-out-link">Sign out →</a>
</div>

<style>
	.page-head {
		display: flex;
		align-items: baseline;
		justify-content: space-between;
		margin-bottom: 6px;
	}

	.page-head__left {
		display: flex;
		align-items: baseline;
		gap: 16px;
	}

	.back-link {
		font-size: 13px;
		color: #888;
		text-decoration: none;
		white-space: nowrap;
		flex-shrink: 0;
	}

	.back-link:hover {
		color: #111;
		text-decoration: underline;
	}

	.page-heading {
		font-size: 24px;
		font-weight: 700;
		margin: 0;
	}

	.sign-out-link {
		font-size: 13px;
		color: #888;
		text-decoration: none;
		white-space: nowrap;
		flex-shrink: 0;
	}

	.sign-out-link:hover {
		color: #a6262f;
		text-decoration: underline;
	}
</style>
