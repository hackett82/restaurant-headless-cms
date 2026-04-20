import { render, screen } from '@testing-library/svelte';
import { expect, test, describe } from 'vitest';
import Page from './+page.svelte';

const mockSection = {
	id: 1,
	title: 'Flavor in Bloom Menu',
	subheadLine1: 'Celebrate the season.',
	subheadLine2: 'Fresh flavors.',
	updatedAt: '2025-01-01T00:00:00Z'
};

const makeItem = (i: number) => ({
	id: i,
	sortOrder: i,
	isEnabled: true,
	name: `Dish ${i}`,
	imageUrl: `/images/dish-${i}.jpg`,
	orderNowUrl: 'https://order.pfchangs.com/',
	seeDetailsUrl: '/menu',
	updatedAt: '2025-01-01T00:00:00Z'
});

const mockData = {
	section: mockSection,
	items: Array.from({ length: 8 }, (_, i) => makeItem(i + 1))
};

describe('LTO admin page', () => {
	test('renders the page meta title', async () => {
		render(Page, { props: { data: mockData as any, form: null } });
		await expect.element(screen.getByText('Home - LTO Section')).toBeVisible();
	});

	test('renders the section header form inputs', async () => {
		render(Page, { props: { data: mockData as any, form: null } });
		await expect
			.element(screen.getByRole('textbox', { name: /Section Title/ }).first())
			.toHaveValue('Flavor in Bloom Menu');
	});

	test('renders subhead line 1 textarea', async () => {
		render(Page, { props: { data: mockData as any, form: null } });
		await expect
			.element(screen.getByRole('textbox', { name: /Subhead.*Line 1/ }).first())
			.toHaveValue('Celebrate the season.');
	});

	test('renders subhead line 2 textarea', async () => {
		render(Page, { props: { data: mockData as any, form: null } });
		await expect
			.element(screen.getByRole('textbox', { name: /Subhead.*Line 2/ }).first())
			.toHaveValue('Fresh flavors.');
	});

	test('renders 8 item tabs', async () => {
		render(Page, { props: { data: mockData as any, form: null } });
		const tabs = screen.getAllByRole('tab');
		await expect.element(tabs[0]).toBeVisible();
		tabs.should ? undefined : expect(tabs).toHaveLength(8);
	});

	test('first tab is active by default', async () => {
		render(Page, { props: { data: mockData as any, form: null } });
		const tab1 = screen.getByRole('tab', { name: /Item 1/ });
		await expect.element(tab1).toHaveClass('tab--active');
	});

	test('tab indicators show enabled state', async () => {
		render(Page, { props: { data: mockData as any, form: null } });
		const indicators = screen.getAllByTitle('Enabled');
		await expect.element(indicators[0]).toBeVisible();
	});

	test('item name input is rendered for first item', async () => {
		render(Page, { props: { data: mockData as any, form: null } });
		await expect
			.element(screen.getByRole('textbox', { name: /Item Name/ }).first())
			.toHaveValue('Dish 1');
	});

	test('switching tabs activates the selected tab', async () => {
		render(Page, { props: { data: mockData as any, form: null } });
		const tab2 = screen.getByRole('tab', { name: /Item 2/ });
		await tab2.click();
		await expect.element(tab2).toHaveClass('tab--active');
	});

	test('save section header button is present', async () => {
		render(Page, { props: { data: mockData as any, form: null } });
		await expect
			.element(screen.getByRole('button', { name: /Save Section Header/ }))
			.toBeVisible();
	});

	test('save item button is present in active panel', async () => {
		render(Page, { props: { data: mockData as any, form: null } });
		await expect
			.element(screen.getByRole('button', { name: /Save Item/ }).first())
			.toBeVisible();
	});
});
