<script lang="ts">
	import PageMeta from '$lib/components/ui/PageMeta.svelte';
	import { buildWebsiteJsonLd } from '$lib/utils/jsonLd';
	import type { PageData } from './+page.server';

	let { data }: { data: PageData } = $props();

	const slides = $derived(data.carouselSlides);
	const ltoSection = $derived(data.ltoSection);
	const ltoItems = $derived(data.ltoItems);

	let ltoListEl: HTMLElement | null = $state(null);
	const LTO_SCROLL = 290; // card width (270) + margins (10×2 = 20)
	function ltoScrollPrev() { ltoListEl?.scrollBy({ left: -LTO_SCROLL, behavior: 'smooth' }); }
	function ltoScrollNext() { ltoListEl?.scrollBy({ left:  LTO_SCROLL, behavior: 'smooth' }); }

</script>

<PageMeta
	title="P.F. Chang's | Asian Inspired | Chinese Food Restaurant"
	description="P.F. Chang's brings Asian-inspired cuisine to life with fresh ingredients and bold flavors. Order online, find a location, or make a reservation today."
	canonical="https://pfchangs.com"
	ogImage="/og-default.jpg"
	jsonLd={buildWebsiteJsonLd()}
/>

<!-- ============================================================
     HERO CAROUSEL (pure-CSS radio carousel — up to 8 slides)
     ============================================================ -->
<section class="container slider-container">
	<div class="carousel" id="main-carousel">
		<ul class="slides">
			{#each slides as slide, i}
				{@const idx = i + 1}
				<input type="radio" name="radio-buttons" id="img-{idx}" checked={i === 0} />
				<li class="slide-container">
					<div class="slide-image" class:slide-video={!!slide.backgroundVideoUrl}>
						{#if slide.backgroundVideoUrl}
							<video
								src={slide.backgroundVideoUrl}
								autoplay
								loop
								muted
								playsinline
								aria-hidden="true"
							></video>
						{:else if slide.backgroundImageUrl}
							<img
								src={slide.backgroundImageUrl}
								alt={slide.heroHeadline ?? ''}
								class="hero-bg-img"
							/>
						{/if}
					</div>
					<div
						class="slide-text"
						class:slide-text--top-left={slide.textPlacement === 'TopLeft'}
						class:slide-text--top-center={slide.textPlacement === 'TopCenter' || !slide.textPlacement}
						class:slide-text--top-right={slide.textPlacement === 'TopRight'}
					>
						{#if slide.heroHeadline}<h1>{slide.heroHeadline}</h1>{/if}
						{#if slide.heroSubheading}<p>{slide.heroSubheading}</p>{/if}
						{#if slide.primaryCTAText || slide.secondaryCTAText}
							<div
								class="slide-btn-group"
								class:slide-btn--left={slide.buttonPlacement === 'Left'}
								class:slide-btn--center={slide.buttonPlacement === 'Center' || !slide.buttonPlacement}
								class:slide-btn--right={slide.buttonPlacement === 'Right'}
							>
								{#if slide.primaryCTAText}
									<a href={slide.primaryCTAUrl ?? '#'} class="hero-banner__button button button--solid-gold">
										{slide.primaryCTAText}
									</a>
								{/if}
								{#if slide.secondaryCTAText}
									<a href={slide.secondaryCTAUrl ?? '#'} class="hero-banner__button button button--solid-red">
										{slide.secondaryCTAText}
									</a>
								{/if}
							</div>
						{/if}
					</div>
				</li>
			{/each}

			<div class="carousel-dots">
				{#each slides as _, i}
					<label for="img-{i + 1}" class="carousel-dot"><span></span></label>
				{/each}
			</div>
		</ul>
	</div>
</section>

<!-- ============================================================
     SECTION 1 — Flavor in Bloom Menu (LTO card carousel)
     ============================================================ -->
{#if ltoSection.isEnabled}
<section class="lto-section">
	<div class="lto-inner">
		<div class="lto-header">
			<h2>{ltoSection.title}</h2>
			<div class="lto-header-rule"></div>
			<p class="lto-subhead">{ltoSection.subheadLine1}<br />{ltoSection.subheadLine2}</p>
		</div>
		<div class="lto-scroll-wrapper">
			<button class="lto-arrow lto-arrow--prev" onclick={ltoScrollPrev} aria-label="Scroll left">&#8249;</button>
			<ul class="food-category__list" bind:this={ltoListEl}>
				{#each ltoItems as item}
					<li class="food-category__item">
						<div class="food-items__item">
							{#if ltoSection.imagePosition === 'below'}
								<div class="food-items__footer">
									<a href={item.orderNowUrl ?? 'https://order.pfchangs.com/'} class="footer-btn footer-btn--order">
										<img src="/images/ui/rice-bowl.png" alt="" class="footer-btn-icon" />
										Order Now
									</a>
									<a href={item.seeDetailsUrl ?? '/menu'} class="footer-btn footer-btn--details">
										<img src="/images/ui/info.png" alt="" class="footer-btn-icon" />
										See Details
									</a>
								</div>
								<div class="food-item-img">
									<img src={item.imageUrl ?? ''} alt={item.name ?? ''} loading="lazy" />
								</div>
								<h3 class="food-items__title">{item.name}</h3>
							{:else}
								<div class="food-item-img">
									<img src={item.imageUrl ?? ''} alt={item.name ?? ''} loading="lazy" />
								</div>
								<h3 class="food-items__title">{item.name}</h3>
								<div class="food-items__footer">
									<a href={item.orderNowUrl ?? 'https://order.pfchangs.com/'} class="footer-btn footer-btn--order">
										<img src="/images/ui/rice-bowl.png" alt="" class="footer-btn-icon" />
										Order Now
									</a>
									<a href={item.seeDetailsUrl ?? '/menu'} class="footer-btn footer-btn--details">
										<img src="/images/ui/info.png" alt="" class="footer-btn-icon" />
										See Details
									</a>
								</div>
							{/if}
						</div>
					</li>
				{/each}
			</ul>
			<button class="lto-arrow lto-arrow--next" onclick={ltoScrollNext} aria-label="Scroll right">&#8250;</button>
		</div>
	</div>
</section>
{/if}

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

	/* Show the active slide via :checked ~ nth-child (supports up to 8 slides) */
	#img-1:checked ~ .slide-container:nth-child(2)  { display: block; }
	#img-2:checked ~ .slide-container:nth-child(4)  { display: block; }
	#img-3:checked ~ .slide-container:nth-child(6)  { display: block; }
	#img-4:checked ~ .slide-container:nth-child(8)  { display: block; }
	#img-5:checked ~ .slide-container:nth-child(10) { display: block; }
	#img-6:checked ~ .slide-container:nth-child(12) { display: block; }
	#img-7:checked ~ .slide-container:nth-child(14) { display: block; }
	#img-8:checked ~ .slide-container:nth-child(16) { display: block; }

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

	/* Text overlay — base */
	.slide-text {
		position: absolute;
		inset: 0;
		z-index: 9;
		padding: 48px 48px 64px;
		display: flex;
		flex-direction: column;
	}

	/* Text placement variants */
	.slide-text--top-left {
		justify-content: flex-start;
		align-items: flex-start;
		text-align: left;
		background: linear-gradient(to right, rgba(0, 0, 0, 0.6) 40%, transparent 80%);
	}

	.slide-text--top-center {
		justify-content: flex-start;
		align-items: center;
		text-align: center;
		background: linear-gradient(to bottom, rgba(0, 0, 0, 0.55) 0%, rgba(0, 0, 0, 0.2) 55%, transparent 100%);
	}

	.slide-text--top-right {
		justify-content: flex-start;
		align-items: flex-end;
		text-align: right;
		background: linear-gradient(to left, rgba(0, 0, 0, 0.6) 40%, transparent 80%);
	}

	/* Button group — pushed to bottom, placement controls horizontal alignment */
	.slide-btn-group {
		margin-top: auto;
		display: flex;
		flex-direction: column;
		gap: 10px;
		padding-bottom: 28px;
	}

	.slide-btn--left  { align-self: flex-start; }
	.slide-btn--center { align-self: center; }
	.slide-btn--right  { align-self: flex-end; }

	.slide-text h1 {
		font-size: 50px;
		font-weight: 900;
		line-height: 60px;
		color: var(--pfc-white);
		margin-bottom: 12px;
		max-width: 700px;
	}

	.slide-text p {
		font-size: 18px;
		font-weight: 500;
		line-height: 27px;
		color: var(--pfc-white);
		max-width: 700px;
		margin-bottom: 20px;
	}

	.hero-banner__button {
		min-width: 220px;
		text-align: center;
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

	/* Active dot (supports up to 8 slides) */
	#img-1:checked ~ .carousel-dots label[for='img-1'],
	#img-2:checked ~ .carousel-dots label[for='img-2'],
	#img-3:checked ~ .carousel-dots label[for='img-3'],
	#img-4:checked ~ .carousel-dots label[for='img-4'],
	#img-5:checked ~ .carousel-dots label[for='img-5'],
	#img-6:checked ~ .carousel-dots label[for='img-6'],
	#img-7:checked ~ .carousel-dots label[for='img-7'],
	#img-8:checked ~ .carousel-dots label[for='img-8'] {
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
		background-color: #ffffff;
		padding: 48px 0 60px;
	}

	.lto-inner {
		max-width: 1280px;
		margin: 0 auto;
		padding: 0 24px;
	}

	.lto-header {
		max-width: 1140px;
		min-height: 142px;
	}

	.lto-section h2 {
		font-family: 'Avenir Next Condensed', 'Avenir Next', 'Avenir', 'Nunito Sans', sans-serif;
		font-size: 36px;
		text-align: left;
		color: var(--pfc-black);
		margin-bottom: 0;
		text-transform: uppercase;
	}

	.lto-header-rule {
		width: 100%;
		height: 3px;
		background-color: var(--pfc-red);
		margin-top: 0;
		margin-bottom: 16px;
	}

	.lto-subhead {
		font-size: 15px;
		line-height: 1.5;
		color: #444;
		margin-bottom: 16px;
		margin-top: 0;
		padding: 0 24px;
		border: 0;
		text-align: center;
	}

	@media (min-width: 992px) {
		.lto-section {
			padding-top: 0;
		}

		.lto-inner {
			max-width: 1300px;
			padding: 48px 24px 60px;
		}
	}

	/* Arrow scroll wrapper */
	.lto-scroll-wrapper {
		position: relative;
		display: flex;
		align-items: center;
		gap: 8px;
	}

	.lto-arrow {
		flex: 0 0 auto;
		background: transparent;
		border: none;
		color: #333;
		font-size: 48px;
		line-height: 1;
		cursor: pointer;
		padding: 0 4px;
		opacity: 0.7;
		transition: opacity 0.15s;
		user-select: none;
	}

	.lto-arrow:hover { opacity: 1; }

	.food-category__list {
		display: flex;
		flex-direction: row;
		overflow-x: auto;
		gap: 0;
		list-style: none;
		margin: 0;
		padding: 0;
		-webkit-overflow-scrolling: touch;
		/* hide scrollbar in all browsers */
		scrollbar-width: none;
	}

	.food-category__list::-webkit-scrollbar { display: none; }

	.food-category__item {
		flex: 0 0 220px;
		margin: 0 10px 35px;
	}

	@media (min-width: 992px) {
		.food-category__item {
			flex: 0 0 270px;
			margin: 0 10px 35px;
		}
	}

	.food-items__item {
		background-color: #ffffff;
		border: 1px solid #e0e0e0;
		border-radius: 4px;
		overflow: hidden;
		display: flex;
		flex-direction: column;
		width: 100%;
	}

	@media (min-width: 992px) {
		.food-items__item {
			width: 270px;
			height: 298px;
		}
	}

	.food-item-img {
		width: 100%;
		aspect-ratio: 3 / 2;
		overflow: hidden;
		flex-shrink: 0;
	}

	@media (min-width: 992px) {
		.food-item-img {
			width: 270px;
			height: 212px;
			aspect-ratio: unset;
		}
	}

	.food-item-img img {
		width: 100%;
		height: 100%;
		object-fit: cover;
		display: block;
	}

	.food-items__title {
		font-family: var(--pfc-font-heading);
		font-size: 13px;
		font-weight: 700;
		color: var(--pfc-black);
		text-transform: uppercase;
		padding: 0 10px;
		margin: 0;
		height: 35px;
		display: flex;
		align-items: center;
		overflow: hidden;
		white-space: nowrap;
		text-overflow: ellipsis;
	}

	.food-items__footer {
		display: flex;
		flex-direction: row;
		align-items: center;
		justify-content: space-between;
		height: 51px;
		padding: 0 12px;
		border-top: 1px solid #e0e0e0;
		gap: 4px;
	}

	.footer-btn {
		display: inline-flex;
		align-items: center;
		justify-content: center;
		gap: 6px;
		width: 138px;
		height: 38px;
		padding: 6px 12px;
		border: 1px solid #d0d0d0;
		border-radius: 0;
		font-family: var(--pfc-font-body);
		font-size: 13px;
		font-weight: 700;
		text-align: center;
		text-decoration: none;
		white-space: nowrap;
		box-sizing: border-box;
		color: var(--pfc-black);
	}

	.footer-btn-icon {
		width: 18px;
		height: 18px;
		object-fit: contain;
		flex-shrink: 0;
	}

	.footer-btn--order {
		background-color: rgb(238, 238, 238);
	}

	.footer-btn--order:hover {
		background-color: #d5d5d5;
	}

	.footer-btn--details {
		background-color: #ffffff;
	}

	.footer-btn--details:hover {
		color: var(--pfc-red);
		border-color: var(--pfc-red);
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
