<script lang="ts">
	import { untrack } from 'svelte';
	import { enhance } from '$app/forms';
	import PageMeta from '$lib/components/ui/PageMeta.svelte';
	import type { PageData } from './+page.server';

	interface Props {
		data: PageData;
		form: { success?: boolean; error?: string } | null;
	}

	let { data, form }: Props = $props();

	// Capture initial values; inputs are independently editable
	let heroHeadline = $state(untrack(() => data.page.heroHeadline ?? ''));
	let heroSubheading = $state(untrack(() => data.page.heroSubheading ?? ''));
	let heroCTAPrimaryText = $state(untrack(() => data.page.heroCTAPrimaryText ?? ''));
	let heroCTAPrimaryUrl = $state(untrack(() => data.page.heroCTAPrimaryUrl ?? ''));
	let heroCTASecondaryText = $state(untrack(() => data.page.heroCTASecondaryText ?? ''));
	let heroCTASecondaryUrl = $state(untrack(() => data.page.heroCTASecondaryUrl ?? ''));
</script>

<PageMeta title="Edit Home Page — P.F. Chang's Admin" noindex={true} />

<div class="admin-shell">
	<header class="admin-header">
		<a href="/admin" class="back-link">&larr; Dashboard</a>
		<span class="admin-title">CMS — Home Page</span>
		<a href="http://localhost:5173" target="_blank" rel="noopener" class="view-site-link">
			View Homepage ↗
		</a>
	</header>

	<main class="admin-main">
		<h1 class="page-heading">Hero Editor</h1>
		<p class="page-sub">
			These fields control the text overlay on the hero video slide. Changes go live immediately
			after saving.
		</p>

		{#if form?.success}
			<div class="alert alert--success" role="status">
				Saved successfully. <a href="http://localhost:5173" target="_blank" rel="noopener"
					>View homepage ↗</a
				>
			</div>
		{/if}

		{#if form?.error}
			<div class="alert alert--error" role="alert">{form.error}</div>
		{/if}

		<form method="POST" action="?/save" use:enhance class="editor-form">
			<div class="field">
				<label for="heroHeadline">Hero Headline</label>
				<input
					id="heroHeadline"
					name="heroHeadline"
					type="text"
					bind:value={heroHeadline}
					placeholder="e.g. Handcrafted Food. Handcrafted Experiences."
				/>
			</div>

			<div class="field">
				<label for="heroSubheading">Hero Subheading</label>
				<input
					id="heroSubheading"
					name="heroSubheading"
					type="text"
					bind:value={heroSubheading}
					placeholder="e.g. Bold Asian flavors, wok-fired classics, and legendary dishes."
				/>
			</div>

			<div class="field-group">
				<div class="field">
					<label for="heroCTAPrimaryText">Primary CTA — Button Text</label>
					<input
						id="heroCTAPrimaryText"
						name="heroCTAPrimaryText"
						type="text"
						bind:value={heroCTAPrimaryText}
						placeholder="e.g. Make a Reservation"
					/>
				</div>
				<div class="field">
					<label for="heroCTAPrimaryUrl">Primary CTA — URL</label>
					<input
						id="heroCTAPrimaryUrl"
						name="heroCTAPrimaryUrl"
						type="text"
						bind:value={heroCTAPrimaryUrl}
						placeholder="e.g. /reservations"
					/>
				</div>
			</div>

			<div class="field-group">
				<div class="field">
					<label for="heroCTASecondaryText">Secondary CTA — Button Text <span class="optional">(optional)</span></label>
					<input
						id="heroCTASecondaryText"
						name="heroCTASecondaryText"
						type="text"
						bind:value={heroCTASecondaryText}
						placeholder="e.g. Order Now"
					/>
				</div>
				<div class="field">
					<label for="heroCTASecondaryUrl">Secondary CTA — URL <span class="optional">(optional)</span></label>
					<input
						id="heroCTASecondaryUrl"
						name="heroCTASecondaryUrl"
						type="text"
						bind:value={heroCTASecondaryUrl}
						placeholder="e.g. https://order.pfchangs.com/"
					/>
				</div>
			</div>

			<div class="form-actions">
				<button type="submit" class="btn-save">Save</button>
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

	.admin-shell {
		min-height: 100vh;
		display: flex;
		flex-direction: column;
	}

	.admin-header {
		display: flex;
		align-items: center;
		gap: 16px;
		background: #111;
		color: #fff;
		padding: 0 24px;
		height: 56px;
	}

	.back-link {
		font-size: 14px;
		color: #aaa;
		text-decoration: none;
	}

	.back-link:hover {
		color: #fff;
	}

	.admin-title {
		font-size: 15px;
		font-weight: 600;
		flex: 1;
	}

	.view-site-link {
		font-size: 13px;
		color: #aaa;
		text-decoration: none;
	}

	.view-site-link:hover {
		color: #fff;
	}

	.admin-main {
		max-width: 760px;
		margin: 0 auto;
		padding: 40px 24px 80px;
		width: 100%;
		box-sizing: border-box;
	}

	.page-heading {
		font-size: 24px;
		font-weight: 700;
		margin: 0 0 6px;
	}

	.page-sub {
		font-size: 14px;
		color: #666;
		margin: 0 0 28px;
	}

	.alert {
		padding: 12px 16px;
		border-radius: 6px;
		font-size: 14px;
		margin-bottom: 24px;
	}

	.alert a {
		color: inherit;
		font-weight: 600;
		margin-left: 4px;
	}

	.alert--success {
		background: #dcfce7;
		border: 1px solid #86efac;
		color: #166534;
	}

	.alert--error {
		background: #fee2e2;
		border: 1px solid #fca5a5;
		color: #991b1b;
	}

	.editor-form {
		background: #fff;
		border: 1px solid #e4e4e7;
		border-radius: 10px;
		padding: 28px 28px 32px;
		display: flex;
		flex-direction: column;
		gap: 20px;
	}

	.field {
		display: flex;
		flex-direction: column;
		gap: 6px;
		flex: 1;
	}

	.field-group {
		display: grid;
		grid-template-columns: 1fr 1fr;
		gap: 16px;
	}

	label {
		font-size: 13px;
		font-weight: 600;
		color: #333;
	}

	.optional {
		font-weight: 400;
		color: #999;
	}

	input[type='text'] {
		border: 1px solid #d1d5db;
		border-radius: 6px;
		padding: 9px 12px;
		font-size: 14px;
		font-family: inherit;
		background: #fafafa;
		transition: border-color 0.15s;
	}

	input[type='text']:focus {
		outline: none;
		border-color: #a6262f;
		background: #fff;
	}

	.form-actions {
		padding-top: 4px;
	}

	.btn-save {
		background: #a6262f;
		color: #fff;
		border: none;
		border-radius: 24px;
		padding: 11px 32px;
		font-size: 15px;
		font-weight: 600;
		cursor: pointer;
		transition: opacity 0.15s;
	}

	.btn-save:hover {
		opacity: 0.88;
	}

	@media (max-width: 600px) {
		.field-group {
			grid-template-columns: 1fr;
		}
	}
</style>
