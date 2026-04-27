<script lang="ts">
	import { enhance } from '$app/forms';
	import PageMeta from '$lib/components/ui/PageMeta.svelte';
	import AdminPageHead from '$lib/components/admin/AdminPageHead.svelte';
	import type { PageData } from './$types';

	let { data, form }: { data: PageData; form: any } = $props();

	let deletingId = $state<number | null>(null);
</script>

<PageMeta title="Food Categories — Admin" noindex={true} />

<div class="admin-shell">
	<main class="admin-main">
		<AdminPageHead title="Food Categories" />

		<div class="toolbar">
			<p class="page-sub">
				Manage menu category pages. Each category has a URL under <code>/menu/</code> and holds
				its own set of food items.
			</p>
			<a href="/admin/food-categories/new" class="btn-new">+ New Category</a>
		</div>

		{#if form?.error}
			<p class="alert alert--error">{form.error}</p>
		{/if}

		{#if data.categories.length === 0}
			<p class="empty-state">No food categories yet. Create one to get started.</p>
		{:else}
			<ul class="category-list">
				{#each data.categories as cat (cat.id)}
					<li class="category-row">
						<div class="category-row__info">
							<span class="category-row__name">{cat.name} Menu</span>
							<span class="category-row__meta">
								<code>/menu/{cat.slug}</code>
								{#if !cat.isVisible}
									<span class="badge badge--hidden">Hidden</span>
								{/if}
								<span class="badge badge--order">order {cat.sortOrder}</span>
							</span>
						</div>
						<div class="category-row__actions">
							<a href="/admin/food-categories/{cat.id}" class="btn-edit">Edit →</a>
							<form
								method="POST"
								action="?/delete"
								use:enhance={() => {
									deletingId = cat.id;
									return async ({ update }) => {
										deletingId = null;
										await update();
									};
								}}
							>
								<input type="hidden" name="id" value={cat.id} />
								<button
									type="submit"
									class="btn-delete"
									disabled={deletingId === cat.id}
									onclick={(e) => {
										if (!confirm(`Delete "${cat.name} Menu" and all its items?`)) {
											e.preventDefault();
										}
									}}
								>
									{deletingId === cat.id ? 'Deleting…' : 'Delete'}
								</button>
							</form>
						</div>
					</li>
				{/each}
			</ul>
		{/if}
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
		max-width: 860px;
		margin: 0 auto;
		padding: 40px 24px 80px;
		box-sizing: border-box;
	}

	.toolbar {
		display: flex;
		align-items: flex-start;
		justify-content: space-between;
		gap: 16px;
		margin-bottom: 24px;
	}

	.page-sub {
		font-size: 14px;
		color: #666;
		margin: 0;
	}

	.btn-new {
		display: inline-block;
		background: #a6262f;
		color: #fff;
		font-size: 14px;
		font-weight: 600;
		padding: 9px 18px;
		border-radius: 20px;
		text-decoration: none;
		white-space: nowrap;
		flex-shrink: 0;
	}

	.btn-new:hover {
		background: #8b1e26;
	}

	.alert--error {
		background: #fef2f2;
		border: 1px solid #fca5a5;
		color: #991b1b;
		padding: 10px 14px;
		border-radius: 6px;
		font-size: 14px;
		margin-bottom: 16px;
	}

	.empty-state {
		text-align: center;
		color: #888;
		padding: 48px 0;
		font-size: 15px;
	}

	.category-list {
		list-style: none;
		margin: 0;
		padding: 0;
		display: flex;
		flex-direction: column;
		gap: 10px;
	}

	.category-row {
		display: flex;
		align-items: center;
		justify-content: space-between;
		gap: 12px;
		background: #fff;
		border: 1px solid #e4e4e7;
		border-radius: 10px;
		padding: 14px 18px;
	}

	.category-row__info {
		display: flex;
		flex-direction: column;
		gap: 4px;
		min-width: 0;
	}

	.category-row__name {
		font-size: 15px;
		font-weight: 600;
	}

	.category-row__meta {
		display: flex;
		align-items: center;
		gap: 8px;
		flex-wrap: wrap;
		font-size: 12px;
		color: #888;
	}

	.category-row__meta code {
		font-size: 12px;
		background: #f4f4f5;
		padding: 2px 5px;
		border-radius: 3px;
	}

	.badge {
		font-size: 11px;
		font-weight: 600;
		padding: 2px 7px;
		border-radius: 10px;
	}

	.badge--hidden {
		background: #fef3c7;
		color: #92400e;
	}

	.badge--order {
		background: #f4f4f5;
		color: #666;
	}

	.category-row__actions {
		display: flex;
		align-items: center;
		gap: 8px;
		flex-shrink: 0;
	}

	.btn-edit {
		font-size: 14px;
		font-weight: 600;
		color: #a6262f;
		text-decoration: none;
		padding: 7px 16px;
		border: 1.5px solid #a6262f;
		border-radius: 18px;
		transition: background 0.15s, color 0.15s;
	}

	.btn-edit:hover {
		background: #a6262f;
		color: #fff;
	}

	.btn-delete {
		font-size: 13px;
		font-weight: 600;
		color: #dc2626;
		background: none;
		border: 1.5px solid #dc2626;
		border-radius: 18px;
		padding: 7px 14px;
		cursor: pointer;
		transition: background 0.15s, color 0.15s;
	}

	.btn-delete:hover:not(:disabled) {
		background: #dc2626;
		color: #fff;
	}

	.btn-delete:disabled {
		opacity: 0.5;
		cursor: not-allowed;
	}
</style>
