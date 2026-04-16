<script lang="ts">
	import { page } from '$app/stores';
	import PageMeta from '$lib/components/ui/PageMeta.svelte';

	const is404 = $derived($page.status === 404);

	const title = $derived(is404 ? "Page Not Found | P.F. Chang's" : "Something Went Wrong | P.F. Chang's");
</script>

<PageMeta {title} noindex={true} />

<div class="error-shell">
	<div class="error-card">
		<a href="/" class="logo-link">
			<img
				src="/images/live/pfchangs_logo_white.png"
				alt="P.F. Chang's"
				class="logo"
				width="140"
				height="46"
			/>
		</a>

		{#if is404}
			<h1 class="status-code">404</h1>
			<h2>Page Not Found</h2>
			<p>
				We can't seem to find the page you were looking for. Please check the URL and try again. We
				apologize.
			</p>
			<a href="/" class="btn">Home</a>
		{:else}
			<h1 class="status-code">{$page.status}</h1>
			<h2>We Will Be Right Back</h2>
			<p>We are working on it. Please try again in a few minutes.</p>
			<a href="/" class="btn">Go Home</a>
		{/if}
	</div>
</div>

<style>
	.error-shell {
		min-height: 100vh;
		background-color: #ffffff;
		display: flex;
		align-items: center;
		justify-content: center;
		padding: 40px 24px;
		box-sizing: border-box;
		font-family: 'Avenir Next Condensed', sans-serif;
	}

	.error-card {
		max-width: 600px;
		width: 100%;
		padding: 50px 50px 120px;
		text-align: center;
		margin: 0 auto;
		box-sizing: border-box;
	}

	/* Logo: white asset inverted to black for white page background */
	.logo-link {
		display: inline-block;
		margin-bottom: 8px;
	}

	.logo {
		max-width: 160px;
		height: auto;
		filter: invert(1);
	}

	/* Big numeric status code */
	.status-code {
		font-family: 'Winsel Variable', serif;
		font-size: 7.5rem;
		font-weight: 900;
		line-height: 100px;
		color: #000000;
		margin-top: 0.5em;
		margin-bottom: 0;
		text-transform: none;
	}

	h2 {
		font-family: 'Winsel Variable', serif;
		font-size: 2.25rem;
		font-weight: 900;
		color: #000000;
		margin: 0.5em;
	}

	p {
		font-family: 'Avenir Next Condensed', sans-serif;
		font-size: 1.125rem;
		font-weight: 500;
		line-height: 1.5em;
		color: #000000;
		padding: 1em;
		margin: 0;
	}

	.btn {
		display: inline-block;
		padding: 0.5em 4em;
		background-color: var(--pfc-red);
		color: #ffffff;
		font-family: 'Avenir Next Condensed', sans-serif;
		font-size: 1.5rem;
		font-weight: 500;
		text-transform: uppercase;
		border-radius: 25px;
		text-decoration: none;
		border: 2px solid var(--pfc-red);
		transition:
			color 0.2s ease-in,
			background-color 0.2s ease-in,
			border-color 0.2s ease-in;
		margin-top: 8px;
	}

	.btn:hover,
	.btn:focus {
		color: #000000;
		background-color: #ffffff;
		outline: 0;
	}

	@media (max-width: 480px) {
		.error-card {
			padding: 40px 24px 80px;
		}

		.status-code {
			font-size: 5rem;
			line-height: 72px;
		}

		h2 {
			font-size: 1.75rem;
		}
	}
</style>
