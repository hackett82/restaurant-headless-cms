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

describe('Edit Food Category admin page', () => {
	test('renders category name as page heading', async () => {
		const screen = render(Page, { props: { data: baseData as any, form: null } });
		await expect.element(screen.getByText('Flavor in Bloom Menu')).toBeVisible();
	});

	test('back link points to food categories list', async () => {
		const screen = render(Page, { props: { data: baseData as any, form: null } });
		const link = screen.getByRole('link', { name: /Food Categories/ });
		await expect.element(link).toHaveAttribute('href', '/admin/food-categories');
	});

	test('Category Name input has existing value', async () => {
		const screen = render(Page, { props: { data: baseData as any, form: null } });
		await expect
			.element(screen.getByRole('textbox', { name: /Category Name/ }))
			.toHaveValue('Flavor in Bloom');
	});

	test('URL Slug input has existing value', async () => {
		const screen = render(Page, { props: { data: baseData as any, form: null } });
		await expect
			.element(screen.getByRole('textbox', { name: /URL Slug/ }))
			.toHaveValue('flavor-in-bloom-menu');
	});

	test('Page Description textarea has existing value', async () => {
		const screen = render(Page, { props: { data: baseData as any, form: null } });
		await expect
			.element(screen.getByRole('textbox', { name: /Page Description/ }))
			.toHaveValue('Celebrate the season.');
	});

	test('Save Category button is present', async () => {
		const screen = render(Page, { props: { data: baseData as any, form: null } });
		await expect.element(screen.getByRole('button', { name: /Save Category/ })).toBeVisible();
	});

	test('"Category saved." success alert shown on success', async () => {
		const screen = render(Page, {
			props: { data: baseData as any, form: { action: 'category', success: true } }
		});
		await expect.element(screen.getByText('Category saved.')).toBeVisible();
	});

	test('category error alert shown on failure', async () => {
		const screen = render(Page, {
			props: { data: baseData as any, form: { action: 'category', error: 'Slug taken.' } }
		});
		await expect.element(screen.getByText('Slug taken.')).toBeVisible();
	});

	test('Food Items section shows item count', async () => {
		const screen = render(Page, { props: { data: baseData as any, form: null } });
		await expect.element(screen.getByText(/Food Items \(2\)/)).toBeVisible();
	});

	test('"+ Add Item" button is present', async () => {
		const screen = render(Page, { props: { data: baseData as any, form: null } });
		await expect.element(screen.getByRole('button', { name: /Add Item/ })).toBeVisible();
	});

	test('clicking "+ Add Item" reveals the add form', async () => {
		const screen = render(Page, { props: { data: baseData as any, form: null } });
		await screen.getByRole('button', { name: /Add Item/ }).click();
		await expect.element(screen.getByText('New Item')).toBeVisible();
	});

	test('"Add Item" button text toggles to "− Cancel" when open', async () => {
		const screen = render(Page, { props: { data: baseData as any, form: null } });
		await screen.getByRole('button', { name: /Add Item/ }).click();
		await expect.element(screen.getByRole('button', { name: /Cancel/ })).toBeVisible();
	});

	test('item names are rendered in the list', async () => {
		const screen = render(Page, { props: { data: baseData as any, form: null } });
		await expect.element(screen.getByText('Dish 1')).toBeVisible();
		await expect.element(screen.getByText('Dish 2')).toBeVisible();
	});

	test('Edit button present per item', async () => {
		const screen = render(Page, { props: { data: baseData as any, form: null } });
		await expect
			.element(screen.getByRole('button', { name: /^Edit$/ }).first())
			.toBeVisible();
	});

	test('Delete button present per item', async () => {
		const screen = render(Page, { props: { data: baseData as any, form: null } });
		await expect
			.element(screen.getByRole('button', { name: /^Delete$/ }).first())
			.toBeVisible();
	});

	test('clicking Edit reveals the inline item form', async () => {
		const screen = render(Page, { props: { data: baseData as any, form: null } });
		await screen.getByRole('button', { name: /^Edit$/ }).first().click();
		await expect.element(screen.getByRole('button', { name: /Save Item/ }).first()).toBeVisible();
	});

	test('item badges shown for dietary flags', async () => {
		const data = {
			category: makeCategory({
				items: [makeItem(1, { isSpicy: true, isVegetarian: true, isNew: true })]
			})
		};
		const screen = render(Page, { props: { data: data as any, form: null } });
		await expect.element(screen.getByText('Spicy')).toBeVisible();
		await expect.element(screen.getByText('Veg')).toBeVisible();
		await expect.element(screen.getByText('NEW')).toBeVisible();
	});

	test('"Hidden" badge shown for hidden item', async () => {
		const data = {
			category: makeCategory({ items: [makeItem(1, { isVisible: false })] })
		};
		const screen = render(Page, { props: { data: data as any, form: null } });
		await expect.element(screen.getByText('Hidden', { exact: true })).toBeVisible();
	});

	test('empty state shown when category has no items', async () => {
		const data = { category: makeCategory({ items: [] }) };
		const screen = render(Page, { props: { data: data as any, form: null } });
		await expect.element(screen.getByText(/No items yet/)).toBeVisible();
	});

	test('"Item saved." alert shown when item update succeeds', async () => {
		const screen = render(Page, {
			props: {
				data: baseData as any,
				form: { action: 'updateItem', itemId: 1, success: true }
			}
		});
		await screen.getByRole('button', { name: /^Edit$/ }).first().click();
		await expect.element(screen.getByText('Item saved.')).toBeVisible();
	});

	test('Description textarea is present in the item edit form', async () => {
		const screen = render(Page, { props: { data: baseData as any, form: null } });
		await screen.getByRole('button', { name: /^Edit$/ }).first().click();
		await expect.element(screen.getByRole('textbox', { name: /^Description/ }).first()).toBeVisible();
	});

	test('Description textarea initialises with the item existing description', async () => {
		const data = {
			category: makeCategory({ items: [makeItem(1, { description: 'Crispy and delicious.' }), makeItem(2)] })
		};
		const screen = render(Page, { props: { data: data as any, form: null } });
		await screen.getByRole('button', { name: /^Edit$/ }).first().click();
		await expect
			.element(screen.getByRole('textbox', { name: /^Description/ }).first())
			.toHaveValue('Crispy and delicious.');
	});

	test('Visible checkbox is checked for a visible item', async () => {
		const screen = render(Page, { props: { data: baseData as any, form: null } });
		await screen.getByRole('button', { name: /^Edit$/ }).first().click();
		await expect.element(screen.getByRole('checkbox', { name: 'Visible' }).first()).toBeChecked();
	});

	test('Visible checkbox is unchecked for a hidden item', async () => {
		const data = { category: makeCategory({ items: [makeItem(1, { isVisible: false }), makeItem(2)] }) };
		const screen = render(Page, { props: { data: data as any, form: null } });
		await screen.getByRole('button', { name: /^Edit$/ }).first().click();
		await expect.element(screen.getByRole('checkbox', { name: 'Visible' }).first()).not.toBeChecked();
	});

	test('isVisible hidden field has value "true" for a visible item', async () => {
		const screen = render(Page, { props: { data: baseData as any, form: null } });
		await screen.getByRole('button', { name: /^Edit$/ }).first().click();
		const hidden = screen.container.querySelector<HTMLInputElement>(
			'form[action="?/updateItem"] input[type="hidden"][name="isVisible"]'
		);
		expect(hidden?.value).toBe('true');
	});

	test('unchecking Visible checkbox sets hidden isVisible field to "false"', async () => {
		const screen = render(Page, { props: { data: baseData as any, form: null } });
		await screen.getByRole('button', { name: /^Edit$/ }).first().click();
		await screen.getByRole('checkbox', { name: 'Visible' }).first().click();
		const hidden = screen.container.querySelector<HTMLInputElement>(
			'form[action="?/updateItem"] input[type="hidden"][name="isVisible"]'
		);
		expect(hidden?.value).toBe('false');
	});
});
