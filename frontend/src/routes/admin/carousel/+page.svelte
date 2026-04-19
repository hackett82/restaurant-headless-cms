<script lang="ts">
	import { enhance } from '$app/forms';
	import { untrack } from 'svelte';
	import PageMeta from '$lib/components/ui/PageMeta.svelte';
	import AdminPageHead from '$lib/components/admin/AdminPageHead.svelte';
	import type { PageData } from './$types';

	let { data, form }: { data: PageData; form: any } = $props();

	type SlideState = {
		isEnabled: boolean;
		heroHeadline: string;
		heroSubheading: string;
		textPlacement: string;
		primaryCTAText: string;
		primaryCTAUrl: string;
		buttonPlacement: string;
		secondaryCTAText: string;
		secondaryCTAUrl: string;
		backgroundImageUrl: string;
		backgroundVideoUrl: string;
		saving: boolean;
	};

	const slides: SlideState[] = $state(
		untrack(() =>
			data.slides.map((s) => ({
				isEnabled: s.isEnabled,
				heroHeadline: s.heroHeadline ?? '',
				heroSubheading: s.heroSubheading ?? '',
				textPlacement: s.textPlacement ?? 'TopCenter',
				primaryCTAText: s.primaryCTAText ?? '',
				primaryCTAUrl: s.primaryCTAUrl ?? '',
				buttonPlacement: s.buttonPlacement ?? 'Center',
				secondaryCTAText: s.secondaryCTAText ?? '',
				secondaryCTAUrl: s.secondaryCTAUrl ?? '',
				backgroundImageUrl: s.backgroundImageUrl ?? '',
				backgroundVideoUrl: s.backgroundVideoUrl ?? '',
				saving: false
			}))
		)
	);
</script>

<PageMeta title="Carousel Slides — Admin" noindex={true} />

<div class="admin-shell">
	<main class="admin-main">
		<AdminPageHead title="Carousel Slides" />
		<p class="page-sub">
			Manage the homepage hero carousel. Up to 8 slides can be configured; only enabled slides
			appear on the site.
		</p>

		{#each data.slides as slideData, i}
			{@const slide = slides[i]}
			{@const slotIndex = slideData.slotIndex}
			{@const savedThisSlot = form?.savedSlot === slotIndex && form?.success}
			{@const errorThisSlot = form?.slotIndex === slotIndex && form?.error}

			<div class="slide-card" class:slide-card--enabled={slide.isEnabled}>
				<div class="slide-card__header">
					<div class="slide-card__title-row">
						<span class="slide-number">Slide {slotIndex}</span>
						<label class="toggle-label">
							<input
								type="checkbox"
								class="toggle-checkbox"
								bind:checked={slide.isEnabled}
								aria-label="Enable slide {slotIndex}"
							/>
							<span class="toggle-track">
								<span class="toggle-thumb"></span>
							</span>
							<span class="toggle-text">{slide.isEnabled ? 'Enabled' : 'Disabled'}</span>
						</label>
					</div>
					{#if !slide.isEnabled}
						<p class="slide-disabled-note">This slide is hidden from the homepage carousel.</p>
					{/if}
				</div>

				<form
					method="POST"
					action="?/saveSlide"
					use:enhance={() => {
						slide.saving = true;
						return async ({ update }) => {
							slide.saving = false;
							await update();
						};
					}}
				>
					<input type="hidden" name="slotIndex" value={slotIndex} />
					<input type="hidden" name="isEnabled" value={String(slide.isEnabled)} />

					<div class="field-grid">
						<!-- Hero Headline + Text Placement side by side -->
						<div class="field field--headline">
							<label for="headline-{slotIndex}">Hero Headline</label>
							<input
								id="headline-{slotIndex}"
								name="heroHeadline"
								type="text"
								bind:value={slide.heroHeadline}
								placeholder="e.g. Flavor in Bloom"
								maxlength="300"
							/>
						</div>

						<div class="field field--placement">
							<label for="textPlacement-{slotIndex}">
								Text Placement
								<span class="field-hint">Headline &amp; subheading position</span>
							</label>
							<select
								id="textPlacement-{slotIndex}"
								name="textPlacement"
								bind:value={slide.textPlacement}
							>
								<option value="TopLeft">Top Left</option>
								<option value="TopCenter">Top Center</option>
								<option value="TopRight">Top Right</option>
							</select>
						</div>

						<div class="field field--full">
							<label for="subheading-{slotIndex}">Hero Subheading</label>
							<textarea
								id="subheading-{slotIndex}"
								name="heroSubheading"
								rows="2"
								bind:value={slide.heroSubheading}
								placeholder="Supporting text shown below the headline."
								maxlength="1000"
							></textarea>
						</div>

						<div class="field">
							<label for="primaryText-{slotIndex}">Primary Button Text</label>
							<input
								id="primaryText-{slotIndex}"
								name="primaryCTAText"
								type="text"
								bind:value={slide.primaryCTAText}
								placeholder="e.g. Make a Reservation"
								maxlength="100"
							/>
						</div>

						<div class="field">
							<label for="primaryUrl-{slotIndex}">Primary Button URL</label>
							<input
								id="primaryUrl-{slotIndex}"
								name="primaryCTAUrl"
								type="text"
								bind:value={slide.primaryCTAUrl}
								placeholder="e.g. /reservations"
								maxlength="500"
							/>
						</div>

						<div class="field field--full">
							<label for="buttonPlacement-{slotIndex}">
								Primary Button Placement
								<span class="field-hint">Horizontal position of the primary CTA button on the slide</span>
							</label>
							<div class="placement-radio-group">
								<label class="radio-option">
									<input
										type="radio"
										name="buttonPlacement"
										value="Left"
										bind:group={slide.buttonPlacement}
									/>
									<span>Left</span>
								</label>
								<label class="radio-option">
									<input
										type="radio"
										name="buttonPlacement"
										value="Center"
										bind:group={slide.buttonPlacement}
									/>
									<span>Center</span>
								</label>
								<label class="radio-option">
									<input
										type="radio"
										name="buttonPlacement"
										value="Right"
										bind:group={slide.buttonPlacement}
									/>
									<span>Right</span>
								</label>
							</div>
						</div>

						<div class="field">
							<label for="secondaryText-{slotIndex}">
								Secondary Button Text
								<span class="field-hint">Leave blank to hide the button</span>
							</label>
							<input
								id="secondaryText-{slotIndex}"
								name="secondaryCTAText"
								type="text"
								bind:value={slide.secondaryCTAText}
								placeholder="e.g. Learn More  (leave empty = no button)"
								maxlength="100"
							/>
						</div>

						<div class="field">
							<label for="secondaryUrl-{slotIndex}">Secondary Button URL</label>
							<input
								id="secondaryUrl-{slotIndex}"
								name="secondaryCTAUrl"
								type="text"
								bind:value={slide.secondaryCTAUrl}
								placeholder="e.g. /offers/wine-wednesday"
								maxlength="500"
							/>
						</div>

						<div class="field field--full">
							<label for="videoUrl-{slotIndex}">
								Background Video URL
								<span class="field-hint">mp4 — takes precedence over image when set</span>
							</label>
							<input
								id="videoUrl-{slotIndex}"
								name="backgroundVideoUrl"
								type="text"
								bind:value={slide.backgroundVideoUrl}
								placeholder="https://…/video.mp4  (leave blank to use image instead)"
								maxlength="1000"
							/>
						</div>

						<div class="field field--full">
							<label for="imageUrl-{slotIndex}">
								Background Image URL
								<span class="field-hint">Used when no video URL is set</span>
							</label>
							<input
								id="imageUrl-{slotIndex}"
								name="backgroundImageUrl"
								type="text"
								bind:value={slide.backgroundImageUrl}
								placeholder="/images/live/my-slide-image.jpg"
								maxlength="1000"
							/>
						</div>
					</div>

					{#if savedThisSlot}
						<p class="alert alert--success">Slide {slotIndex} saved.</p>
					{/if}
					{#if errorThisSlot}
						<p class="alert alert--error">{form.error}</p>
					{/if}

					<div class="slide-card__footer">
						<button type="submit" class="btn-save" disabled={slide.saving}>
							{slide.saving ? 'Saving…' : `Save Slide ${slotIndex}`}
						</button>
					</div>
				</form>
			</div>
		{/each}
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

	.page-sub {
		font-size: 14px;
		color: #666;
		margin: 0 0 32px;
	}

	/* ── Slide card ─────────────────────────────────────────────────── */
	.slide-card {
		background: #fff;
		border: 1px solid #e4e4e7;
		border-radius: 10px;
		margin-bottom: 20px;
		overflow: hidden;
		opacity: 0.75;
		transition: opacity 0.15s;
	}

	.slide-card--enabled {
		opacity: 1;
		border-color: #d1d5db;
	}

	.slide-card__header {
		padding: 18px 20px 12px;
		border-bottom: 1px solid #f0f0f0;
		background: #fafafa;
	}

	.slide-card__title-row {
		display: flex;
		align-items: center;
		gap: 16px;
	}

	.slide-number {
		font-size: 15px;
		font-weight: 700;
		color: #111;
	}

	.slide-disabled-note {
		font-size: 13px;
		color: #888;
		margin: 6px 0 0;
	}

	/* ── Toggle switch ─────────────────────────────────────────────── */
	.toggle-label {
		display: flex;
		align-items: center;
		gap: 8px;
		cursor: pointer;
		user-select: none;
	}

	.toggle-checkbox {
		position: absolute;
		opacity: 0;
		width: 0;
		height: 0;
	}

	.toggle-track {
		display: inline-flex;
		align-items: center;
		width: 36px;
		height: 20px;
		border-radius: 10px;
		background: #d1d5db;
		padding: 2px;
		transition: background 0.2s;
		flex-shrink: 0;
	}

	.toggle-checkbox:checked + .toggle-track {
		background: #a6262f;
	}

	.toggle-thumb {
		width: 16px;
		height: 16px;
		border-radius: 50%;
		background: #fff;
		transition: transform 0.2s;
		box-shadow: 0 1px 3px rgba(0, 0, 0, 0.2);
	}

	.toggle-checkbox:checked + .toggle-track .toggle-thumb {
		transform: translateX(16px);
	}

	.toggle-text {
		font-size: 13px;
		font-weight: 600;
		color: #555;
		min-width: 56px;
	}

	/* ── Form fields ───────────────────────────────────────────────── */
	form {
		padding: 20px;
	}

	.field-grid {
		display: grid;
		grid-template-columns: 1fr 1fr;
		gap: 16px;
		margin-bottom: 16px;
	}

	.field {
		display: flex;
		flex-direction: column;
		gap: 5px;
	}

	.field--full {
		grid-column: 1 / -1;
	}

	/* Headline takes ~2/3, placement dropdown takes ~1/3 */
	.field--headline {
		grid-column: span 1;
	}

	.field--placement {
		grid-column: span 1;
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
		font-size: 12px;
		font-weight: 400;
		color: #9ca3af;
	}

	input[type='text'],
	textarea {
		font-size: 14px;
		padding: 8px 10px;
		border: 1px solid #d1d5db;
		border-radius: 6px;
		outline: none;
		transition: border-color 0.15s;
		font-family: inherit;
		resize: vertical;
	}

	input[type='text']:focus,
	textarea:focus {
		border-color: #a6262f;
	}

	select {
		font-size: 14px;
		padding: 8px 10px;
		border: 1px solid #d1d5db;
		border-radius: 6px;
		outline: none;
		background: #fff;
		font-family: inherit;
		cursor: pointer;
		transition: border-color 0.15s;
	}

	select:focus {
		border-color: #a6262f;
	}

	.placement-radio-group {
		display: flex;
		gap: 24px;
		padding: 8px 0;
	}

	.radio-option {
		display: flex;
		align-items: center;
		gap: 6px;
		font-size: 14px;
		font-weight: 500;
		color: #374151;
		cursor: pointer;
	}

	.radio-option input[type='radio'] {
		accent-color: #a6262f;
		width: 16px;
		height: 16px;
		cursor: pointer;
	}

	/* ── Footer / save button ──────────────────────────────────────── */
	.slide-card__footer {
		display: flex;
		justify-content: flex-end;
		padding-top: 8px;
	}

	.btn-save {
		font-size: 14px;
		font-weight: 600;
		color: #fff;
		background: #a6262f;
		border: none;
		border-radius: 20px;
		padding: 9px 24px;
		cursor: pointer;
		transition: background 0.15s;
	}

	.btn-save:hover:not(:disabled) {
		background: #8a1f27;
	}

	.btn-save:disabled {
		opacity: 0.6;
		cursor: not-allowed;
	}

	/* ── Alerts ────────────────────────────────────────────────────── */
	.alert {
		font-size: 13px;
		font-weight: 600;
		padding: 8px 12px;
		border-radius: 6px;
		margin-bottom: 12px;
	}

	.alert--success {
		background: #f0fdf4;
		color: #15803d;
		border: 1px solid #bbf7d0;
	}

	.alert--error {
		background: #fef2f2;
		color: #b91c1c;
		border: 1px solid #fecaca;
	}

	@media (max-width: 600px) {
		.field-grid {
			grid-template-columns: 1fr;
		}
	}
</style>
