<script lang="ts">
	import PageMeta from '$lib/components/ui/PageMeta.svelte';
	import type { FoodItemDto } from '$lib/types/api';
	import type { PageData } from './+page.server';

	let { data }: { data: PageData } = $props();

	const category = $derived(data.category);
	const pageTitle = $derived(`${category.name} Menu`);
	const hasRawItems = $derived(category.items.some((i: FoodItemDto) => i.isRawItem));
	const hasGfoItems = $derived(category.items.some((i: FoodItemDto) => i.hasGlutenFreeOption));
	const hasSpicyItems = $derived(category.items.some((i: FoodItemDto) => i.isSpicy));
	const hasVegItems = $derived(category.items.some((i: FoodItemDto) => i.isVegetarian));
	const hasNewItems = $derived(category.items.some((i: FoodItemDto) => i.isNew));

	const DEFAULT_OLO_URL = 'https://pfchangsmenu.olo.com/';
</script>

<PageMeta
	title="P.F. Chang's | {pageTitle}"
	description={category.description ?? `View the ${pageTitle} at P.F. Chang's.`}
	canonical="https://www.pfchangs.com/menu/{category.slug}"
/>

<div class="page-wrapper">
	<nav class="breadcrumbs" aria-label="breadcrumb">
		<ol class="breadcrumbs__list">
			<li class="breadcrumbs__item">
				<a href="/" class="breadcrumbs__link">P.F. Chang's</a>
			</li>
			<li class="breadcrumbs__item">
				<a href="/menu" class="breadcrumbs__link">Menu</a>
			</li>
			<li class="breadcrumbs__item active">
				{pageTitle}
			</li>
		</ol>
	</nav>

	<h1 class="food-category__title">{pageTitle}</h1>

	{#if category.description}
		<p class="px-4">{category.description}</p>
	{/if}

	<ul class="food-items__list menu-list">
		{#each category.items as item (item.id)}
			<li class="food-items__item">
				{#if item.imageUrl}
					<img
						src={item.imageUrl}
						alt={item.name}
						class="food-item-img"
						loading="lazy"
					/>
				{:else}
					<div class="food-item-img food-item-img--placeholder"></div>
				{/if}

				<div class="food-items__footer">
					<h3 class="food-items__title">
						{item.name}{item.isRawItem ? '*' : ''}
					</h3>

					{#if item.isNew || item.isSpicy || item.isVegetarian || item.hasGlutenFreeOption}
						<div class="food-icons">
							{#if item.isNew}
								<span class="food-icon food-icon--new" title="New">NEW</span>
							{/if}
							{#if item.isSpicy}
								<span class="food-icon food-icon--spicy" title="Spicy">🌶</span>
							{/if}
							{#if item.isVegetarian}
								<span class="food-icon food-icon--veg" title="Vegetarian">🌿</span>
							{/if}
							{#if item.hasGlutenFreeOption}
								<span class="food-icon food-icon--gfo" title="Gluten-free option available">GFO</span>
							{/if}
						</div>
					{/if}

					<div class="food-items__actions">
						<a
							href={item.oloUrl ?? DEFAULT_OLO_URL}
							class="btn button--solid-default"
							target="_blank"
							rel="noopener noreferrer"
						>
							Order Now
						</a>
						{#if item.slug}
							<a
								href="/menu/{category.slug}/{item.slug}"
								class="btn button--solid-white"
							>
								See Details
							</a>
						{/if}
					</div>
				</div>
			</li>
		{/each}
	</ul>

	{#if hasNewItems || hasSpicyItems || hasVegItems || hasGfoItems}
		<ul class="food-legend">
			{#if hasNewItems}
				<li class="food-legend__item text-black">
					<span class="food-legend__icon food-icon--new">NEW</span>
				</li>
			{/if}
			{#if hasSpicyItems}
				<li class="food-legend__item text-black">
					<span class="food-legend__icon">🌶</span> Spicy
				</li>
			{/if}
			{#if hasVegItems}
				<li class="food-legend__item text-black">
					<span class="food-legend__icon">🌿</span> Vegetarian
				</li>
			{/if}
			{#if hasGfoItems}
				<li class="food-legend__item text-black">
					<span class="food-legend__icon food-icon--gfo">GFO</span>
					Gluten-free option available upon request
				</li>
			{/if}
		</ul>
	{/if}

	{#if hasRawItems}
		<p class="food-legend__text">
			*These items are cooked to order and may be served raw or undercooked. Consuming raw or
			undercooked meats, poultry, seafood, shellfish or eggs may increase your risk of food borne
			illness.
		</p>
	{/if}

	<div class="back-to-menu">
		<a href="/menu" class="food-details__back-link text-white text-underline">
			Back to Main Menu
		</a>
	</div>

	{#if hasGfoItems}
		<p class="disclaimer text-center">
			**Gluten-free items are made with gluten-free ingredients and prepared following gluten-free
			procedures. While we take steps to avoid cross-contact, please tell our team about any allergy
			or sensitivity.
		</p>
	{/if}
</div>

<style>
	.page-wrapper {
		max-width: 1200px;
		margin: 0 auto;
		padding: 0 16px 80px;
	}

	/* ── Breadcrumb ── */
	.breadcrumbs {
		padding: 12px 0;
	}

	.breadcrumbs__list {
		list-style: none;
		margin: 0;
		padding: 0;
		display: flex;
		flex-wrap: wrap;
		align-items: center;
		gap: 4px;
		font-size: 14px;
	}

	.breadcrumbs__item {
		display: flex;
		align-items: center;
		color: #555;
	}

	.breadcrumbs__item + .breadcrumbs__item::before {
		content: '›';
		margin-right: 4px;
		color: #999;
	}

	.breadcrumbs__item.active {
		color: #111;
		font-weight: 600;
	}

	.breadcrumbs__link {
		color: var(--pfc-red, #a6262f);
		text-decoration: none;
	}

	.breadcrumbs__link:hover {
		text-decoration: underline;
	}

	/* ── Page heading ── */
	.food-category__title {
		font-family: var(--pfc-font-heading, 'Winsel Variable', serif);
		font-size: 24px;
		font-weight: 900;
		line-height: 28.8px;
		text-transform: uppercase;
		color: #000;
		margin: 20px 0 10px;
		padding-bottom: 8px;
		border-bottom: 2px solid var(--pfc-red, #a6262f);
	}

	/* ── Description ── */
	.px-4 {
		text-align: center;
		font-size: 18px;
		font-weight: 500;
		line-height: 27px;
		color: #000;
		margin: 12px auto 24px;
		max-width: 720px;
	}

	/* ── Items grid ── */
	.food-items__list {
		list-style: none;
		margin: 0;
		padding: 0;
		display: flex;
		flex-wrap: wrap;
	}

	.food-items__item {
		margin: 0 15px 20px;
		border-radius: 5px;
		background: #fff;
		overflow: hidden;
		width: 260px;
	}

	.food-item-img {
		display: block;
		width: 100%;
		height: 175px;
		object-fit: cover;
	}

	.food-item-img--placeholder {
		background: #e4e4e7;
	}

	.food-items__footer {
		padding: 8px;
	}

	.food-items__title {
		font-family: var(--pfc-font-body, 'Avenir Next Condensed', sans-serif);
		font-size: 16px;
		font-weight: 700;
		line-height: 19.2px;
		color: #000;
		margin: 0 0 6px;
	}

	/* ── Dietary icons ── */
	.food-icons {
		display: flex;
		gap: 6px;
		margin-bottom: 8px;
		flex-wrap: wrap;
		align-items: center;
	}

	.food-icon {
		font-size: 13px;
		font-weight: 700;
	}

	.food-icon--new {
		color: var(--pfc-red, #a6262f);
		font-size: 11px;
		letter-spacing: 0.05em;
	}

	.food-icon--gfo {
		color: #555;
		font-size: 11px;
		font-weight: 700;
	}

	/* ── Action buttons ── */
	.food-items__actions {
		display: flex;
		gap: 6px;
		flex-wrap: wrap;
	}

	.btn {
		display: inline-flex;
		align-items: center;
		justify-content: center;
		font-family: var(--pfc-font-body, 'Avenir Next Condensed', sans-serif);
		font-size: 14px;
		font-weight: 600;
		border-radius: 4px;
		padding: 8px 12px;
		text-decoration: none;
		cursor: pointer;
		border: 1px solid transparent;
		white-space: nowrap;
	}

	.button--solid-default {
		background: #ededed;
		color: #000;
		border-color: #ededed;
	}

	.button--solid-default:hover {
		background: #d4d4d4;
	}

	.button--solid-white {
		background: transparent;
		color: #000;
		border-color: #ccc;
	}

	.button--solid-white:hover {
		background: #f4f4f5;
	}

	/* ── Legend ── */
	.food-legend {
		list-style: none;
		margin: 16px 0 8px;
		padding: 0;
		display: flex;
		flex-wrap: wrap;
		gap: 16px;
		justify-content: center;
		font-size: 15px;
	}

	.food-legend__item {
		display: flex;
		align-items: center;
		gap: 6px;
	}

	.food-legend__icon.food-icon--new {
		font-size: 11px;
		font-weight: 700;
		color: var(--pfc-red, #a6262f);
	}

	.food-legend__icon.food-icon--gfo {
		font-size: 11px;
		font-weight: 700;
		color: #555;
	}

	/* ── Disclaimer text ── */
	.food-legend__text,
	.disclaimer {
		font-size: 16px;
		font-weight: 500;
		font-style: italic;
		text-align: center;
		color: #000;
		margin: 8px auto;
		max-width: 800px;
		line-height: 1.5;
	}

	/* ── Back to Menu strip ── */
	.back-to-menu {
		background: var(--pfc-red, #a6262f);
		text-align: center;
		margin: 24px 0 0;
	}

	.food-details__back-link {
		display: inline-block;
		padding: 12px 24px;
		color: #fff;
		text-decoration: underline;
		font-weight: 600;
		font-size: 16px;
	}

	.food-details__back-link:hover {
		opacity: 0.9;
	}

	/* ── Responsive ── */
	@media (min-width: 992px) {
		.food-category__title {
			font-size: 36px;
			line-height: 43px;
		}

		.food-items__item {
			width: 280px;
		}

		.food-item-img {
			height: 185px;
		}
	}

	@media (max-width: 600px) {
		.food-items__list {
			justify-content: center;
		}

		.food-items__item {
			width: 100%;
			max-width: 340px;
			margin: 0 0 16px;
		}

		.food-item-img {
			height: 200px;
		}
	}
</style>
