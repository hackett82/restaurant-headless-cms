import { fail, redirect } from '@sveltejs/kit';
import { exchangeAadToken } from '$lib/server/api';
import type { PageServerLoad } from './$types';

export const load: PageServerLoad = async ({ url, cookies }) => {
	const code = url.searchParams.get('code');
	const state = url.searchParams.get('state') ?? '/admin';
	const error = url.searchParams.get('error');
	const errorDescription = url.searchParams.get('error_description');

	if (error) {
		return { error: errorDescription ?? error };
	}

	if (!code) {
		return { error: 'No authorisation code received from Microsoft.' };
	}

	try {
		const session = await exchangeAadToken(code);

		cookies.set('access_token', session.sessionToken, {
			path: '/',
			httpOnly: true,
			secure: url.protocol === 'https:',
			sameSite: 'lax',
			maxAge: 60 * 60
		});

		cookies.set('refresh_token', crypto.randomUUID(), {
			path: '/',
			httpOnly: true,
			secure: url.protocol === 'https:',
			sameSite: 'lax',
			maxAge: 60 * 60 * 24 * 30
		});

		throw redirect(302, state);
	} catch (err) {
		if ((err as { status?: number }).status === 302) throw err;
		return { error: 'Microsoft sign-in failed. Please try again.' };
	}
};
