import { render } from 'vitest-browser-svelte';
import { expect, test, describe } from 'vitest';
import Page from './+page.svelte';
import type { LtoSectionDto, LtoItemDto } from '$lib/types/api';

const mockSection: LtoSectionDto = {
	id: 1,
	isEnabled: true,
	imagePosition: 'above',
	title: 'Flavor in Bloom Menu',
	subheadLine1: 'Celebrate the season.',
	subheadLine2: 'Fresh flavors.',
	updatedAt: '2025-01-01T00:00:00Z'
};

function makeItem(i: number): LtoItemDto {
	return {
		id: i,
		sortOrder: i,
		isEnabled: true,
		name: `Dish ${i}`,
		imageUrl: `/images/dish-${i}.jpg`,
		orderNowUrl: 'https://order.pfchangs.com/',
		seeDetailsUrl: '/menu',
		updatedAt: '2025-01-01T00:00:00Z'
	};
}

const mockData = {
	section: mockSection,
	items: Array.from({ length: 8 }, (_, i) => makeItem(i + 1))
};

describe('LTO admin page', () => {
	test('renders page heading', async () => {
		const screen = render(Page, { props: { data: mockData as any, form: null } });
		await expect.element(screen.getByText('Home - LTO Section')).toBeVisible();
	});

	test('renders section visibility toggle', async () => {
		const screen = render(Page, { props: { data: mockData as any, form: null } });
		await expect.element(screen.getByText('Section Visibility')).toBeVisible();
	});

	test('section title input has current value', async () => {
		const screen = render(Page, { props: { data: mockData as any, form: null } });
		await expect
			.element(screen.getByRole('textbox', { name: /Section Title/ }))
			.toHaveValue('Flavor in Bloom Menu');
	});

	test('subhead line 1 textarea has current value', async () => {
		const screen = render(Page, { props: { data: mockData as any, form: null } });
		await expect
			.element(screen.getByRole('textbox', { name: /Subhead.*Line 1/ }))
			.toHaveValue('Celebrate the season.');
	});

	test('subhead line 2 textarea has current value', async () => {
		const screen = render(Page, { props: { data: mockData as any, form: null } });
		await expect
			.element(screen.getByRole('textbox', { name: /Subhead.*Line 2/ }))
			.toHaveValue('Fresh flavors.');
	});

	test('renders 8 item tabs', async () => {
		const screen = render(Page, { props: { data: mockData as any, form: null } });
		for (let i = 1; i <= 8; i++) {
			await expect.element(screen.getByRole('tab', { name: new RegExp(`Item ${i}`) })).toBeInTheDocument();
		}
	});

	test('first tab is active by default', async () => {
		const screen = render(Page, { props: { data: mockData as any, form: null } });
		await expect.element(screen.getByRole('tab', { name: /Item 1/ })).toHaveClass('tab--active');
	});

	test('tab indicators show enabled state', async () => {
		const screen = render(Page, { props: { data: mockData as any, form: null } });
		await expect.element(screen.getByTitle('Enabled').first()).toBeVisible();
	});

	test('item name input has current value', async () => {
		const screen = render(Page, { props: { data: mockData as any, form: null } });
		await expect
			.element(screen.getByRole('textbox', { name: /Item Name/ }).first())
			.toHaveValue('Dish 1');
	});

	test('switching tabs activates the selected tab', async () => {
		const screen = render(Page, { props: { data: mockData as any, form: null } });
		const tab2 = screen.getByRole('tab', { name: /Item 2/ });
		await tab2.click();
		await expect.element(tab2).toHaveClass('tab--active');
	});

	test('save section header button is present', async () => {
		const screen = render(Page, { props: { data: mockData as any, form: null } });
		await expect
			.element(screen.getByRole('button', { name: /Save Section Header/ }))
			.toBeVisible();
	});

	test('add item button is present', async () => {
		const screen = render(Page, { props: { data: mockData as any, form: null } });
		await expect
			.element(screen.getByRole('button', { name: /Add Item/ }))
			.toBeVisible();
	});

	test('add item button disabled when at 15 items', async () => {
		const fullData = {
			...mockData,
			items: Array.from({ length: 15 }, (_, i) => makeItem(i + 1))
		};
		const screen = render(Page, { props: { data: fullData as any, form: null } });
		await expect
			.element(screen.getByRole('button', { name: /Add Item/ }))
			.toBeDisabled();
	});

	test('remove button present on each item panel', async () => {
		const screen = render(Page, { props: { data: mockData as any, form: null } });
		await expect
			.element(screen.getByRole('button', { name: /Remove/ }).first())
			.toBeVisible();
	});

	test('remove button disabled when at 3 items', async () => {
		const minData = {
			...mockData,
			items: Array.from({ length: 3 }, (_, i) => makeItem(i + 1))
		};
		const screen = render(Page, { props: { data: minData as any, form: null } });
		await expect
			.element(screen.getByRole('button', { name: /Remove/ }).first())
			.toBeDisabled();
	});

	test('save item button is present in active panel', async () => {
		const screen = render(Page, { props: { data: mockData as any, form: null } });
		await expect
			.element(screen.getByRole('button', { name: /Save Item/ }).first())
			.toBeVisible();
	});
});
