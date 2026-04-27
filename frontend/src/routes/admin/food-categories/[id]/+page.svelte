<script lang="ts">
	import { enhance } from '$app/forms';
	import { untrack } from 'svelte';
	import PageMeta from '$lib/components/ui/PageMeta.svelte';
	import AdminPageHead from '$lib/components/admin/AdminPageHead.svelte';
	import type { FoodItemDto } from '$lib/types/api';
	import type { PageData } from './$types';

	let { data, form }: { data: PageData; form: any } = $props();

	// ── Category fields ───────────────────────────────────────────────────────
	let catName = $state(untrack(() => data.category.name));
	let catSlug = $state(untrack(() => data.category.slug));
	let catDescription = $state(untrack(() => data.category.description ?? ''));
	let catIsVisible = $state(untrack(() => data.category.isVisible));
	let catSortOrder = $state(untrack(() => data.category.sortOrder));
	let catSlugTouched = $state(true); // already saved — don't auto-derive
	let catSaving = $state(false);

	function deriveSlug(n: string) {
		return (
			n
				.toLowerCase()
				.trim()
				.replace(/[^a-z0-9\s-]/g, '')
				.replace(/\s+/g, '-')
				.replace(/-+/g, '-') + '-menu'
		);
	}

	$effect(() => {
		if (catName && !catSlugTouched) {
			catSlug = deriveSlug(catName);
		}
	});

	// ── Item list state ───────────────────────────────────────────────────────
	type ItemState = FoodItemDto & { expanded: boolean; saving: boolean; deleting: boolean };

	let items = $state<ItemState[]>(
		untrack(() =>
			data.category.items.map((i) => ({ ...i, expanded: false, saving: false, deleting: false }))
		)
	);

	// Sync items when server reloads after an action
	$effect(() => {
		const fresh = data.category.items;
		// untrack the items read to avoid a reactive loop — we only want to re-run when fresh data arrives
		const expandedIds = new Set(untrack(() => items.filter((i) => i.expanded).map((i) => i.id)));
		items = fresh.map((i) => ({
			...i,
			expanded: expandedIds.has(i.id),
			saving: false,
			deleting: false
		}));
	});

	function toggleItem(id: number) {
		const item = items.find((i) => i.id === id);
		if (item) item.expanded = !item.expanded;
	}

	// ── Add-item form state ───────────────────────────────────────────────────
	let addExpanded = $state(false);
	let addSaving = $state(false);
	let newName = $state('');
	let newSlug = $state('');
	let newDescription = $state('');
	let newImageUrl = $state('');
	let newOloUrl = $state('');
	let newSortOrder = $state(items.length);
	let newIsVisible = $state(true);
	let newIsSpicy = $state(false);
	let newIsVegetarian = $state(false);
	let newHasGFO = $state(false);
	let newIsNew = $state(false);
	let newIsRaw = $state(false);

	// Success/error tracking by action
	const catSuccess = $derived(form?.action === 'category' && form?.success);
	const catError = $derived(form?.action === 'category' ? form?.error : null);
	const addItemError = $derived(form?.action === 'addItem' ? form?.error : null);

	function itemUpdateSuccess(id: number) {
		return form?.action === 'updateItem' && form?.itemId === id && form?.success;
	}
	function itemUpdateError(id: number) {
		return form?.action === 'updateItem' && form?.itemId === id ? form?.error : null;
	}
</script>

<PageMeta title="{data.category.name} Menu — Admin" noindex={true} />

<div class="admin-shell">
	<main class="admin-main">
		<AdminPageHead title="{data.category.name} Menu" />
			<a href="/admin/food-categories" class="back-sub">← Food Categories</a>

		<!-- ── Category metadata form ── -->
		<section class="section">
			<h2 class="section-title">Category Details</h2>

			{#if catSuccess}
				<p class="alert alert--success">Category saved.</p>
			{/if}
			{#if catError}
				<p class="alert alert--error">{catError}</p>
			{/if}

			<form
				method="POST"
				action="?/updateCategory"
				use:enhance={() => {
					catSaving = true;
					return async ({ update }) => {
						catSaving = false;
						await update({ reset: false });
					};
				}}
			>
				<div class="field-grid">
					<div class="field">
						<label for="catName">
							Category Name
							<span class="field-hint">The word "Menu" is appended automatically</span>
						</label>
						<input
							id="catName"
							name="name"
							type="text"
							bind:value={catName}
							maxlength="300"
							required
						/>
					</div>

					<div class="field">
						<label for="catSlug">
							URL Slug
							<span class="field-hint">Public URL: /menu/{catSlug || '…'}</span>
						</label>
						<input
							id="catSlug"
							name="slug"
							type="text"
							bind:value={catSlug}
							oninput={() => (catSlugTouched = true)}
							maxlength="200"
							pattern="[a-z0-9-]+"
							required
						/>
					</div>

					<div class="field field--full">
						<label for="catDesc">
							Page Description
							<span class="field-hint">Shown below the heading on the public page</span>
						</label>
						<textarea
							id="catDesc"
							name="description"
							bind:value={catDescription}
							maxlength="1000"
							rows="2"
						></textarea>
					</div>

					<div class="field">
						<label for="catOrder">
							Sort Order
							<span class="field-hint">Lower numbers appear first in dropdowns</span>
						</label>
						<input
							id="catOrder"
							name="sortOrder"
							type="number"
							bind:value={catSortOrder}
							min="0"
							max="9999"
						/>
					</div>

					<div class="field">
						<label class="toggle-label">
							<input type="checkbox" class="toggle-checkbox" bind:checked={catIsVisible} />
							<span class="toggle-track"><span class="toggle-thumb"></span></span>
							<span class="toggle-text">{catIsVisible ? 'Visible' : 'Hidden'}</span>
						</label>
						<input type="hidden" name="isVisible" value={String(catIsVisible)} />
						<span class="field-hint">Hidden categories are not accessible publicly</span>
					</div>
				</div>

				<div class="form-footer">
					<button type="submit" class="btn-save" disabled={catSaving}>
						{catSaving ? 'Saving…' : 'Save Category'}
					</button>
				</div>
			</form>
		</section>

		<!-- ── Food items ── -->
		<section class="section">
			<div class="section-header">
				<h2 class="section-title">Food Items ({data.category.items.length})</h2>
				<button
					type="button"
					class="btn-add"
					onclick={() => (addExpanded = !addExpanded)}
				>
					{addExpanded ? '− Cancel' : '+ Add Item'}
				</button>
			</div>

			<!-- Add item form -->
			{#if addExpanded}
				<div class="item-form item-form--add">
					<h3 class="item-form__title">New Item</h3>

					{#if addItemError}
						<p class="alert alert--error">{addItemError}</p>
					{/if}

					<form
						method="POST"
						action="?/addItem"
						use:enhance={() => {
							addSaving = true;
							return async ({ update }) => {
								addSaving = false;
								addExpanded = false;
								newName = '';
								newSlug = '';
								newDescription = '';
								newImageUrl = '';
								newOloUrl = '';
								newIsSpicy = false;
								newIsVegetarian = false;
								newHasGFO = false;
								newIsNew = false;
								newIsRaw = false;
								newSortOrder = items.length + 1;
								newIsVisible = true;
								await update({ reset: false });
							};
						}}
					>
						{@render itemFields({
							idPrefix: 'new',
							nameVal: newName, onName: (v: string) => (newName = v),
							slugVal: newSlug, onSlug: (v: string) => (newSlug = v),
							descriptionVal: newDescription, onDescription: (v: string) => (newDescription = v),
							imageUrlVal: newImageUrl, onImageUrl: (v: string) => (newImageUrl = v),
							oloUrlVal: newOloUrl, onOloUrl: (v: string) => (newOloUrl = v),
							sortOrderVal: newSortOrder, onSortOrder: (v: number) => (newSortOrder = v),
							isVisibleVal: newIsVisible, onIsVisible: (v: boolean) => (newIsVisible = v),
							isSpicyVal: newIsSpicy, onIsSpicy: (v: boolean) => (newIsSpicy = v),
							isVegetarianVal: newIsVegetarian, onIsVegetarian: (v: boolean) => (newIsVegetarian = v),
							hasGFOVal: newHasGFO, onHasGFO: (v: boolean) => (newHasGFO = v),
							isNewVal: newIsNew, onIsNew: (v: boolean) => (newIsNew = v),
							isRawVal: newIsRaw, onIsRaw: (v: boolean) => (newIsRaw = v),
						})}

						<div class="form-footer">
							<button type="submit" class="btn-save" disabled={addSaving}>
								{addSaving ? 'Adding…' : 'Add Item'}
							</button>
						</div>
					</form>
				</div>
			{/if}

			<!-- Existing items -->
			{#if items.length === 0 && !addExpanded}
				<p class="empty-state">No items yet. Use "Add Item" to create the first one.</p>
			{/if}

			<ul class="item-list">
				{#each items as item (item.id)}
					<li class="item-row">
						<div class="item-row__header">
							<div class="item-row__info">
								{#if item.imageUrl}
									<img src={item.imageUrl} alt={item.name} class="item-thumb" loading="lazy" />
								{:else}
									<div class="item-thumb item-thumb--placeholder"></div>
								{/if}
								<div class="item-row__meta">
									<span class="item-row__name">{item.name}</span>
									<span class="item-row__flags">
										{#if !item.isVisible}<span class="badge badge--hidden">Hidden</span>{/if}
										{#if item.isNew}<span class="badge badge--new">NEW</span>{/if}
										{#if item.isSpicy}<span class="badge badge--spicy">Spicy</span>{/if}
										{#if item.isVegetarian}<span class="badge badge--veg">Veg</span>{/if}
										{#if item.hasGlutenFreeOption}<span class="badge badge--gfo">GFO</span>{/if}
										{#if item.isRawItem}<span class="badge badge--raw">Raw*</span>{/if}
									</span>
								</div>
							</div>
							<div class="item-row__actions">
								<button
									type="button"
									class="btn-toggle-item"
									onclick={() => toggleItem(item.id)}
								>
									{item.expanded ? 'Close' : 'Edit'}
								</button>
								<form
									method="POST"
									action="?/deleteItem"
									use:enhance={() => {
										item.deleting = true;
										return async ({ update }) => {
											item.deleting = false;
											await update();
										};
									}}
								>
									<input type="hidden" name="itemId" value={item.id} />
									<button
										type="submit"
										class="btn-delete-item"
										disabled={item.deleting}
										onclick={(e) => {
											if (!confirm(`Delete "${item.name}"?`)) e.preventDefault();
										}}
									>
										{item.deleting ? '…' : 'Delete'}
									</button>
								</form>
							</div>
						</div>

						{#if item.expanded}
							<div class="item-form">
								{#if itemUpdateSuccess(item.id)}
									<p class="alert alert--success">Item saved.</p>
								{/if}
								{#if itemUpdateError(item.id)}
									<p class="alert alert--error">{itemUpdateError(item.id)}</p>
								{/if}

								<form
									method="POST"
									action="?/updateItem"
									use:enhance={() => {
										item.saving = true;
										return async ({ update }) => {
											item.saving = false;
											await update({ reset: false });
										};
									}}
								>
									<input type="hidden" name="itemId" value={item.id} />

									{@render itemFields({
										idPrefix: String(item.id),
										nameVal: item.name, onName: (v: string) => (item.name = v),
										slugVal: item.slug ?? '', onSlug: (v: string) => (item.slug = v || null),
										descriptionVal: item.description ?? '', onDescription: (v: string) => (item.description = v || null),
										imageUrlVal: item.imageUrl ?? '', onImageUrl: (v: string) => (item.imageUrl = v || null),
										oloUrlVal: item.oloUrl ?? '', onOloUrl: (v: string) => (item.oloUrl = v || null),
										sortOrderVal: item.sortOrder, onSortOrder: (v: number) => (item.sortOrder = v),
										isVisibleVal: item.isVisible, onIsVisible: (v: boolean) => (item.isVisible = v),
										isSpicyVal: item.isSpicy, onIsSpicy: (v: boolean) => (item.isSpicy = v),
										isVegetarianVal: item.isVegetarian, onIsVegetarian: (v: boolean) => (item.isVegetarian = v),
										hasGFOVal: item.hasGlutenFreeOption, onHasGFO: (v: boolean) => (item.hasGlutenFreeOption = v),
										isNewVal: item.isNew, onIsNew: (v: boolean) => (item.isNew = v),
										isRawVal: item.isRawItem, onIsRaw: (v: boolean) => (item.isRawItem = v),
									})}

									<div class="form-footer">
										<button type="submit" class="btn-save" disabled={item.saving}>
											{item.saving ? 'Saving…' : 'Save Item'}
										</button>
									</div>
								</form>
							</div>
						{/if}
					</li>
				{/each}
			</ul>
		</section>
	</main>
</div>

{#snippet itemFields(p: {
	idPrefix: string;
	nameVal: string; onName: (v: string) => void;
	slugVal: string; onSlug: (v: string) => void;
	descriptionVal: string; onDescription: (v: string) => void;
	imageUrlVal: string; onImageUrl: (v: string) => void;
	oloUrlVal: string; onOloUrl: (v: string) => void;
	sortOrderVal: number; onSortOrder: (v: number) => void;
	isVisibleVal: boolean; onIsVisible: (v: boolean) => void;
	isSpicyVal: boolean; onIsSpicy: (v: boolean) => void;
	isVegetarianVal: boolean; onIsVegetarian: (v: boolean) => void;
	hasGFOVal: boolean; onHasGFO: (v: boolean) => void;
	isNewVal: boolean; onIsNew: (v: boolean) => void;
	isRawVal: boolean; onIsRaw: (v: boolean) => void;
})}
	<div class="field-grid field-grid--item">
		<div class="field">
			<label for="name-{p.idPrefix}">
				Item Name <span class="required">*</span>
			</label>
			<input
				id="name-{p.idPrefix}"
				name="name"
				type="text"
				value={p.nameVal}
				oninput={(e) => p.onName((e.target as HTMLInputElement).value)}
				maxlength="300"
				required
			/>
		</div>

		<div class="field">
			<label for="slug-{p.idPrefix}">
				Slug
				<span class="field-hint">URL segment for detail page (optional)</span>
			</label>
			<input
				id="slug-{p.idPrefix}"
				name="slug"
				type="text"
				value={p.slugVal}
				oninput={(e) => p.onSlug((e.target as HTMLInputElement).value)}
				maxlength="200"
				placeholder="e.g. miso-lobster-dumplings"
			/>
		</div>

		<div class="field field--full">
			<label for="desc-{p.idPrefix}">
				Description
				<span class="field-hint">Short description shown on the menu page (optional, max 500 characters)</span>
			</label>
			<textarea
				id="desc-{p.idPrefix}"
				name="description"
				oninput={(e) => p.onDescription((e.target as HTMLTextAreaElement).value)}
				maxlength="500"
				rows="2"
			>{p.descriptionVal}</textarea>
		</div>

		<div class="field field--full">
			<label for="img-{p.idPrefix}">
				Image URL
				<span class="field-hint">Full URL to the item photo</span>
			</label>
			<input
				id="img-{p.idPrefix}"
				name="imageUrl"
				type="text"
				value={p.imageUrlVal}
				oninput={(e) => p.onImageUrl((e.target as HTMLInputElement).value)}
				maxlength="1000"
				placeholder="https://…"
			/>
		</div>

		<div class="field field--full">
			<label for="olo-{p.idPrefix}">
				Order Now URL
				<span class="field-hint">Leave blank to use the default Olo link</span>
			</label>
			<input
				id="olo-{p.idPrefix}"
				name="oloUrl"
				type="text"
				value={p.oloUrlVal}
				oninput={(e) => p.onOloUrl((e.target as HTMLInputElement).value)}
				maxlength="500"
				placeholder="https://pfchangsmenu.olo.com/"
			/>
		</div>

		<div class="field">
			<label for="order-{p.idPrefix}">Sort Order</label>
			<input
				id="order-{p.idPrefix}"
				name="sortOrder"
				type="number"
				value={p.sortOrderVal}
				oninput={(e) => p.onSortOrder(parseInt((e.target as HTMLInputElement).value, 10))}
				min="0"
				max="9999"
			/>
		</div>

		<div class="field field--flags">
			<span class="flags-label">Flags</span>
			<div class="flags-row">
				<label class="flag-check">
					<input type="checkbox" checked={p.isVisibleVal}
						onchange={(e) => p.onIsVisible((e.target as HTMLInputElement).checked)} />
					Visible
				</label>
				<label class="flag-check">
					<input type="checkbox" name="isNew" checked={p.isNewVal}
						onchange={(e) => p.onIsNew((e.target as HTMLInputElement).checked)} />
					New
				</label>
				<label class="flag-check">
					<input type="checkbox" name="isSpicy" checked={p.isSpicyVal}
						onchange={(e) => p.onIsSpicy((e.target as HTMLInputElement).checked)} />
					Spicy
				</label>
				<label class="flag-check">
					<input type="checkbox" name="isVegetarian" checked={p.isVegetarianVal}
						onchange={(e) => p.onIsVegetarian((e.target as HTMLInputElement).checked)} />
					Vegetarian
				</label>
				<label class="flag-check">
					<input type="checkbox" name="hasGlutenFreeOption" checked={p.hasGFOVal}
						onchange={(e) => p.onHasGFO((e.target as HTMLInputElement).checked)} />
					GFO
				</label>
				<label class="flag-check">
					<input type="checkbox" name="isRawItem" checked={p.isRawVal}
						onchange={(e) => p.onIsRaw((e.target as HTMLInputElement).checked)} />
					Raw*
				</label>
			</div>
			<!-- Visible is also submitted as a hidden field for the toggle pattern -->
			<input type="hidden" name="isVisible" value={String(p.isVisibleVal)} />
		</div>
	</div>
{/snippet}

<style>
	:global(body) {
		margin: 0;
		font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', sans-serif;
		background: #f4f4f5;
		color: #111;
	}

	.admin-shell { min-height: 100vh; }

	.back-sub {
		display: inline-block;
		font-size: 13px;
		color: #888;
		text-decoration: none;
		margin-bottom: 16px;
	}

	.back-sub:hover { color: #111; text-decoration: underline; }

	.admin-main {
		max-width: 860px;
		margin: 0 auto;
		padding: 40px 24px 80px;
		box-sizing: border-box;
	}

	/* ── Sections ── */
	.section {
		background: #fff;
		border: 1px solid #e4e4e7;
		border-radius: 10px;
		padding: 24px;
		margin-bottom: 24px;
	}

	.section-header {
		display: flex;
		align-items: center;
		justify-content: space-between;
		margin-bottom: 16px;
	}

	.section-title {
		font-size: 16px;
		font-weight: 700;
		color: #111;
		margin: 0 0 16px;
	}

	.section-header .section-title {
		margin: 0;
	}

	/* ── Alerts ── */
	.alert--success {
		background: #f0fdf4;
		border: 1px solid #86efac;
		color: #166534;
		padding: 10px 14px;
		border-radius: 6px;
		font-size: 14px;
		margin-bottom: 16px;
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

	/* ── Field grid ── */
	.field-grid {
		display: grid;
		grid-template-columns: 1fr 1fr;
		gap: 16px;
	}

	.field-grid--item {
		gap: 12px;
	}

	.field {
		display: flex;
		flex-direction: column;
		gap: 5px;
	}

	.field--full { grid-column: 1 / -1; }

	label {
		font-size: 13px;
		font-weight: 600;
		color: #374151;
		display: flex;
		flex-direction: column;
		gap: 2px;
	}

	.field-hint {
		font-size: 11px;
		font-weight: 400;
		color: #9ca3af;
	}

	.required { color: #dc2626; }

	input[type='text'],
	input[type='number'],
	textarea {
		font-size: 14px;
		padding: 8px 11px;
		border: 1px solid #d1d5db;
		border-radius: 6px;
		background: #fff;
		color: #111;
		width: 100%;
		box-sizing: border-box;
	}

	input:focus, textarea:focus {
		outline: none;
		border-color: #a6262f;
		box-shadow: 0 0 0 2px rgba(166, 38, 47, 0.15);
	}

	textarea { resize: vertical; font-family: inherit; }

	/* Toggle */
	.toggle-label {
		display: flex;
		align-items: center;
		gap: 10px;
		cursor: pointer;
		font-size: 14px;
		font-weight: 600;
		flex-direction: row;
	}

	.toggle-checkbox { display: none; }

	.toggle-track {
		position: relative;
		width: 40px;
		height: 22px;
		background: #d1d5db;
		border-radius: 11px;
		transition: background 0.2s;
		flex-shrink: 0;
	}

	.toggle-checkbox:checked + .toggle-track { background: #a6262f; }

	.toggle-thumb {
		position: absolute;
		top: 3px; left: 3px;
		width: 16px; height: 16px;
		background: #fff;
		border-radius: 50%;
		transition: transform 0.2s;
	}

	.toggle-checkbox:checked + .toggle-track .toggle-thumb {
		transform: translateX(18px);
	}

	/* Flags row */
	.field--flags { grid-column: 1 / -1; }

	.flags-label {
		font-size: 13px;
		font-weight: 600;
		color: #374151;
		margin-bottom: 6px;
		display: block;
	}

	.flags-row {
		display: flex;
		flex-wrap: wrap;
		gap: 12px;
	}

	.flag-check {
		display: flex;
		align-items: center;
		gap: 5px;
		font-size: 13px;
		font-weight: 500;
		cursor: pointer;
	}

	.flag-check input[type='checkbox'] {
		width: 15px;
		height: 15px;
		accent-color: #a6262f;
		cursor: pointer;
	}

	/* Form footer */
	.form-footer {
		display: flex;
		justify-content: flex-end;
		margin-top: 20px;
		padding-top: 16px;
		border-top: 1px solid #e4e4e7;
	}

	.btn-save {
		font-size: 14px;
		font-weight: 600;
		background: #a6262f;
		color: #fff;
		border: none;
		border-radius: 20px;
		padding: 9px 22px;
		cursor: pointer;
		transition: background 0.15s;
	}

	.btn-save:hover:not(:disabled) { background: #8b1e26; }
	.btn-save:disabled { opacity: 0.6; cursor: not-allowed; }

	/* Add item button */
	.btn-add {
		font-size: 13px;
		font-weight: 600;
		background: #a6262f;
		color: #fff;
		border: none;
		border-radius: 18px;
		padding: 7px 16px;
		cursor: pointer;
	}

	.btn-add:hover { background: #8b1e26; }

	/* Item list */
	.empty-state {
		text-align: center;
		color: #888;
		padding: 32px 0;
		font-size: 14px;
	}

	.item-list {
		list-style: none;
		margin: 0;
		padding: 0;
		display: flex;
		flex-direction: column;
		gap: 8px;
	}

	.item-row {
		border: 1px solid #e4e4e7;
		border-radius: 8px;
		overflow: hidden;
	}

	.item-row__header {
		display: flex;
		align-items: center;
		justify-content: space-between;
		gap: 12px;
		padding: 10px 14px;
		background: #fafafa;
	}

	.item-row__info {
		display: flex;
		align-items: center;
		gap: 10px;
		min-width: 0;
	}

	.item-thumb {
		width: 52px;
		height: 35px;
		object-fit: cover;
		border-radius: 4px;
		flex-shrink: 0;
	}

	.item-thumb--placeholder {
		background: #e4e4e7;
	}

	.item-row__meta {
		display: flex;
		flex-direction: column;
		gap: 3px;
		min-width: 0;
	}

	.item-row__name {
		font-size: 14px;
		font-weight: 600;
		white-space: nowrap;
		overflow: hidden;
		text-overflow: ellipsis;
	}

	.item-row__flags {
		display: flex;
		flex-wrap: wrap;
		gap: 4px;
	}

	.badge {
		font-size: 10px;
		font-weight: 700;
		padding: 1px 6px;
		border-radius: 8px;
	}

	.badge--hidden { background: #fef3c7; color: #92400e; }
	.badge--new { background: #fee2e2; color: #991b1b; }
	.badge--spicy { background: #fef3c7; color: #b45309; }
	.badge--veg { background: #d1fae5; color: #065f46; }
	.badge--gfo { background: #e0e7ff; color: #3730a3; }
	.badge--raw { background: #f3f4f6; color: #374151; }

	.item-row__actions {
		display: flex;
		align-items: center;
		gap: 6px;
		flex-shrink: 0;
	}

	.btn-toggle-item {
		font-size: 13px;
		font-weight: 600;
		color: #a6262f;
		background: none;
		border: 1.5px solid #a6262f;
		border-radius: 16px;
		padding: 5px 12px;
		cursor: pointer;
	}

	.btn-toggle-item:hover { background: #a6262f; color: #fff; }

	.btn-delete-item {
		font-size: 12px;
		font-weight: 600;
		color: #dc2626;
		background: none;
		border: 1.5px solid #dc2626;
		border-radius: 16px;
		padding: 5px 10px;
		cursor: pointer;
	}

	.btn-delete-item:hover:not(:disabled) { background: #dc2626; color: #fff; }
	.btn-delete-item:disabled { opacity: 0.5; cursor: not-allowed; }

	/* Item form (inline) */
	.item-form {
		padding: 16px;
		border-top: 1px solid #e4e4e7;
		background: #fff;
	}

	.item-form--add {
		border: 1px solid #d1d5db;
		border-radius: 8px;
		margin-bottom: 12px;
	}

	.item-form__title {
		font-size: 14px;
		font-weight: 700;
		margin: 0 0 14px;
	}

	@media (max-width: 600px) {
		.field-grid { grid-template-columns: 1fr; }
		.field--full { grid-column: 1; }
		.field--flags { grid-column: 1; }
	}
</style>
