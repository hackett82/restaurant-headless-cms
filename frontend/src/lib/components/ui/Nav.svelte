<script lang="ts">
	import type { AuthUser } from '$lib/types/auth';

	let { user = null }: { user: AuthUser | null } = $props();

	let mobileMenuOpen = $state(false);
	let moreMenuOpen = $state(false);

	const moreLinks = [
		{ text: 'Reservations', href: '/reservations' },
		{ text: 'Locations', href: '/locations/' },
		{ text: 'Happy Hour', href: '/menu/happy-hour' },
		{ text: 'Catering', href: '/catering' },
		{ text: 'Book Your Event', href: '/events' },
		{ text: 'Fundraisers', href: '/fundraiser' },
		{ text: 'Gift Cards', href: '/gift-cards' },
		{ text: 'Careers', href: '/careers' }
	];

	const isAdmin = $derived(user?.role === 'SuperAdmin' || user?.role === 'ContentEditor');
</script>

<header>
	<nav class="main-navbar">
		<!-- Logo + Find A Location + mobile Order -->
		<div class="logo">
			<a href="/">
				<img src="/images/live/pfchangs_logo_white.png" alt="P.F. Chang's" width="120" height="40" />
			</a>
			<a href="https://locations.pfchangs.com/" class="find-location desktop-only">Find A Location</a>
			<a href="https://order.pfchangs.com/" class="btn button button-red mobile-only order-btn">Order</a>
		</div>

		<!-- Hamburger (mobile) -->
		<button
			class="hamburger"
			aria-label="Toggle menu"
			aria-expanded={mobileMenuOpen}
			onclick={() => (mobileMenuOpen = !mobileMenuOpen)}
		>
			<span></span><span></span><span></span>
		</button>

		<!-- Nav links -->
		<ul class="nav-links" class:open={mobileMenuOpen}>
			<!-- mobile-only items -->
			<li class="mobile-only"><a href="https://locations.pfchangs.com/">Find A Location</a></li>
			<li class="mobile-only"><a href="/reservations">Reservations</a></li>

			<!-- desktop + mobile shared -->
			<li class="desktop-only"><a href="/menu">Menu</a></li>
			<li class="desktop-only"><a href="/rewards">Rewards</a></li>

			<!-- More dropdown -->
			<li class="more-menu desktop-only">
				<!-- svelte-ignore a11y_no_static_element_interactions -->
				<span
					class="more-toggle"
					role="button"
					tabindex="0"
					aria-haspopup="true"
					aria-expanded={moreMenuOpen}
					onclick={() => (moreMenuOpen = !moreMenuOpen)}
					onkeydown={(e) => e.key === 'Enter' && (moreMenuOpen = !moreMenuOpen)}
				>
					More ▾
				</span>
				{#if moreMenuOpen}
					<ul class="dropdown">
						{#each moreLinks as link}
							<li><a href={link.href}>{link.text}</a></li>
						{/each}
					</ul>
				{/if}
			</li>

			<!-- mobile menu extra links -->
			<li class="mobile-only"><a href="/menu">Menu</a></li>
			<li class="mobile-only"><a href="/rewards">Rewards</a></li>
			<li class="mobile-only"><a href="/menu/happy-hour">Happy Hour</a></li>
			<li class="mobile-only"><a href="/catering">Catering</a></li>
			<li class="mobile-only"><a href="/gift-cards">Gift Cards</a></li>

			<!-- Admin link — SuperAdmin and ContentEditor only -->
			{#if isAdmin}
				<li class="mobile-only"><a href="/admin">Admin</a></li>
			{/if}
		</ul>

		<!-- Desktop CTA buttons + account -->
		<div class="header-cta desktop-only">
			<a href="/reservations" class="btn button button-outline-white">Reservations</a>
			<a href="/book-event" class="btn button button-outline-white">Book Your Event</a>
			<a href="https://order.pfchangs.com/" class="btn button button-red">Order Now</a>
			{#if isAdmin}
				<a href="/admin" class="btn button button-outline-white">Admin</a>
			{/if}
			<a href="/account/sign-in" class="account-icon" aria-label="Sign in / Rewards">
				<img src="/images/live/profile.png" alt="" width="24" height="24" />
			</a>
		</div>
	</nav>
</header>

<style>
	header {
		position: sticky;
		top: 0;
		z-index: 20;
		background-color: rgba(0, 0, 0, 0);
	}

	.main-navbar {
		display: flex;
		flex-direction: row;
		align-items: center;
		background-color: #000000;
		width: 100%;
		height: var(--header-height, 80px);
		z-index: 10;
		box-shadow: rgba(0, 0, 0, 0.2) 0px 3px 20px 0px;
		padding: 0 24px;
		box-sizing: border-box;
	}

	.logo {
		display: flex;
		align-items: center;
		gap: 20px;
	}

	.logo img {
		height: 40px;
		width: auto;
	}

	.find-location {
		font-family: var(--pfc-font-body, 'Avenir Next Condensed', sans-serif);
		font-size: 18px;
		font-weight: 700;
		color: var(--pfc-red, #a6262f);
		text-decoration: none;
		padding-left: 20px;
	}

	.nav-links {
		display: flex;
		flex-direction: row;
		align-items: center;
		list-style: none;
		margin: 0;
		padding: 0 0 0 20px;
		gap: 4px;
		flex: 1;
	}

	.nav-links li a {
		font-family: var(--pfc-font-body, 'Avenir Next Condensed', sans-serif);
		font-size: 18px;
		font-weight: 700;
		color: var(--pfc-red, #a6262f);
		text-decoration: none;
		padding: 0 16px;
		display: block;
		line-height: var(--header-height, 80px);
		white-space: nowrap;
	}

	.nav-links li a:hover {
		color: #ffffff;
	}

	.more-menu {
		position: relative;
	}

	.more-toggle {
		font-family: var(--pfc-font-body, 'Avenir Next Condensed', sans-serif);
		font-size: 18px;
		font-weight: 700;
		color: var(--pfc-red, #a6262f);
		cursor: pointer;
		padding: 0 16px;
		line-height: var(--header-height, 80px);
		display: block;
		white-space: nowrap;
		user-select: none;
	}

	.more-toggle:hover {
		color: #ffffff;
	}

	.dropdown {
		position: absolute;
		top: var(--header-height, 80px);
		left: 0;
		background-color: #000000;
		list-style: none;
		margin: 0;
		padding: 8px 0;
		min-width: 200px;
		box-shadow: 0 4px 20px rgba(0, 0, 0, 0.4);
		z-index: 100;
	}

	.dropdown li a {
		font-family: var(--pfc-font-body, 'Avenir Next Condensed', sans-serif);
		font-size: 16px;
		font-weight: 700;
		color: #ffffff;
		text-decoration: none;
		padding: 10px 20px;
		display: block;
		line-height: 1.4;
	}

	.dropdown li a:hover {
		color: var(--pfc-red, #a6262f);
	}

	.header-cta {
		display: flex;
		align-items: center;
		gap: 10px;
		margin-left: auto;
		flex-shrink: 0;
	}

	.header-cta a {
		font-family: var(--pfc-font-body, 'Avenir Next Condensed', sans-serif);
		font-size: 14px;
		font-weight: 700;
		padding: 8px 16px;
		border-radius: 25px;
		text-decoration: none;
		white-space: nowrap;
		display: inline-block;
	}

	.header-cta :global(.button-outline-white) {
		color: #ffffff;
		border: 1.5px solid #ffffff;
		background: transparent;
	}

	.header-cta :global(.button-outline-white:hover) {
		background: rgba(255, 255, 255, 0.15);
	}

	.header-cta :global(.button-red) {
		color: #ffffff;
		background: #a6262f;
		border: 1.5px solid #a6262f;
	}

	.header-cta :global(.button-red:hover) {
		background: #8a1f27;
		border-color: #8a1f27;
	}

	.account-icon {
		display: flex;
		align-items: center;
		padding-left: 8px;
	}

	.account-icon img {
		width: 28px;
		height: 28px;
		filter: invert(1);
	}

	.hamburger {
		display: none;
		flex-direction: column;
		justify-content: center;
		gap: 5px;
		background: none;
		border: none;
		cursor: pointer;
		padding: 8px;
		margin-left: auto;
	}

	.hamburger span {
		display: block;
		width: 24px;
		height: 2px;
		background-color: #ffffff;
	}

	.order-btn {
		font-size: 14px;
		padding: 8px 14px;
	}

	/* Mobile nav */
	@media (max-width: 991px) {
		.desktop-only {
			display: none !important;
		}

		.hamburger {
			display: flex;
		}

		.nav-links {
			display: none;
			flex-direction: column;
			align-items: flex-start;
			position: fixed;
			top: var(--header-height, 80px);
			left: 0;
			right: 0;
			background-color: #000000;
			padding: 16px 0;
			z-index: 9;
			gap: 0;
		}

		.nav-links.open {
			display: flex;
		}

		.nav-links li a {
			line-height: 1.4;
			padding: 12px 24px;
			width: 100%;
			box-sizing: border-box;
		}

		.mobile-only {
			display: block;
		}
	}

	@media (min-width: 992px) {
		.mobile-only {
			display: none !important;
		}
	}
</style>
