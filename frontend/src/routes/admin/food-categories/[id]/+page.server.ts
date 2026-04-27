import { fail, error } from '@sveltejs/kit';
import {
	fetchFoodCategoryById,
	updateFoodCategory,
	addFoodItem,
	updateFoodItem,
	deleteFoodItem
} from '$lib/server/api';
import type { FoodCategoryDto } from '$lib/types/api';
import type { Actions, PageServerLoad } from './$types';

export interface PageData {
	category: FoodCategoryDto;
}

export const load: PageServerLoad = async ({ params, locals }) => {
	const id = parseInt(params.id, 10);
	if (!id) throw error(400, 'Invalid category ID.');

	const category = await fetchFoodCategoryById(id, locals.token ?? '');
	if (!category) throw error(404, 'Food category not found.');

	return { category };
};

export const actions: Actions = {
	updateCategory: async ({ params, request, locals }) => {
		const id = parseInt(params.id, 10);
		const formData = await request.formData();

		const name = ((formData.get('name') as string) ?? '').trim();
		const slug = ((formData.get('slug') as string) ?? '').trim();
		const description = ((formData.get('description') as string) ?? '').trim() || null;
		const isVisible = formData.get('isVisible') === 'true';
		const sortOrder = parseInt((formData.get('sortOrder') as string) ?? '0', 10);

		if (!name) return fail(400, { action: 'category', error: 'Name is required.' });
		if (!slug) return fail(400, { action: 'category', error: 'Slug is required.' });
		if (!/^[a-z0-9-]+$/.test(slug))
			return fail(400, {
				action: 'category',
				error: 'Slug may only contain lowercase letters, numbers, and hyphens.'
			});

		try {
			await updateFoodCategory(id, { name, slug, description, isVisible, sortOrder }, locals.token ?? '');
			return { action: 'category', success: true };
		} catch (err) {
			const message = err instanceof Error ? err.message : 'Unexpected error.';
			return fail(500, { action: 'category', error: message });
		}
	},

	addItem: async ({ params, request, locals }) => {
		const categoryId = parseInt(params.id, 10);
		const formData = await request.formData();

		const name = ((formData.get('name') as string) ?? '').trim();
		const slug = ((formData.get('slug') as string) ?? '').trim() || null;
		const description = ((formData.get('description') as string) ?? '').trim() || null;
		const imageUrl = ((formData.get('imageUrl') as string) ?? '').trim() || null;
		const oloUrl = ((formData.get('oloUrl') as string) ?? '').trim() || null;
		const isSpicy = formData.get('isSpicy') === 'on';
		const isVegetarian = formData.get('isVegetarian') === 'on';
		const hasGlutenFreeOption = formData.get('hasGlutenFreeOption') === 'on';
		const isNew = formData.get('isNew') === 'on';
		const isRawItem = formData.get('isRawItem') === 'on';
		const sortOrder = parseInt((formData.get('sortOrder') as string) ?? '0', 10);
		const isVisible = formData.get('isVisible') === 'true';

		if (!name) return fail(400, { action: 'addItem', error: 'Item name is required.' });

		try {
			await addFoodItem(
				categoryId,
				{
					name, slug, description, imageUrl, isSpicy, isVegetarian, hasGlutenFreeOption,
					isNew, isRawItem, oloUrl, sortOrder, isVisible
				},
				locals.token ?? ''
			);
			return { action: 'addItem', success: true };
		} catch (err) {
			const message = err instanceof Error ? err.message : 'Unexpected error.';
			return fail(500, { action: 'addItem', error: message });
		}
	},

	updateItem: async ({ params, request, locals }) => {
		const categoryId = parseInt(params.id, 10);
		const formData = await request.formData();

		const itemId = parseInt((formData.get('itemId') as string) ?? '0', 10);
		if (!itemId) return fail(400, { action: 'updateItem', itemId: 0, error: 'Invalid item ID.' });

		const name = ((formData.get('name') as string) ?? '').trim();
		const slug = ((formData.get('slug') as string) ?? '').trim() || null;
		const description = ((formData.get('description') as string) ?? '').trim() || null;
		const imageUrl = ((formData.get('imageUrl') as string) ?? '').trim() || null;
		const oloUrl = ((formData.get('oloUrl') as string) ?? '').trim() || null;
		const isSpicy = formData.get('isSpicy') === 'on';
		const isVegetarian = formData.get('isVegetarian') === 'on';
		const hasGlutenFreeOption = formData.get('hasGlutenFreeOption') === 'on';
		const isNew = formData.get('isNew') === 'on';
		const isRawItem = formData.get('isRawItem') === 'on';
		const sortOrder = parseInt((formData.get('sortOrder') as string) ?? '0', 10);
		const isVisible = formData.get('isVisible') === 'true';

		if (!name) return fail(400, { action: 'updateItem', itemId, error: 'Item name is required.' });

		try {
			await updateFoodItem(
				categoryId,
				itemId,
				{
					name, slug, description, imageUrl, isSpicy, isVegetarian, hasGlutenFreeOption,
					isNew, isRawItem, oloUrl, sortOrder, isVisible
				},
				locals.token ?? ''
			);
			return { action: 'updateItem', itemId, success: true };
		} catch (err) {
			const message = err instanceof Error ? err.message : 'Unexpected error.';
			return fail(500, { action: 'updateItem', itemId, error: message });
		}
	},

	deleteItem: async ({ params, request, locals }) => {
		const categoryId = parseInt(params.id, 10);
		const formData = await request.formData();
		const itemId = parseInt((formData.get('itemId') as string) ?? '0', 10);
		if (!itemId) return fail(400, { action: 'deleteItem', error: 'Invalid item ID.' });

		try {
			await deleteFoodItem(categoryId, itemId, locals.token ?? '');
			return { action: 'deleteItem', itemId, success: true };
		} catch (err) {
			const message = err instanceof Error ? err.message : 'Unexpected error.';
			return fail(500, { action: 'deleteItem', itemId, error: message });
		}
	}
};
