<script lang="ts">
	import { enhance } from '$app/forms';
	import { untrack } from 'svelte';
	import { invalidateAll } from '$app/navigation';
	import PageMeta from '$lib/components/ui/PageMeta.svelte';
	import AdminPageHead from '$lib/components/admin/AdminPageHead.svelte';
	import type { PageData } from './$types';

	let { data, form }: { data: PageData; form: any } = $props();

	// ── Settings state (visibility + image position) ──────────────────────────
	type SettingsState = { isEnabled: boolean; imagePosition: string; saving: boolean };
	const settings: SettingsState = $state(
		untrack(() => ({
			isEnabled:     data.section.isEnabled,
			imagePosition: data.section.imagePosition || 'above',
			saving: false
		}))
	);

	// ── Section header state ──────────────────────────────────────────────────
	type SectionState = { title: string; subheadLine1: string; subheadLine2: string; saving: boolean };
	const section: SectionState = $state(
		untrack(() => ({
			title:        data.section.title,
			subheadLine1: data.section.subheadLine1,
			subheadLine2: data.section.subheadLine2,
			saving: false
		}))
	);

	// ── Item state ────────────────────────────────────────────────────────────
	type ItemState = {
		isEnabled: boolean;
		name: string;
		imageUrl: string;
		orderNowUrl: string;
		seeDetailsUrl: string;
		saving: boolean;
	};

	const items: ItemState[] = $state(
		untrack(() =>
			data.items.map((i) => ({
				isEnabled:    i.isEnabled,
				name:         i.name        ?? '',
				imageUrl:     i.imageUrl    ?? '',
				orderNowUrl:  i.orderNowUrl  ?? '',
				seeDetailsUrl: i.seeDetailsUrl ?? '',
				saving: false
			}))
		)
	);

	let activeTab = $state(0);
	let addingItem = $state(false);
	let deletingItemId = $state<number | null>(null);

	const canAddItem    = $derived(data.items.length < 15);
	const canDeleteItem = $derived(data.items.length > 3);
</script>

<PageMeta title="Home - LTO Section — Admin" noindex={true} />

<div class="admin-shell">
	<main class="admin-main">
		<AdminPageHead title="Home - LTO Section" />
		<p class="page-sub">
			Manage the Flavor in Bloom LTO section on the homepage — display settings, section header,
			and individual food items.
		</p>

		<!-- ── Display Settings Card ─────────────────────────────────────────── -->
		<section class="admin-card">
			<h2 class="admin-card__title">Display Settings</h2>
			<p class="card-desc">Controls overall LTO section behaviour on the homepage.</p>

			<form
				method="POST"
				action="?/saveSettings"
				use:enhance={() => {
					settings.saving = true;
					return async ({ update }) => {
						settings.saving = false;
						await update({ reset: false });
					};
				}}
			>
				<!-- Passthrough hidden inputs so the PUT payload is always complete -->
				<input type="hidden" name="title"        value={section.title} />
				<input type="hidden" name="subheadLine1" value={section.subheadLine1} />
				<input type="hidden" name="subheadLine2" value={section.subheadLine2} />

				<!-- Section Visibility -->
				<div class="settings-row">
					<div class="settings-info">
						<span class="settings-label">Section Visibility</span>
						<span class="settings-hint">When off, the entire LTO section is hidden from the homepage.</span>
					</div>
					<label class="toggle-label">
						<input
							type="checkbox"
							class="toggle-checkbox"
							name="isEnabled"
							value="true"
							bind:checked={settings.isEnabled}
							aria-label="Enable LTO section"
						/>
						<span class="toggle-track"><span class="toggle-thumb"></span></span>
						<span class="toggle-text">{settings.isEnabled ? 'Visible' : 'Hidden'}</span>
					</label>
					<!-- When unchecked the checkbox is absent; this hidden input sends "false" -->
					{#if !settings.isEnabled}
						<input type="hidden" name="isEnabled" value="false" />
					{/if}
				</div>

				<div class="divider"></div>

				<!-- Image Position -->
				<div class="settings-row settings-row--stack">
					<div class="settings-info">
						<span class="settings-label">Dish Image Position</span>
						<span class="settings-hint">Choose where the photo appears on each food card.</span>
					</div>
					<div class="radio-group">
						<label class="radio-option">
							<input
								type="radio"
								name="imagePosition"
								value="above"
								bind:group={settings.imagePosition}
							/>
							<span class="radio-label">Above buttons</span>
						</label>
						<label class="radio-option">
							<input
								type="radio"
								name="imagePosition"
								value="below"
								bind:group={settings.imagePosition}
							/>
							<span class="radio-label">Below buttons</span>
						</label>
					</div>
				</div>

				{#if form?.settingsSaved}
					<p class="alert alert--success">Display settings saved.</p>
				{/if}
				{#if form?.settingsError}
					<p class="alert alert--error">{form.settingsError}</p>
				{/if}

				<div class="form-footer">
					<button type="submit" class="btn-save" disabled={settings.saving}>
						{settings.saving ? 'Saving…' : 'Save Settings'}
					</button>
				</div>
			</form>
		</section>

		<!-- ── Section Header Card ───────────────────────────────────────────── -->
		<section class="admin-card" style="margin-top:24px">
			<h2 class="admin-card__title">Section Header</h2>

			<form
				method="POST"
				action="?/saveSection"
				use:enhance={() => {
					section.saving = true;
					return async ({ update }) => {
						section.saving = false;
						await update({ reset: false });
					};
				}}
			>
				<!-- Passthrough hidden inputs so the PUT payload is always complete -->
				<input type="hidden" name="isEnabled"     value={String(settings.isEnabled)} />
				<input type="hidden" name="imagePosition" value={settings.imagePosition} />

				<div class="field-grid">
					<div class="field field--full">
						<label for="lto-title">Section Title</label>
						<input
							id="lto-title"
							name="title"
							type="text"
							bind:value={section.title}
							placeholder="e.g. Flavor in Bloom Menu"
							maxlength="300"
						/>
					</div>

					<div class="field field--full">
						<label for="lto-sub1">
							Subhead — Line 1
							<span class="field-hint">First sentence displayed below the red rule</span>
						</label>
						<textarea
							id="lto-sub1"
							name="subheadLine1"
							rows="2"
							bind:value={section.subheadLine1}
							placeholder="e.g. Celebrate the season with P.F. Chang's…"
							maxlength="500"
						></textarea>
					</div>

					<div class="field field--full">
						<label for="lto-sub2">
							Subhead — Line 2
							<span class="field-hint">Second sentence shown after the line break</span>
						</label>
						<textarea
							id="lto-sub2"
							name="subheadLine2"
							rows="2"
							bind:value={section.subheadLine2}
							placeholder="e.g. Fresh, vibrant flavors…"
							maxlength="500"
						></textarea>
					</div>
				</div>

				{#if form?.sectionSaved}
					<p class="alert alert--success">Section header saved.</p>
				{/if}
				{#if form?.sectionError}
					<p class="alert alert--error">{form.sectionError}</p>
				{/if}

				<div class="form-footer">
					<button type="submit" class="btn-save" disabled={section.saving}>
						{section.saving ? 'Saving…' : 'Save Section Header'}
					</button>
				</div>
			</form>
		</section>

		<!-- ── Item Tabs ─────────────────────────────────────────────────────── -->
		<section class="admin-card" style="margin-top:24px">
			<div class="items-header">
				<div>
					<h2 class="admin-card__title" style="margin-bottom:4px">Food Items</h2>
					<p class="page-sub" style="margin:0">
						{data.items.length} of 15 items &mdash; min 3, max 15
					</p>
				</div>
				<form
					method="POST"
					action="?/addItem"
					use:enhance={() => {
						addingItem = true;
						return async ({ update }) => {
							addingItem = false;
							await update({ reset: false });
							await invalidateAll();
							activeTab = data.items.length - 1;
						};
					}}
				>
					<button type="submit" class="btn-add" disabled={!canAddItem || addingItem}>
						{addingItem ? 'Adding…' : '+ Add Item'}
					</button>
				</form>
			</div>

			{#if form?.addError}
				<p class="alert alert--error">{form.addError}</p>
			{/if}

			<div class="tab-bar" role="tablist">
				{#each data.items as itemData, i}
					<button
						class="tab"
						class:tab--active={activeTab === i}
						role="tab"
						aria-selected={activeTab === i}
						aria-controls="lto-panel-{i}"
						onclick={() => (activeTab = i)}
					>
						<span
							class="tab-indicator"
							class:tab-indicator--on={items[i]?.isEnabled}
							title={items[i]?.isEnabled ? 'Enabled' : 'Disabled'}
						></span>
						Item {itemData.sortOrder}
					</button>
				{/each}
			</div>

			{#each data.items as itemData, i}
				{@const item = items[i]}
				{@const savedThis = form?.savedItemId === itemData.id && form?.success}
				{@const errorThis = form?.itemId === itemData.id && form?.error}

				<div
					id="lto-panel-{i}"
					class="tab-panel"
					class:tab-panel--hidden={activeTab !== i}
					role="tabpanel"
				>
					<div class="panel-header">
						<div class="panel-header__left">
							<h3 class="panel-title">Item {itemData.sortOrder}</h3>
							{#if !item?.isEnabled}
								<span class="panel-disabled-badge">Hidden from site</span>
							{/if}
						</div>
						<div class="panel-header__right">
							<label class="toggle-label">
								<input
									type="checkbox"
									class="toggle-checkbox"
									bind:checked={item.isEnabled}
									aria-label="Enable item {itemData.sortOrder}"
								/>
								<span class="toggle-track"><span class="toggle-thumb"></span></span>
								<span class="toggle-text">{item.isEnabled ? 'Enabled' : 'Disabled'}</span>
							</label>

							<form
								method="POST"
								action="?/deleteItem"
								use:enhance={() => {
									deletingItemId = itemData.id;
									return async ({ update }) => {
										deletingItemId = null;
										await update({ reset: false });
										await invalidateAll();
										if (activeTab >= data.items.length - 1) activeTab = Math.max(0, data.items.length - 2);
									};
								}}
							>
								<input type="hidden" name="id" value={itemData.id} />
								<button
									type="submit"
									class="btn-delete"
									disabled={!canDeleteItem || deletingItemId === itemData.id}
									title={canDeleteItem ? 'Remove this item' : 'Cannot remove — minimum 3 items'}
								>
									{deletingItemId === itemData.id ? 'Removing…' : 'Remove'}
								</button>
							</form>
						</div>
					</div>

					{#if form?.deleteError && deletingItemId === itemData.id}
						<p class="alert alert--error">{form.deleteError}</p>
					{/if}

					<form
						method="POST"
						action="?/saveItem"
						use:enhance={() => {
							item.saving = true;
							return async ({ update }) => {
								item.saving = false;
								await update({ reset: false });
							};
						}}
					>
						<input type="hidden" name="id" value={itemData.id} />
						<input type="hidden" name="isEnabled" value={String(item.isEnabled)} />

						<div class="field-grid">
							<div class="field field--full">
								<label for="name-{i}">Item Name</label>
								<input
									id="name-{i}"
									name="name"
									type="text"
									bind:value={item.name}
									placeholder="e.g. Miso Lobster Dumplings"
									maxlength="300"
								/>
							</div>

							<div class="field field--full">
								<label for="img-{i}">
									Image URL
									<span class="field-hint">Path or full URL to the dish photo (270 × 180px)</span>
								</label>
								<input
									id="img-{i}"
									name="imageUrl"
									type="text"
									bind:value={item.imageUrl}
									placeholder="/images/live/my-dish.jpg"
									maxlength="1000"
								/>
							</div>

							<div class="field">
								<label for="order-{i}">
									Order Now URL
									<span class="field-hint">Destination for the Order Now button</span>
								</label>
								<input
									id="order-{i}"
									name="orderNowUrl"
									type="text"
									bind:value={item.orderNowUrl}
									placeholder="https://order.pfchangs.com/"
									maxlength="500"
								/>
							</div>

							<div class="field">
								<label for="details-{i}">
									See Details URL
									<span class="field-hint">Destination for the See Details button</span>
								</label>
								<input
									id="details-{i}"
									name="seeDetailsUrl"
									type="text"
									bind:value={item.seeDetailsUrl}
									placeholder="/menu"
									maxlength="500"
								/>
							</div>
						</div>

						{#if savedThis}
							<p class="alert alert--success">Item {itemData.sortOrder} saved.</p>
						{/if}
						{#if errorThis}
							<p class="alert alert--error">{form.error}</p>
						{/if}

						<div class="form-footer">
							<button type="submit" class="btn-save" disabled={item.saving}>
								{item.saving ? 'Saving…' : 'Save Item'}
							</button>
						</div>
					</form>
				</div>
			{/each}
		</section>
	</main>
</div>

<style>
	:global(body) {
		font-family: 'Proxima Nova', Arial, sans-serif;
		background: #f4f4f5;
		color: #111;
	}

	.admin-shell {
		min-height: 100vh;
		padding: 40px 24px 80px;
	}

	.admin-main {
		max-width: 760px;
		margin: 0 auto;
	}

	.admin-card {
		background: #fff;
		border: 1px solid #e5e5e5;
		border-radius: 6px;
		padding: 28px 32px;
	}

	.admin-card__title {
		font-size: 18px;
		font-weight: 700;
		margin: 0 0 8px;
		color: #111;
	}

	.card-desc {
		font-size: 13px;
		color: #666;
		margin: 0 0 20px;
	}

	/* ── Settings rows ── */
	.settings-row {
		display: flex;
		align-items: center;
		justify-content: space-between;
		gap: 16px;
		padding: 16px 0;
	}

	.settings-row--stack {
		align-items: flex-start;
	}

	.settings-info {
		display: flex;
		flex-direction: column;
		gap: 3px;
	}

	.settings-label {
		font-size: 15px;
		font-weight: 700;
		color: #111;
	}

	.settings-hint {
		font-size: 13px;
		color: #888;
	}

	.divider {
		height: 1px;
		background: #e5e5e5;
	}

	/* ── Radio group ── */
	.radio-group {
		display: flex;
		flex-direction: column;
		gap: 10px;
		flex-shrink: 0;
	}

	.radio-option {
		display: flex;
		align-items: center;
		gap: 8px;
		cursor: pointer;
	}

	.radio-label {
		font-size: 14px;
		font-weight: 600;
		color: #333;
	}

	/* ── Items header ── */
	.items-header {
		display: flex;
		align-items: flex-start;
		justify-content: space-between;
		gap: 16px;
		margin-bottom: 20px;
	}

	.btn-add {
		background: #111;
		color: #fff;
		border: none;
		border-radius: 4px;
		padding: 8px 18px;
		font-size: 14px;
		font-weight: 700;
		cursor: pointer;
		white-space: nowrap;
		flex-shrink: 0;
	}

	.btn-add:disabled { opacity: 0.45; cursor: default; }
	.btn-add:hover:not(:disabled) { background: #333; }

	.btn-delete {
		background: transparent;
		color: #a6262f;
		border: 1.5px solid #a6262f;
		border-radius: 4px;
		padding: 5px 12px;
		font-size: 13px;
		font-weight: 700;
		cursor: pointer;
		white-space: nowrap;
	}

	.btn-delete:disabled { opacity: 0.4; cursor: default; }
	.btn-delete:hover:not(:disabled) { background: #a6262f; color: #fff; }

	.field-grid {
		display: grid;
		grid-template-columns: 1fr 1fr;
		gap: 20px;
	}

	.field { display: flex; flex-direction: column; gap: 6px; }
	.field--full { grid-column: 1 / -1; }

	.field label {
		font-size: 13px;
		font-weight: 600;
		color: #333;
	}

	.field-hint {
		display: block;
		font-size: 11px;
		font-weight: 400;
		color: #888;
		margin-top: 2px;
	}

	.field input,
	.field textarea,
	.field select {
		border: 1px solid #d1d5db;
		border-radius: 4px;
		padding: 8px 10px;
		font-size: 14px;
		font-family: inherit;
		color: #111;
		background: #fafafa;
		width: 100%;
		box-sizing: border-box;
	}

	.field textarea { resize: vertical; }

	/* tabs */
	.tab-bar {
		display: flex;
		flex-wrap: wrap;
		gap: 4px;
		border-bottom: 2px solid #e5e5e5;
		margin-bottom: 24px;
	}

	.tab {
		display: flex;
		align-items: center;
		gap: 6px;
		padding: 8px 16px;
		border: none;
		background: transparent;
		font-size: 14px;
		font-weight: 600;
		color: #555;
		cursor: pointer;
		border-bottom: 3px solid transparent;
		margin-bottom: -2px;
	}

	.tab--active { color: var(--pfc-red); border-bottom-color: var(--pfc-red); }

	.tab-indicator {
		width: 8px; height: 8px;
		border-radius: 50%;
		background: #ccc;
		flex-shrink: 0;
	}

	.tab-indicator--on { background: #22c55e; }

	.tab-panel--hidden { display: none; }

	/* panel header */
	.panel-header {
		display: flex;
		align-items: center;
		justify-content: space-between;
		margin-bottom: 20px;
		gap: 12px;
		flex-wrap: wrap;
	}

	.panel-header__left { display: flex; align-items: center; gap: 12px; }
	.panel-header__right { display: flex; align-items: center; gap: 12px; flex-wrap: wrap; }
	.panel-title { font-size: 16px; font-weight: 700; margin: 0; }

	.panel-disabled-badge {
		font-size: 11px;
		font-weight: 600;
		color: #888;
		background: #f3f4f6;
		border: 1px solid #e5e5e5;
		border-radius: 12px;
		padding: 2px 10px;
	}

	/* toggle */
	.toggle-label { display: flex; align-items: center; gap: 8px; cursor: pointer; }
	.toggle-checkbox { display: none; }

	.toggle-track {
		width: 40px; height: 22px;
		background: #d1d5db;
		border-radius: 11px;
		position: relative;
		transition: background 0.2s;
	}

	.toggle-checkbox:checked ~ .toggle-track { background: #22c55e; }

	.toggle-thumb {
		position: absolute;
		top: 3px; left: 3px;
		width: 16px; height: 16px;
		background: #fff;
		border-radius: 50%;
		transition: left 0.2s;
	}

	.toggle-checkbox:checked ~ .toggle-track .toggle-thumb { left: 21px; }
	.toggle-text { font-size: 13px; font-weight: 600; color: #555; }

	/* alerts */
	.alert { padding: 10px 14px; border-radius: 4px; font-size: 14px; margin-top: 16px; }
	.alert--success { background: #f0fdf4; color: #166534; border: 1px solid #bbf7d0; }
	.alert--error   { background: #fef2f2; color: #991b1b; border: 1px solid #fecaca; }

	/* form footer */
	.form-footer { margin-top: 20px; display: flex; justify-content: flex-end; }

	.btn-save {
		background: var(--pfc-red);
		color: #fff;
		border: none;
		border-radius: 4px;
		padding: 10px 24px;
		font-size: 14px;
		font-weight: 700;
		cursor: pointer;
	}

	.btn-save:disabled { opacity: 0.6; cursor: default; }
	.btn-save:hover:not(:disabled) { background: #8a1e26; }

	.page-sub { color: #666; font-size: 14px; margin-bottom: 24px; }
</style>
