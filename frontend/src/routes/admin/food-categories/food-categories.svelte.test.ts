import { render } from 'vitest-browser-svelte';
import { expect, test, describe } from 'vitest';
import Page from './+page.svelte';
import type { FoodCategorySummaryDto } from '$lib/types/api';

function makeCategory(overrides: Partial<FoodCategorySummaryDto> = {}): FoodCategorySummaryDto {
	return {
		id: 1,
		name: 'Flavor in Bloom',
		slug: 'flavor-in-bloom-menu',
		isVisible: true,
		sortOrder: 1,
		...overrides
	};
}

const baseData = { categories: [makeCategory()] };
const emptyData = { categories: [] };

describe('Food Categories admin list page', () => {
	test('renders page heading', async () => {
		const screen = render(Page, { props: { data: baseData as any, form: null } });
		await expect.element(screen.getByText('Food Categories')).toBeVisible();
	});

	test('shows empty state when no categories', async () => {
		const screen = render(Page, { props: { data: emptyData as any, form: null } });
		await expect.element(screen.getByText(/No food categories yet/)).toBeVisible();
	});

	test('+ New Category link is present', async () => {
		const screen = render(Page, { props: { data: baseData as any, form: null } });
		const link = screen.getByRole('link', { name: /New Category/ });
		await expect.element(link).toBeVisible();
		await expect.element(link).toHaveAttribute('href', '/admin/food-categories/new');
	});

	test('renders category name with "Menu" appended', async () => {
		const screen = render(Page, { props: { data: baseData as any, form: null } });
		await expect.element(screen.getByText('Flavor in Bloom Menu')).toBeVisible();
	});

	test('renders /menu/{slug} slug', async () => {
		const screen = render(Page, { props: { data: baseData as any, form: null } });
		await expect.element(screen.getByText('/menu/flavor-in-bloom-menu')).toBeVisible();
	});

	test('renders sort order badge', async () => {
		const screen = render(Page, { props: { data: baseData as any, form: null } });
		await expect.element(screen.getByText('order 1')).toBeVisible();
	});

	test('no "Hidden" badge for visible category', async () => {
		const screen = render(Page, { props: { data: baseData as any, form: null } });
		await expect.element(screen.getByText('Hidden')).not.toBeInTheDocument();
	});

	test('"Hidden" badge shown for invisible category', async () => {
		const data = { categories: [makeCategory({ isVisible: false })] };
		const screen = render(Page, { props: { data: data as any, form: null } });
		await expect.element(screen.getByText('Hidden')).toBeVisible();
	});

	test('Edit link present per category', async () => {
		const screen = render(Page, { props: { data: baseData as any, form: null } });
		const link = screen.getByRole('link', { name: /Edit/ });
		await expect.element(link).toHaveAttribute('href', '/admin/food-categories/1');
	});

	test('Delete button present per category', async () => {
		const screen = render(Page, { props: { data: baseData as any, form: null } });
		await expect.element(screen.getByRole('button', { name: /Delete/ })).toBeVisible();
	});

	test('renders multiple categories', async () => {
		const data = {
			categories: [makeCategory({ id: 1, name: 'Lunch' }), makeCategory({ id: 2, name: 'Dinner' })]
		};
		const screen = render(Page, { props: { data: data as any, form: null } });
		await expect.element(screen.getByText('Lunch Menu')).toBeVisible();
		await expect.element(screen.getByText('Dinner Menu')).toBeVisible();
	});

	test('error alert shown when form has error', async () => {
		const screen = render(Page, {
			props: { data: baseData as any, form: { error: 'Delete failed.' } }
		});
		await expect.element(screen.getByText('Delete failed.')).toBeVisible();
	});
});
