import { error } from '@sveltejs/kit';
import { fetchFoodCategory } from '$lib/server/api';
import type { FoodCategoryDto } from '$lib/types/api';
import type { PageServerLoad } from './$types';

export interface PageData {
	category: FoodCategoryDto;
}

export const load: PageServerLoad = async ({ params }) => {
	const category = await fetchFoodCategory(params.slug);
	if (!category) throw error(404, 'Menu not found');
	return { category };
};
