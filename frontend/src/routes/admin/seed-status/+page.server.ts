import { redirect } from '@sveltejs/kit';
import { fetchSeedStatus, triggerSeedFill } from '$lib/server/api';
import type { PageServerLoad, Actions } from './$types';

export const load: PageServerLoad = async ({ locals }) => {
	const token = locals.token;
	if (!token) throw redirect(302, '/admin/login');

	try {
		const status = await fetchSeedStatus(token);
		return { status, error: null };
	} catch {
		return { status: null, error: 'Failed to load seed status.' };
	}
};

export const actions: Actions = {
	fill: async ({ locals }) => {
		const token = locals.token;
		if (!token) return { status: null, filled: false, error: 'Not authenticated.' };

		try {
			const status = await triggerSeedFill(token);
			return { status, filled: true, error: null };
		} catch {
			return { status: null, filled: false, error: 'Failed to fill seed data.' };
		}
	}
};
