<script lang="ts">
	import PageMeta from '$lib/components/ui/PageMeta.svelte';
	import AdminPageHead from '$lib/components/admin/AdminPageHead.svelte';
	import type { PageData } from './$types';

	let { data }: { data: PageData } = $props();
</script>

<PageMeta title="Admin Dashboard — P.F. Chang's" noindex={true} />

<div class="admin-shell">
	<main class="admin-main">
		<AdminPageHead title="Dashboard" back={false} />
		<p class="page-sub">Select a page to edit.</p>

		<ul class="page-list">
			<li class="page-card">
				<div class="page-card__info">
					<span class="page-card__name">Home Page</span>
					<span class="page-card__slug">/</span>
				</div>
				<a href="/admin/pages/home" class="page-card__link">Edit →</a>
			</li>
			<li class="page-card">
				<div class="page-card__info">
					<span class="page-card__name">Home - Carousel Slides</span>
					<span class="page-card__slug">Manage the 8 homepage hero carousel slides</span>
				</div>
				<a href="/admin/carousel" class="page-card__link">Edit →</a>
			</li>
			<li class="page-card">
				<div class="page-card__info">
					<span class="page-card__name">Home - LTO Section</span>
					<span class="page-card__slug">Manage the Flavor in Bloom section title, subhead, and food items</span>
				</div>
				<a href="/admin/lto" class="page-card__link">Edit →</a>
			</li>
			<li class="page-card">
				<div class="page-card__info">
					<span class="page-card__name">Food Categories</span>
					<span class="page-card__slug">Manage /menu/[slug] pages and their food items</span>
				</div>
				<a href="/admin/food-categories" class="page-card__link">Manage →</a>
			</li>
		</ul>

		<h2 class="section-heading">Tools</h2>
		<ul class="page-list">
			<li class="page-card">
				<div class="page-card__info">
					<span class="page-card__name">Seed Data Status</span>
					<span class="page-card__slug">Check and fill missing default content</span>
				</div>
				<a href="/admin/seed-status" class="page-card__link">Open →</a>
			</li>
			{#if data.user?.role === 'SuperAdmin'}
			<li class="page-card">
				<div class="page-card__info">
					<span class="page-card__name">Auth Settings</span>
					<span class="page-card__slug">View active authentication providers — SuperAdmin only</span>
				</div>
				<a href="/admin/auth-settings" class="page-card__link">Open →</a>
			</li>
			{/if}
		</ul>
	</main>
</div>

<style>
	:global(body) {
		margin: 0;
		font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', sans-serif;
		background: #f4f4f5;
		color: #111;
	}

	.admin-shell {
		min-height: 100vh;
	}

	.admin-main {
		max-width: 760px;
		margin: 0 auto;
		padding: 40px 24px;
		box-sizing: border-box;
	}



	.page-sub {
		font-size: 14px;
		color: #666;
		margin: 0 0 28px;
	}

	.section-heading {
		font-size: 16px;
		font-weight: 700;
		color: #555;
		margin: 2rem 0 0.75rem;
	}

	.page-list {
		list-style: none;
		margin: 0;
		padding: 0;
		display: flex;
		flex-direction: column;
		gap: 12px;
	}

	.page-card {
		display: flex;
		align-items: center;
		justify-content: space-between;
		background: #fff;
		border: 1px solid #e4e4e7;
		border-radius: 10px;
		padding: 16px 20px;
	}

	.page-card__info {
		display: flex;
		flex-direction: column;
		gap: 3px;
	}

	.page-card__name {
		font-size: 15px;
		font-weight: 600;
	}

	.page-card__slug {
		font-size: 13px;
		color: #888;
		font-family: monospace;
	}

	.page-card__link {
		font-size: 14px;
		font-weight: 600;
		color: #a6262f;
		text-decoration: none;
		padding: 8px 18px;
		border: 1.5px solid #a6262f;
		border-radius: 20px;
		transition: background 0.15s, color 0.15s;
	}

	.page-card__link:hover {
		background: #a6262f;
		color: #fff;
	}
</style>
