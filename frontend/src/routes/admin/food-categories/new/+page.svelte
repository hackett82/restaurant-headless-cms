<script lang="ts">
	import { enhance } from '$app/forms';
	import PageMeta from '$lib/components/ui/PageMeta.svelte';
	import AdminPageHead from '$lib/components/admin/AdminPageHead.svelte';

	let { form }: { form: any } = $props();

	let name = $state((form?.name as string) ?? '');
	let slug = $state((form?.slug as string) ?? '');
	let description = $state((form?.description as string) ?? '');
	let isVisible = $state(form?.isVisible !== false);
	let sortOrder = $state((form?.sortOrder as number) ?? 0);
	let saving = $state(false);
	let slugTouched = $state(false);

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
		if (name && !slugTouched) {
			slug = deriveSlug(name);
		}
	});
</script>

<PageMeta title="New Food Category — Admin" noindex={true} />

<div class="admin-shell">
	<main class="admin-main">
		<AdminPageHead title="New Food Category" />
			<a href="/admin/food-categories" class="back-sub">← Food Categories</a>

		{#if form?.error}
			<p class="alert alert--error">{form.error}</p>
		{/if}

		<form
			method="POST"
			action="?/create"
			use:enhance={() => {
				saving = true;
				return async ({ update }) => {
					saving = false;
					await update({ reset: false });
				};
			}}
		>
			<div class="field-grid">
				<div class="field">
					<label for="name">
						Category Name
						<span class="field-hint">e.g. "Flavor in Bloom" — the word "Menu" is added automatically</span>
					</label>
					<input
						id="name"
						name="name"
						type="text"
						bind:value={name}
						placeholder="e.g. Flavor in Bloom"
						maxlength="300"
						required
					/>
				</div>

				<div class="field">
					<label for="slug">
						URL Slug
						<span class="field-hint">URL: /menu/{slug || '…'} — auto-derived; edit to override</span>
					</label>
					<input
						id="slug"
						name="slug"
						type="text"
						bind:value={slug}
						oninput={() => (slugTouched = true)}
						placeholder="e.g. flavor-in-bloom-menu"
						maxlength="200"
						pattern="[a-z0-9-]+"
						title="Lowercase letters, numbers, and hyphens only"
						required
					/>
				</div>

				<div class="field field--full">
					<label for="description">
						Page Description
						<span class="field-hint">Shown below the heading on the public menu page</span>
					</label>
					<textarea
						id="description"
						name="description"
						bind:value={description}
						placeholder="e.g. Celebrate the season with P.F. Chang's…"
						maxlength="1000"
						rows="3"
					></textarea>
				</div>

				<div class="field">
					<label for="sortOrder">
						Sort Order
						<span class="field-hint">Lower numbers appear first in dropdowns</span>
					</label>
					<input
						id="sortOrder"
						name="sortOrder"
						type="number"
						bind:value={sortOrder}
						min="0"
						max="9999"
					/>
				</div>

				<div class="field">
					<label class="toggle-label">
						<input
							type="checkbox"
							class="toggle-checkbox"
							bind:checked={isVisible}
						/>
						<span class="toggle-track">
							<span class="toggle-thumb"></span>
						</span>
						<span class="toggle-text">{isVisible ? 'Visible' : 'Hidden'}</span>
					</label>
					<input type="hidden" name="isVisible" value={String(isVisible)} />
					<span class="field-hint">Hidden categories are not accessible at their /menu URL</span>
				</div>
			</div>

			<div class="form-footer">
				<a href="/admin/food-categories" class="btn-cancel">Cancel</a>
				<button type="submit" class="btn-save" disabled={saving}>
					{saving ? 'Creating…' : 'Create Category'}
				</button>
			</div>
		</form>
	</main>
</div>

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
		max-width: 760px;
		margin: 0 auto;
		padding: 40px 24px 80px;
		box-sizing: border-box;
	}

	.alert--error {
		background: #fef2f2;
		border: 1px solid #fca5a5;
		color: #991b1b;
		padding: 10px 14px;
		border-radius: 6px;
		font-size: 14px;
		margin-bottom: 20px;
	}

	.field-grid {
		display: grid;
		grid-template-columns: 1fr 1fr;
		gap: 20px;
	}

	.field {
		display: flex;
		flex-direction: column;
		gap: 6px;
	}

	.field--full {
		grid-column: 1 / -1;
	}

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

	input[type='text'],
	input[type='number'],
	textarea {
		font-size: 14px;
		padding: 9px 12px;
		border: 1px solid #d1d5db;
		border-radius: 6px;
		background: #fff;
		color: #111;
		width: 100%;
		box-sizing: border-box;
	}

	input:focus,
	textarea:focus {
		outline: none;
		border-color: #a6262f;
		box-shadow: 0 0 0 2px rgba(166, 38, 47, 0.15);
	}

	textarea {
		resize: vertical;
		font-family: inherit;
	}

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

	.toggle-checkbox:checked + .toggle-track {
		background: #a6262f;
	}

	.toggle-thumb {
		position: absolute;
		top: 3px;
		left: 3px;
		width: 16px;
		height: 16px;
		background: #fff;
		border-radius: 50%;
		transition: transform 0.2s;
	}

	.toggle-checkbox:checked + .toggle-track .toggle-thumb {
		transform: translateX(18px);
	}

	/* Footer */
	.form-footer {
		display: flex;
		justify-content: flex-end;
		align-items: center;
		gap: 12px;
		margin-top: 32px;
		padding-top: 20px;
		border-top: 1px solid #e4e4e7;
	}

	.btn-cancel {
		font-size: 14px;
		font-weight: 600;
		color: #6b7280;
		text-decoration: none;
		padding: 9px 18px;
		border: 1.5px solid #d1d5db;
		border-radius: 20px;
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

	.btn-save:hover:not(:disabled) {
		background: #8b1e26;
	}

	.btn-save:disabled {
		opacity: 0.6;
		cursor: not-allowed;
	}

	@media (max-width: 600px) {
		.field-grid { grid-template-columns: 1fr; }
	}
</style>
