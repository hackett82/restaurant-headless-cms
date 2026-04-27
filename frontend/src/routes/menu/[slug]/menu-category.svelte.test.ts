import { render } from 'vitest-browser-svelte';
import { expect, test, describe } from 'vitest';
import Page from './+page.svelte';
import type { FoodCategoryDto, FoodItemDto } from '$lib/types/api';

function makeItem(id: number, overrides: Partial<FoodItemDto> = {}): FoodItemDto {
	return {
		id,
		foodCategoryId: 1,
		name: `Dish ${id}`,
		slug: `dish-${id}`,
		description: null,
		imageUrl: `/images/dish-${id}.jpg`,
		isSpicy: false,
		isVegetarian: false,
		hasGlutenFreeOption: false,
		isNew: false,
		isRawItem: false,
		oloUrl: null,
		sortOrder: id,
		isVisible: true,
		updatedAt: '2026-01-01T00:00:00Z',
		...overrides
	};
}

function makeCategory(overrides: Partial<FoodCategoryDto> = {}): FoodCategoryDto {
	return {
		id: 1,
		name: 'Flavor in Bloom',
		slug: 'flavor-in-bloom-menu',
		description: 'Celebrate the season.',
		isVisible: true,
		sortOrder: 1,
		items: [makeItem(1), makeItem(2)],
		...overrides
	};
}

const baseData = { category: makeCategory() };

describe('Public menu category page', () => {
	test('renders h1 with category name + "Menu"', async () => {
		const screen = render(Page, { props: { data: baseData as any } });
		await expect.element(screen.getByRole('heading', { level: 1 })).toHaveTextContent('Flavor in Bloom Menu');
	});

	test('renders breadcrumb with P.F. Chang\'s link', async () => {
		const screen = render(Page, { props: { data: baseData as any } });
		const link = screen.getByRole('link', { name: "P.F. Chang's" });
		await expect.element(link).toHaveAttribute('href', '/');
	});

	test('renders breadcrumb with Menu link', async () => {
		const screen = render(Page, { props: { data: baseData as any } });
		const link = screen.getByRole('link', { name: 'Menu', exact: true });
		await expect.element(link).toHaveAttribute('href', '/menu');
	});

	test('description paragraph is rendered', async () => {
		const screen = render(Page, { props: { data: baseData as any } });
		await expect.element(screen.getByText('Celebrate the season.')).toBeVisible();
	});

	test('no description rendered when null', async () => {
		const data = { category: makeCategory({ description: null }) };
		const screen = render(Page, { props: { data: data as any } });
		await expect.element(screen.getByText('Celebrate the season.')).not.toBeInTheDocument();
	});

	test('renders item names', async () => {
		const screen = render(Page, { props: { data: baseData as any } });
		await expect.element(screen.getByText('Dish 1')).toBeVisible();
		await expect.element(screen.getByText('Dish 2')).toBeVisible();
	});

	test('"Order Now" button links to default OLO URL when item has no oloUrl', async () => {
		const screen = render(Page, { props: { data: baseData as any } });
		const links = screen.getByRole('link', { name: 'Order Now' });
		await expect.element(links.first()).toHaveAttribute('href', 'https://pfchangsmenu.olo.com/');
	});

	test('"Order Now" button links to item oloUrl when present', async () => {
		const data = {
			category: makeCategory({ items: [makeItem(1, { oloUrl: 'https://olo.com/dish-1' })] })
		};
		const screen = render(Page, { props: { data: data as any } });
		await expect
			.element(screen.getByRole('link', { name: 'Order Now' }))
			.toHaveAttribute('href', 'https://olo.com/dish-1');
	});

	test('"See Details" link rendered when item has slug', async () => {
		const screen = render(Page, { props: { data: baseData as any } });
		await expect.element(screen.getByRole('link', { name: 'See Details' }).first()).toBeVisible();
	});

	test('"See Details" link not rendered when item slug is null', async () => {
		const data = {
			category: makeCategory({ items: [makeItem(1, { slug: null })] })
		};
		const screen = render(Page, { props: { data: data as any } });
		await expect.element(screen.getByRole('link', { name: 'See Details' })).not.toBeInTheDocument();
	});

	test('spicy icon shown for spicy items', async () => {
		const data = {
			category: makeCategory({ items: [makeItem(1, { isSpicy: true })] })
		};
		const screen = render(Page, { props: { data: data as any } });
		await expect.element(screen.getByTitle('Spicy')).toBeVisible();
	});

	test('GFO badge shown for items with hasGlutenFreeOption', async () => {
		const data = {
			category: makeCategory({ items: [makeItem(1, { hasGlutenFreeOption: true })] })
		};
		const screen = render(Page, { props: { data: data as any } });
		await expect.element(screen.getByTitle('Gluten-free option available')).toBeVisible();
	});

	test('NEW badge shown for new items', async () => {
		const data = {
			category: makeCategory({ items: [makeItem(1, { isNew: true })] })
		};
		const screen = render(Page, { props: { data: data as any } });
		await expect.element(screen.getByTitle('New')).toBeVisible();
	});

	test('raw item name suffixed with asterisk', async () => {
		const data = {
			category: makeCategory({ items: [makeItem(1, { isRawItem: true })] })
		};
		const screen = render(Page, { props: { data: data as any } });
		await expect.element(screen.getByText('Dish 1*')).toBeVisible();
	});

	test('legend not rendered when no dietary flags', async () => {
		const screen = render(Page, { props: { data: baseData as any } });
		await expect.element(screen.getByText('Gluten-free option available upon request')).not.toBeInTheDocument();
	});

	test('GFO legend entry shown when hasGfoItems', async () => {
		const data = {
			category: makeCategory({ items: [makeItem(1, { hasGlutenFreeOption: true })] })
		};
		const screen = render(Page, { props: { data: data as any } });
		await expect.element(screen.getByText(/Gluten-free option available upon request/)).toBeVisible();
	});

	test('raw disclaimer shown when hasRawItems', async () => {
		const data = {
			category: makeCategory({ items: [makeItem(1, { isRawItem: true })] })
		};
		const screen = render(Page, { props: { data: data as any } });
		await expect.element(screen.getByText(/cooked to order and may be served raw/)).toBeVisible();
	});

	test('GFO disclaimer shown when hasGfoItems', async () => {
		const data = {
			category: makeCategory({ items: [makeItem(1, { hasGlutenFreeOption: true })] })
		};
		const screen = render(Page, { props: { data: data as any } });
		await expect.element(screen.getByText(/gluten-free ingredients/)).toBeVisible();
	});

	test('"Back to Main Menu" link is present', async () => {
		const screen = render(Page, { props: { data: baseData as any } });
		const link = screen.getByRole('link', { name: 'Back to Main Menu' });
		await expect.element(link).toHaveAttribute('href', '/menu');
	});
});
