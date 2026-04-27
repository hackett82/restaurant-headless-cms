import { render } from 'vitest-browser-svelte';
import { expect, test, describe } from 'vitest';
import Page from './+page.svelte';

describe('New Food Category admin page', () => {
	test('renders page heading', async () => {
		const screen = render(Page, { props: { form: null } });
		await expect.element(screen.getByText('New Food Category')).toBeVisible();
	});

	test('back link points to food categories list', async () => {
		const screen = render(Page, { props: { form: null } });
		const link = screen.getByRole('link', { name: /Food Categories/ });
		await expect.element(link).toHaveAttribute('href', '/admin/food-categories');
	});

	test('Category Name input is present and empty by default', async () => {
		const screen = render(Page, { props: { form: null } });
		await expect.element(screen.getByRole('textbox', { name: /Category Name/ })).toHaveValue('');
	});

	test('URL Slug input is present and empty by default', async () => {
		const screen = render(Page, { props: { form: null } });
		await expect.element(screen.getByRole('textbox', { name: /URL Slug/ })).toHaveValue('');
	});

	test('Page Description textarea is present', async () => {
		const screen = render(Page, { props: { form: null } });
		await expect.element(screen.getByRole('textbox', { name: /Page Description/ })).toBeVisible();
	});

	test('Sort Order input defaults to 0', async () => {
		const screen = render(Page, { props: { form: null } });
		await expect.element(screen.getByRole('spinbutton', { name: /Sort Order/ })).toHaveValue(0);
	});

	test('isVisible toggle defaults to checked (visible)', async () => {
		const screen = render(Page, { props: { form: null } });
		await expect.element(screen.getByText('Visible')).toBeVisible();
	});

	test('Create Category submit button is present', async () => {
		const screen = render(Page, { props: { form: null } });
		await expect.element(screen.getByRole('button', { name: /Create Category/ })).toBeVisible();
	});

	test('Cancel link points to food categories list', async () => {
		const screen = render(Page, { props: { form: null } });
		const link = screen.getByRole('link', { name: /Cancel/ });
		await expect.element(link).toHaveAttribute('href', '/admin/food-categories');
	});

	test('error alert shown when form has error', async () => {
		const screen = render(Page, { props: { form: { error: 'Slug already taken.' } } });
		await expect.element(screen.getByText('Slug already taken.')).toBeVisible();
	});

	test('repopulates name from form data on validation failure', async () => {
		const screen = render(Page, { props: { form: { name: 'Dinner', slug: 'dinner-menu' } } });
		await expect.element(screen.getByRole('textbox', { name: /Category Name/ })).toHaveValue('Dinner');
	});

	test('repopulates slug from form data on validation failure', async () => {
		const screen = render(Page, { props: { form: { name: 'Dinner', slug: 'dinner-menu' } } });
		await expect.element(screen.getByRole('textbox', { name: /URL Slug/ })).toHaveValue('dinner-menu');
	});
});
