import { render } from 'vitest-browser-svelte';
import { expect, test, describe } from 'vitest';
import Page from './+page.svelte';

const layoutBase = { user: null, authProvider: null, previewMode: false };

const localOnlyData = {
	...layoutBase,
	authConfig: { localAuthEnabled: true, provider: 'Local', entra: null },
	redirectTo: '/admin'
};

const entraOnlyData = {
	...layoutBase,
	authConfig: {
		localAuthEnabled: false,
		provider: 'Entra',
		entra: {
			clientId: 'client-id',
			tenantId: 'tenant-id',
			redirectUri: 'http://localhost/callback',
			scopes: ['openid']
		}
	},
	redirectTo: '/admin'
};

const bothData = {
	...layoutBase,
	authConfig: {
		localAuthEnabled: true,
		provider: 'Both',
		entra: {
			clientId: 'client-id',
			tenantId: 'tenant-id',
			redirectUri: 'http://localhost/callback',
			scopes: ['openid']
		}
	},
	redirectTo: '/admin'
};

describe('Admin login page', () => {
	test('shows local form when localAuthEnabled is true', async () => {
		const screen = render(Page, { props: { data: localOnlyData as any, form: null } });
		await expect.element(screen.getByLabelText('Email')).toBeVisible();
		await expect.element(screen.getByLabelText('Password')).toBeVisible();
	});

	test('hides local form when localAuthEnabled is false', async () => {
		const screen = render(Page, { props: { data: entraOnlyData as any, form: null } });
		await expect.element(screen.getByLabelText('Email')).not.toBeInTheDocument();
		await expect.element(screen.getByLabelText('Password')).not.toBeInTheDocument();
	});

	test('shows Microsoft button when entra is configured', async () => {
		const screen = render(Page, { props: { data: entraOnlyData as any, form: null } });
		await expect.element(screen.getByText('Sign in with Microsoft')).toBeVisible();
	});

	test('hides Microsoft button when entra is null', async () => {
		const screen = render(Page, { props: { data: localOnlyData as any, form: null } });
		await expect.element(screen.getByText('Sign in with Microsoft')).not.toBeInTheDocument();
	});

	test('shows both form and Microsoft button when provider is Both', async () => {
		const screen = render(Page, { props: { data: bothData as any, form: null } });
		await expect.element(screen.getByLabelText('Email')).toBeVisible();
		await expect.element(screen.getByText('Sign in with Microsoft')).toBeVisible();
	});

	test('shows error message when form has an error', async () => {
		const screen = render(Page, {
			props: { data: localOnlyData as any, form: { error: 'Invalid email or password.', email: '' } }
		});
		await expect.element(screen.getByRole('alert')).toBeVisible();
		await expect.element(screen.getByText('Invalid email or password.')).toBeVisible();
	});

	test('does not show error alert when form is null', async () => {
		const screen = render(Page, { props: { data: localOnlyData as any, form: null } });
		await expect.element(screen.getByRole('alert')).not.toBeInTheDocument();
	});

	test('re-populates email field from form data after failed login', async () => {
		const screen = render(Page, {
			props: {
				data: localOnlyData as any,
				form: { error: 'Invalid email or password.', email: 'wrong@test.com' }
			}
		});
		const input = screen.getByLabelText('Email');
		await expect.element(input).toHaveValue('wrong@test.com');
	});
});
