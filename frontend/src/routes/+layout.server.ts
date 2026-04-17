import type { LayoutServerLoad } from './$types';

export const load: LayoutServerLoad = async ({ locals }) => {
	return {
		user: locals.user,
		previewMode: locals.previewMode,
		authProvider: locals.authProvider
	};
};
