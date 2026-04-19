<script lang="ts">
	let { title }: { title: string } = $props();
</script>

<div class="page-head">
	<h1 class="page-heading">{title}</h1>
	<a href="/auth/logout" class="sign-out-link">Sign out →</a>
</div>

<style>
	.page-head {
		display: flex;
		align-items: baseline;
		justify-content: space-between;
		margin-bottom: 6px;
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
