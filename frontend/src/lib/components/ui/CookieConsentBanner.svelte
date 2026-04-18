<script lang="ts">
	import { onMount } from 'svelte';
	import { page } from '$app/stores';

	const COOKIE_NAME = 'consent_preferences';
	const COOKIE_EXPIRY_DAYS = 365;

	let visible = $state(false);
	let prefsModalOpen = $state(false);
	let analyticsEnabled = $state(false);

	function getCookie(name: string): string | null {
		if (typeof document === 'undefined') return null;
		const match = document.cookie.match(new RegExp('(?:^|; )' + name + '=([^;]*)'));
		return match ? decodeURIComponent(match[1]) : null;
	}

	function setCookie(name: string, value: string, days: number): void {
		const expires = new Date(Date.now() + days * 864e5).toUTCString();
		document.cookie = `${name}=${encodeURIComponent(value)}; expires=${expires}; path=/; SameSite=Lax`;
	}

	function acceptAll(): void {
		setCookie(COOKIE_NAME, 'analytics=false', COOKIE_EXPIRY_DAYS);
		visible = false;
	}

	function savePreferences(): void {
		const value = analyticsEnabled ? 'analytics=true' : 'analytics=false';
		setCookie(COOKIE_NAME, value, COOKIE_EXPIRY_DAYS);
		prefsModalOpen = false;
		visible = false;
	}

	function openPreferences(): void {
		prefsModalOpen = true;
	}

	function closeModal(): void {
		prefsModalOpen = false;
	}

	onMount(() => {
		const isAdmin = $page.url.pathname.startsWith('/admin');
		if (!isAdmin && !getCookie(COOKIE_NAME)) {
			visible = true;
		}
	});
</script>

{#if visible}
	<div
		class="cookie-banner"
		role="region"
		aria-label="Cookie consent notice"
	>
		<p class="cookie-banner__text">
			Tracking technologies notice. We, our service providers and other third parties may use
			various technologies to monitor and record your interaction with our sites/apps and your
			personal information for analytics, targeted marketing and other purposes described in our
			<a
				href="https://www.pfchangs.com/privacy-policy#automatic-collection"
				target="_blank"
				rel="noopener noreferrer"
				class="cookie-banner__link"
			>Privacy Policy</a>.
			By browsing this site, you agree to our
			<a
				href="/terms-of-use"
				class="cookie-banner__link"
			>Terms of Use</a>
			and our
			<a
				href="/privacy-policy"
				class="cookie-banner__link"
			>Privacy Policy.</a>
			You can opt-out of the use of these technologies for targeted marketing
			<button
				type="button"
				class="cookie-banner__inline-btn"
				onclick={openPreferences}
			>here.</button>
		</p>

		<button
			type="button"
			class="cookie-banner__accept"
			aria-label="Accept cookies and close banner"
			onclick={acceptAll}
		>&#x2715;</button>
	</div>
{/if}

{#if prefsModalOpen}
	<!-- svelte-ignore a11y_no_noninteractive_element_interactions -->
	<div
		class="cookie-modal-overlay"
		role="dialog"
		aria-modal="true"
		aria-label="Cookie preferences"
	>
		<div class="cookie-modal">
			<h2 class="cookie-modal__title">Cookie Preferences</h2>

			<div class="cookie-modal__row">
				<div class="cookie-modal__label">
					<strong>Strictly Necessary Cookies</strong>
					<p>Required for the site to function. Cannot be disabled.</p>
				</div>
				<span class="cookie-modal__toggle cookie-modal__toggle--always-on">Always on</span>
			</div>

			<div class="cookie-modal__row">
				<div class="cookie-modal__label">
					<strong>Analytics Cookies</strong>
					<p>Help us understand how visitors interact with our site.</p>
				</div>
				<label class="cookie-modal__toggle-label">
					<input
						type="checkbox"
						bind:checked={analyticsEnabled}
						class="cookie-modal__checkbox"
					/>
					<span class="cookie-modal__toggle-track">
						<span class="cookie-modal__toggle-thumb"></span>
					</span>
				</label>
			</div>

			<div class="cookie-modal__actions">
				<button
					type="button"
					class="cookie-modal__save"
					onclick={savePreferences}
				>Save Preferences</button>
				<button
					type="button"
					class="cookie-modal__cancel"
					onclick={closeModal}
				>Cancel</button>
			</div>
		</div>
	</div>
{/if}

<style>
	.cookie-banner {
		position: fixed;
		bottom: 0;
		left: 0;
		width: 100%;
		display: flex;
		align-items: flex-start;
		justify-content: space-between;
		gap: 8px;
		background-color: var(--pfc-red);
		color: var(--pfc-white);
		font-size: 10px;
		font-weight: 400;
		padding: 12px;
		z-index: 1000;
		box-sizing: border-box;
	}

	.cookie-banner__text {
		margin: 0;
		line-height: 1.5;
	}

	.cookie-banner__link {
		color: var(--pfc-white);
		text-decoration: underline;
	}

	.cookie-banner__link:hover {
		opacity: 0.85;
	}

	.cookie-banner__inline-btn {
		background: none;
		border: none;
		color: var(--pfc-white);
		text-decoration: underline;
		font-size: inherit;
		cursor: pointer;
		padding: 0;
		font-family: inherit;
	}

	.cookie-banner__accept {
		flex: none;
		margin-left: 8px;
		background-color: #000000;
		color: var(--pfc-white);
		border: none;
		font-size: 12px;
		padding: 5px 8px;
		border-radius: 0;
		cursor: pointer;
		line-height: 1;
		white-space: nowrap;
		align-self: flex-start;
	}

	.cookie-banner__accept:hover {
		opacity: 0.85;
	}

	/* ── Preferences modal ── */
	.cookie-modal-overlay {
		position: fixed;
		inset: 0;
		background: rgba(0, 0, 0, 0.55);
		display: flex;
		align-items: center;
		justify-content: center;
		z-index: 2000;
	}

	.cookie-modal {
		background: #ffffff;
		color: #1a1a1a;
		padding: 32px;
		max-width: 480px;
		width: 90%;
		border-radius: 4px;
		box-shadow: 0 8px 32px rgba(0, 0, 0, 0.24);
	}

	.cookie-modal__title {
		font-family: var(--pfc-font-heading);
		font-size: 22px;
		text-transform: uppercase;
		margin: 0 0 24px;
	}

	.cookie-modal__row {
		display: flex;
		align-items: center;
		justify-content: space-between;
		gap: 16px;
		padding: 16px 0;
		border-bottom: 1px solid #e5e5e5;
	}

	.cookie-modal__label strong {
		display: block;
		font-size: 14px;
		margin-bottom: 4px;
	}

	.cookie-modal__label p {
		margin: 0;
		font-size: 12px;
		color: #555;
	}

	.cookie-modal__toggle--always-on {
		font-size: 12px;
		color: #555;
		white-space: nowrap;
	}

	.cookie-modal__toggle-label {
		display: flex;
		align-items: center;
		cursor: pointer;
	}

	.cookie-modal__checkbox {
		position: absolute;
		opacity: 0;
		width: 0;
		height: 0;
	}

	.cookie-modal__toggle-track {
		display: flex;
		align-items: center;
		width: 44px;
		height: 24px;
		background: #ccc;
		border-radius: 12px;
		padding: 2px;
		transition: background 0.2s;
	}

	.cookie-modal__checkbox:checked + .cookie-modal__toggle-track {
		background: var(--pfc-red);
	}

	.cookie-modal__toggle-thumb {
		width: 20px;
		height: 20px;
		background: #fff;
		border-radius: 50%;
		box-shadow: 0 1px 3px rgba(0, 0, 0, 0.2);
		transition: transform 0.2s;
	}

	.cookie-modal__checkbox:checked ~ .cookie-modal__toggle-track .cookie-modal__toggle-thumb {
		transform: translateX(20px);
	}

	.cookie-modal__actions {
		display: flex;
		gap: 12px;
		justify-content: flex-end;
		margin-top: 24px;
	}

	.cookie-modal__save {
		background: var(--pfc-red);
		color: var(--pfc-white);
		border: none;
		padding: 10px 20px;
		font-family: var(--pfc-font-body);
		font-size: 14px;
		font-weight: 700;
		border-radius: 25px;
		cursor: pointer;
	}

	.cookie-modal__save:hover {
		opacity: 0.9;
	}

	.cookie-modal__cancel {
		background: none;
		border: 2px solid #ccc;
		padding: 10px 20px;
		font-family: var(--pfc-font-body);
		font-size: 14px;
		border-radius: 25px;
		cursor: pointer;
	}

	.cookie-modal__cancel:hover {
		border-color: #999;
	}
</style>
