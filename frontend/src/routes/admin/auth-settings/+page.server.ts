import { redirect } from '@sveltejs/kit';
import { fetchAuthConfig } from '$lib/server/api';
import type { PageServerLoad } from './$types';

export const load: PageServerLoad = async ({ locals }) => {
	if (!locals.user) throw redirect(302, '/admin/login');
	if (locals.user.role !== 'SuperAdmin') throw redirect(302, '/admin');

	try {
		const authConfig = await fetchAuthConfig();
		return { authConfig, error: null };
	} catch {
		return { authConfig: null, error: 'Failed to load auth configuration.' };
	}
};
