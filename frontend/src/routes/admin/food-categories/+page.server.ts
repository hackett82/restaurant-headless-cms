import { fail } from '@sveltejs/kit';
import { fetchFoodCategories, deleteFoodCategory } from '$lib/server/api';
import type { FoodCategorySummaryDto } from '$lib/types/api';
import type { Actions, PageServerLoad } from './$types';

export interface PageData {
	categories: FoodCategorySummaryDto[];
}

export const load: PageServerLoad = async ({ locals }) => {
	const categories = await fetchFoodCategories(locals.token);
	return { categories };
};

export const actions: Actions = {
	delete: async ({ request, locals }) => {
		const formData = await request.formData();
		const id = parseInt((formData.get('id') as string) ?? '0', 10);
		if (!id) return fail(400, { error: 'Invalid category ID.' });

		try {
			await deleteFoodCategory(id, locals.token ?? '');
			return { deleted: id };
		} catch (err) {
			const message = err instanceof Error ? err.message : 'Unexpected error.';
			return fail(500, { error: message });
		}
	}
};
