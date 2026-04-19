<script lang="ts">
	import PageMeta from '$lib/components/ui/PageMeta.svelte';
	import { buildWebsiteJsonLd } from '$lib/utils/jsonLd';
	import type { PageData } from './+page.server';

	let { data }: { data: PageData } = $props();

	// Hero fields driven from CMS (video slide overlay)
	const heroCTAPrimary = $derived(data.page.heroCTAPrimaryText ?? 'Make a Reservation');
	const heroCTAPrimaryHref = $derived(data.page.heroCTAPrimaryUrl ?? '/reservations');

	const dishes = [
		{ name: 'Miso Lobster Dumplings', img: '/images/live/miso-lobster-dumpling-new.jpg' },
		{ name: 'Butternut Squash Dumplings', img: '/images/live/butternut-squash-dumpling.jpg' },
		{ name: 'Mandarin Crunch Salad', img: '/images/live/mandarincrunchsalad.jpg' },
		{ name: 'Firecracker Shrimp', img: '/images/live/firecracker_shrimp_1200x800.jpg' },
		{
			name: 'Miso Glazed Salmon',
			img: '/images/live/misoglazedsalmon-1200x800213e2546-2aaf-40c0-a743-d6611637abf5.jpg'
		},
		{ name: 'Chicken With Broccoli', img: '/images/live/chicken_w_broccoli_1200x800.jpg' },
		{
			name: 'Banana Spring Rolls',
			img: '/images/live/banana-spring-rolls9a697d9f-ddc7-4685-ba6c-9d6e3678109c.jpg'
		},
		{
			name: 'New York-Style Cheesecake',
			img: '/images/live/new-york-style-cheesecake34eab6d6-30a8-4153-b273-1cc4fbdea528.jpg'
		}
	];

</script>

<PageMeta
	title="P.F. Chang's | Asian Inspired | Chinese Food Restaurant"
	description="P.F. Chang's brings Asian-inspired cuisine to life with fresh ingredients and bold flavors. Order online, find a location, or make a reservation today."
	canonical="https://pfchangs.com"
	ogImage="/og-default.jpg"
	jsonLd={buildWebsiteJsonLd()}
/>

<!-- ============================================================
     HERO CAROUSEL (pure-CSS radio carousel)
     ============================================================ -->
<section class="container slider-container">
	<div class="carousel" id="main-carousel">
		<ul class="slides">
			<input type="radio" name="radio-buttons" id="img-1" checked />
			<li class="slide-container">
				<div class="slide-image slide-video">
					<video
						src="https://www.pfchangs.com/videos/default-source/home/pfc-bloom-web.mp4"
						autoplay
						loop
						muted
						playsinline
						aria-hidden="true"
					></video>
				</div>
				<div class="slide-text slide-video-text">
					{#if data.page.heroHeadline}
						<h1>{data.page.heroHeadline}</h1>
					{/if}
					{#if data.page.heroSubheading}
						<p>{data.page.heroSubheading}</p>
					{/if}
				</div>
				<div class="slide-cta-above-dots">
					<a href={heroCTAPrimaryHref} class="hero-banner__button button button--solid-gold">
						{heroCTAPrimary}
					</a>
				</div>
			</li>

			<input type="radio" name="radio-buttons" id="img-2" />
			<li class="slide-container">
				<div class="slide-image">
					<img
						src="/images/live/wine-wed-web.jpg"
						alt="Wine Wednesday at P.F. Chang's"
						class="hero-bg-img"
					/>
				</div>
				<div class="slide-text wine-wed-text">
					<h1 class="text-uppercase desktop-only">Join Us For <br />Wine Wednesday</h1>
					<p>
						Every Wednesday*, enjoy half-price bottles of wine and champagne all day long. Reserve a
						table today!
					</p>
					<a href="/offers/wine-wednesday" class="hero-banner__button button button--solid-gold">
						Learn More
					</a>
				</div>
			</li>

			<input type="radio" name="radio-buttons" id="img-3" />
			<li class="slide-container">
				<div class="slide-image">
					<img
						src="/images/live/lunch_specials_web.jpg"
						alt="Lunch Specials at P.F. Chang's"
						class="hero-bg-img"
					/>
				</div>
				<div class="slide-text">
					<h1 class="text-uppercase desktop-only">Lunch Specials<br />Starting at $13.99*</h1>
					<p>
						Individual portions of our most popular entrees each served with soup or salad, plus your
						choice of rice and the option to upgrade to noodles.
					</p>
					<a href="/reservations" class="hero-banner__button button button--solid-red">
						MAKE A RESERVATION
					</a>
					<small>*Available at select locations. Prices may vary.</small>
				</div>
			</li>

			<div class="carousel-dots">
				<label for="img-1" class="carousel-dot"><span></span></label>
				<label for="img-2" class="carousel-dot"><span></span></label>
				<label for="img-3" class="carousel-dot"><span></span></label>
			</div>
		</ul>
	</div>
</section>

<!-- ============================================================
     SECTION 1 — Flavor in Bloom Menu (LTO card carousel)
     ============================================================ -->
<section class="lto-section">
	<div class="lto-inner">
		<h2>Flavor in Bloom Menu</h2>
		<ul class="food-category__list">
			{#each dishes as dish}
				<li class="food-category__item">
					<div class="food-items__item">
						<div class="food-item-img">
							<img src={dish.img} alt={dish.name} loading="lazy" />
						</div>
						<h3 class="food-items__title">{dish.name}</h3>
						<div class="food-items__footer">
							<a href="https://order.pfchangs.com/" class="btn button button-red">Order Now</a>
							<a href="/menu" class="see-details">See Details</a>
						</div>
					</div>
				</li>
			{/each}
		</ul>
	</div>
</section>

<!-- ============================================================
     SECTION 2 — Wine Wednesday editorial promo
     ============================================================ -->
<section class="editorial-promo wine-promo">
	<div class="editorial-inner">
		<div class="editorial-img">
			<img
				src="/images/live/wine-wed-home.jpg"
				alt="Friends toasting with wine glasses at P.F. Chang's"
			/>
		</div>
		<div class="editorial-text">
			<h2>Join Us For Wine Wednesday</h2>
			<p>
				Every Wednesday*, enjoy half-price bottles of wine and champagne all day long. Reserve a
				table today!
			</p>
			<a href="/offers/wine-wednesday" class="btn button button-red pill">LEARN MORE</a>
		</div>
	</div>
</section>

<!-- ============================================================
     SECTION 3 — More Flavors. More Rewards.
     ============================================================ -->
<section class="celebration-container">
	<div class="celebration-inner">
		<div class="signup-img">
			<img
				src="/images/live/rewards-homepageimage-oct2025-250kb.jpg"
				alt="Chang's Rewards badge"
			/>
		</div>
		<div class="text-block">
			<h3 class="text-black">More Flavors. More Rewards.</h3>
			<p class="text-black">
				Sign up for 10% back in Chang's Ca$h® on all eligible purchases, free edamame every time
				you dine-in, a birthday reward, &amp; exclusive VIP surprises!
			</p>
			<p class="fine-print text-black">*Terms &amp; conditions apply.</p>
			<a href="/rewards" class="btn button button-red pill">SIGN UP NOW</a>
		</div>
	</div>
</section>


<style>
	/* ============================================================
	   TOKENS (recon/computed-styles.css)
	   ============================================================ */
	:root {
		--pfc-red: rgb(166, 38, 47);
		--pfc-red-border: rgb(166, 38, 47);
		--pfc-gold-bg: rgb(161, 124, 50);
		--pfc-gold-gradient: linear-gradient(to right, rgb(203, 172, 87), rgb(241, 222, 162));
		--pfc-gold-border: rgb(203, 172, 87);
		--pfc-black: rgb(0, 0, 0);
		--pfc-white: rgb(255, 255, 255);
		--pfc-font-heading: 'Winsel Variable', serif;
		--pfc-font-body: 'Avenir Next Condensed', sans-serif;
		--header-height: 80px;
	}

	/* ============================================================
	   GLOBAL RESETS & BASE
	   ============================================================ */
	:global(body) {
		font-family: var(--pfc-font-body);
		font-size: 18px;
		font-weight: 500;
		line-height: 27px;
		color: rgb(0, 0, 0);
		background-color: rgb(255, 255, 255);
		margin: 0;
		padding: 0;
	}

	:global(h1) {
		font-family: var(--pfc-font-heading);
		font-size: 50px;
		font-weight: 900;
		line-height: 60px;
		text-transform: uppercase;
		color: var(--pfc-white);
		margin: 0 0 8px;
	}

	:global(h2) {
		font-family: var(--pfc-font-heading);
		font-size: 36px;
		font-weight: 700;
		line-height: 54px;
		text-transform: uppercase;
		color: var(--pfc-white);
		margin: 0 0 8px;
	}

	/* ============================================================
	   BUTTONS
	   ============================================================ */
	:global(.button) {
		font-family: var(--pfc-font-body);
		font-size: 18px;
		font-weight: 500;
		text-transform: uppercase;
		border-radius: 25px;
		display: inline-block;
		text-align: center;
		text-decoration: none;
		cursor: pointer;
		transition:
			color 0.2s ease-in,
			border-color 0.2s ease-in,
			opacity 0.2s ease-in;
	}

	:global(.button-red),
	:global(.button--solid-red) {
		color: var(--pfc-white);
		background-color: var(--pfc-red);
		border: 2.4px solid var(--pfc-red-border);
		padding: 11px 24px;
	}

	:global(.button-red:hover),
	:global(.button--solid-red:hover) {
		opacity: 0.88;
	}

	:global(.button--solid-gold) {
		color: rgb(0, 0, 0);
		background-color: var(--pfc-gold-bg);
		background-image: var(--pfc-gold-gradient);
		border: 0 solid var(--pfc-gold-border);
		border-radius: 25px;
		padding: 13.5px 18px;
		min-width: 220px;
	}

	:global(.button-outline-white) {
		color: var(--pfc-white);
		background-color: transparent;
		border: 2px solid var(--pfc-white);
		padding: 8px 16px;
	}

	:global(.button-outline-white:hover) {
		background-color: var(--pfc-white);
		color: var(--pfc-black);
	}

	:global(.pill) {
		border-radius: 25px;
		padding: 12px 32px;
	}

	/* ============================================================
	   HERO CAROUSEL
	   ============================================================ */
	.slider-container {
		background-color: var(--pfc-black);
		width: 100%;
		max-width: 100%;
		height: 580px;
		overflow: hidden;
		position: relative;
	}

	.carousel {
		width: 100%;
		height: 100%;
	}

	@media (min-width: 992px) {
		.slider-container {
			background-color: #ffffff;
			height: auto;
		}

		.carousel {
			max-width: 1300px;
			height: 500px;
			margin: 0 auto;
			overflow: hidden;
		}
	}

	.slides {
		list-style: none;
		margin: 0;
		padding: 0;
		width: 100%;
		height: 100%;
		position: relative;
	}

	/* Hide all radio inputs */
	.slides input[type='radio'] {
		display: none;
	}

	/* Hide all slides by default */
	.slides .slide-container {
		display: none;
		position: relative;
		width: 100%;
		height: 500px;
		overflow: hidden;
	}

	/* Show the active slide via :checked ~ nth-child */
	#img-1:checked ~ .slide-container:nth-child(2) {
		display: block;
	}
	#img-2:checked ~ .slide-container:nth-child(4) {
		display: block;
	}
	#img-3:checked ~ .slide-container:nth-child(6) {
		display: block;
	}

	.slide-image {
		position: absolute;
		inset: 0;
		width: 100%;
		height: 100%;
	}

	.slide-image video,
	.hero-bg-img {
		width: 100%;
		height: 100%;
		object-fit: cover;
	}

	/* Text overlay */
	.slide-text {
		position: absolute;
		inset: 0;
		z-index: 9;
		padding: 60px 30px;
		display: flex;
		flex-direction: column;
		justify-content: flex-end;
		background: linear-gradient(to right, rgba(0, 0, 0, 0.55) 40%, transparent 80%);
	}

	.slide-text h1 {
		font-size: 50px;
		font-weight: 900;
		line-height: 60px;
		color: var(--pfc-white);
		margin-bottom: 12px;
		max-width: 600px;
	}

	.slide-text p {
		font-size: 18px;
		font-weight: 500;
		line-height: 27px;
		color: var(--pfc-white);
		max-width: 600px;
		margin-bottom: 20px;
	}

	.slide-text small {
		color: rgba(255, 255, 255, 0.75);
		font-size: 13px;
		margin-top: 8px;
	}

	.hero-banner__button {
		align-self: flex-start;
		margin-bottom: 12px;
		min-width: 220px;
		text-align: center;
	}

	.slide-cta-above-dots {
		position: absolute;
		bottom: 44px;
		left: 50%;
		transform: translateX(-50%);
		z-index: 10;
		display: flex;
		justify-content: center;
		white-space: nowrap;
	}

	/* Carousel dots */
	.carousel-dots {
		position: absolute;
		bottom: 16px;
		left: 50%;
		transform: translateX(-50%);
		display: flex;
		gap: 10px;
		z-index: 20;
	}

	.carousel-dot {
		display: inline-block;
		width: 12px;
		height: 12px;
		border-radius: 50%;
		background-color: rgba(255, 255, 255, 0.45);
		cursor: pointer;
		transition: background-color 0.2s;
	}

	.carousel-dot span {
		display: none;
	}

	/* Active dot */
	#img-1:checked ~ .carousel-dots label[for='img-1'],
	#img-2:checked ~ .carousel-dots label[for='img-2'],
	#img-3:checked ~ .carousel-dots label[for='img-3'] {
		background-color: var(--pfc-white);
	}

	@media (max-width: 767px) {
		.slider-container {
			height: 420px;
		}

		.slide-text h1 {
			font-size: 32px;
			line-height: 40px;
		}

		.slide-text {
			padding: 30px 20px;
		}
	}

	/* ============================================================
	   LTO SECTION — Flavor in Bloom
	   ============================================================ */
	.lto-section {
		background-color: var(--pfc-black);
		padding: 48px 0 60px;
	}

	.lto-inner {
		max-width: 1280px;
		margin: 0 auto;
		padding: 0 24px;
	}

	.lto-section h2 {
		text-align: center;
		color: var(--pfc-white);
		margin-bottom: 32px;
	}

	@media (min-width: 992px) {
		.lto-section {
			background-color: #ffffff;
			padding-top: 0;
		}

		.lto-inner {
			max-width: 1300px;
			background-color: #ffffff;
			padding: 48px 24px 60px;
		}

		.lto-section h2 {
			color: var(--pfc-black);
		}
	}

	.food-category__list {
		display: flex;
		flex-direction: row;
		overflow-x: auto;
		gap: 20px;
		list-style: none;
		margin: 0;
		padding: 0 0 16px;
		-webkit-overflow-scrolling: touch;
		scrollbar-width: thin;
		scrollbar-color: var(--pfc-red) transparent;
	}

	.food-category__item {
		flex: 0 0 220px;
	}

	.food-items__item {
		background-color: #1a1a1a;
		border-radius: 4px;
		overflow: hidden;
		display: flex;
		flex-direction: column;
		height: 100%;
	}

	.food-item-img {
		width: 100%;
		aspect-ratio: 3 / 2;
		overflow: hidden;
	}

	.food-item-img img {
		width: 100%;
		height: 100%;
		object-fit: cover;
		display: block;
	}

	.food-items__title {
		font-family: var(--pfc-font-heading);
		font-size: 18px;
		font-weight: 700;
		color: var(--pfc-white);
		text-transform: uppercase;
		padding: 12px 12px 8px;
		margin: 0;
		flex: 1;
	}

	.food-items__footer {
		display: flex;
		flex-direction: column;
		gap: 8px;
		padding: 0 12px 16px;
		align-items: center;
	}

	.food-items__footer .btn {
		width: 100%;
		font-size: 14px;
		padding: 8px 16px;
		text-align: center;
	}

	.see-details {
		font-family: var(--pfc-font-body);
		font-size: 14px;
		font-weight: 700;
		color: var(--pfc-white);
		text-decoration: underline;
		text-underline-offset: 3px;
	}

	.see-details:hover {
		color: var(--pfc-red);
	}

	/* ============================================================
	   SECTION 2 — Wine Wednesday editorial
	   ============================================================ */
	.editorial-promo {
		background-color: var(--pfc-black);
		padding: 0;
	}

	.editorial-inner {
		display: grid;
		grid-template-columns: 1fr 1fr;
		min-height: 400px;
	}

	.editorial-img {
		overflow: hidden;
	}

	.editorial-img img {
		width: 100%;
		height: 100%;
		object-fit: cover;
		display: block;
	}

	.editorial-text {
		display: flex;
		flex-direction: column;
		justify-content: center;
		padding: 60px 48px;
		background-color: var(--pfc-black);
	}

	.editorial-text h2 {
		color: var(--pfc-white);
		margin-bottom: 16px;
	}

	.editorial-text p {
		font-size: 18px;
		font-weight: 500;
		line-height: 27px;
		color: var(--pfc-white);
		margin-bottom: 32px;
		max-width: 480px;
	}

	@media (max-width: 767px) {
		.editorial-inner {
			grid-template-columns: 1fr;
		}

		.editorial-text {
			padding: 40px 24px;
		}
	}

	/* ============================================================
	   SECTION 3 — Rewards (.celebration-container)
	   ============================================================ */
	.celebration-container {
		background-color: var(--pfc-white);
		padding: 60px 24px;
	}

	.celebration-inner {
		max-width: 1100px;
		margin: 0 auto;
		display: grid;
		grid-template-columns: auto 1fr;
		gap: 48px;
		align-items: center;
	}

	.signup-img img {
		width: 240px;
		height: auto;
		display: block;
	}

	.text-block {
		display: flex;
		flex-direction: column;
		gap: 12px;
	}

	.text-block h3.text-black {
		font-family: var(--pfc-font-heading);
		font-size: 36px;
		font-weight: 700;
		line-height: 1.4;
		text-transform: uppercase;
		color: var(--pfc-black);
		margin: 0;
	}

	.text-block p.text-black {
		font-size: 18px;
		font-weight: 500;
		line-height: 27px;
		color: var(--pfc-black);
		max-width: 560px;
		margin: 0;
	}

	.fine-print {
		font-size: 13px !important;
		color: #555 !important;
	}

	@media (max-width: 767px) {
		.celebration-inner {
			grid-template-columns: 1fr;
			text-align: center;
		}

		.signup-img img {
			width: 160px;
			margin: 0 auto;
		}
	}

</style>
