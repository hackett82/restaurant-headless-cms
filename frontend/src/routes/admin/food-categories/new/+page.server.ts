import { fail, redirect } from '@sveltejs/kit';
import { createFoodCategory } from '$lib/server/api';
import type { Actions, PageServerLoad } from './$types';

export const load: PageServerLoad = async () => {
	return {};
};

export const actions: Actions = {
	create: async ({ request, locals }) => {
		const formData = await request.formData();

		const name = ((formData.get('name') as string) ?? '').trim();
		const slug = ((formData.get('slug') as string) ?? '').trim();
		const description = ((formData.get('description') as string) ?? '').trim() || null;
		const isVisible = formData.get('isVisible') === 'true';
		const sortOrder = parseInt((formData.get('sortOrder') as string) ?? '0', 10);

		if (!name) return fail(400, { name, slug, description, sortOrder, isVisible, error: 'Name is required.' });
		if (!slug) return fail(400, { name, slug, description, sortOrder, isVisible, error: 'Slug is required.' });
		if (!/^[a-z0-9-]+$/.test(slug))
			return fail(400, { name, slug, description, sortOrder, isVisible, error: 'Slug may only contain lowercase letters, numbers, and hyphens.' });

		try {
			const category = await createFoodCategory(
				{ name, slug, description, isVisible, sortOrder },
				locals.token ?? ''
			);
			throw redirect(302, `/admin/food-categories/${category.id}`);
		} catch (err) {
			if (err instanceof Response) throw err;
			const message = err instanceof Error ? err.message : 'Unexpected error.';
			return fail(500, { name, slug, description, sortOrder, isVisible, error: message });
		}
	}
};
