import { fail, redirect } from '@sveltejs/kit';
import { fetchAuthConfig, login } from '$lib/server/api';
import type { PageServerLoad, Actions } from './$types';

export const load: PageServerLoad = async ({ locals, url }) => {
	if (locals.user) {
		throw redirect(302, url.searchParams.get('redirectTo') ?? '/admin');
	}

	try {
		const authConfig = await fetchAuthConfig();
		return { authConfig, redirectTo: url.searchParams.get('redirectTo') ?? '/admin' };
	} catch {
		return {
			authConfig: { localAuthEnabled: true, provider: 'Local', entra: null },
			redirectTo: url.searchParams.get('redirectTo') ?? '/admin'
		};
	}
};

export const actions: Actions = {
	login: async ({ request, cookies, url }) => {
		const form = await request.formData();
		const email = form.get('email')?.toString() ?? '';
		const password = form.get('password')?.toString() ?? '';
		const redirectTo = form.get('redirectTo')?.toString() ?? '/admin';

		if (!email) return fail(400, { error: 'Email is required.', email });
		if (!password) return fail(400, { error: 'Password is required.', email });

		try {
			const session = await login(email, password);

			cookies.set('access_token', session.token, {
				path: '/',
				httpOnly: true,
				secure: url.protocol === 'https:',
				sameSite: 'lax',
				maxAge: 60 * 60
			});

			cookies.set('refresh_token', session.refreshToken, {
				path: '/',
				httpOnly: true,
				secure: url.protocol === 'https:',
				sameSite: 'lax',
				maxAge: 60 * 60 * 24 * 30
			});

			throw redirect(302, redirectTo);
		} catch (err) {
			if ((err as { status?: number }).status === 302) throw err;
			return fail(401, { error: 'Invalid email or password.', email });
		}
	}
};
