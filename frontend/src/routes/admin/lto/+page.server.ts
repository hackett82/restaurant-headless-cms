import { fail } from '@sveltejs/kit';
import { fetchLtoSection, updateLtoSection, fetchLtoItems, updateLtoItem, addLtoItem, deleteLtoItem } from '$lib/server/api';
import type { LtoSectionDto, LtoItemDto } from '$lib/types/api';
import type { Actions, PageServerLoad } from './$types';

export interface PageData {
	section: LtoSectionDto;
	items: LtoItemDto[];
}

export const load: PageServerLoad = async ({ locals }) => {
	const [section, items] = await Promise.all([
		fetchLtoSection(locals.token ?? undefined),
		fetchLtoItems(locals.token ?? '')
	]);
	return { section, items };
};

export const actions: Actions = {
	saveSettings: async ({ request, locals }) => {
		const fd = await request.formData();
		const isEnabled    = fd.get('isEnabled') === 'true';
		const imagePosition = (fd.get('imagePosition') as string | null) || 'above';
		const title        = (fd.get('title')        as string | null) || '';
		const subheadLine1 = (fd.get('subheadLine1') as string | null) || '';
		const subheadLine2 = (fd.get('subheadLine2') as string | null) || '';
		try {
			await updateLtoSection({ isEnabled, imagePosition, title, subheadLine1, subheadLine2 }, locals.token ?? '');
			return { settingsSaved: true };
		} catch (err) {
			return fail(500, { settingsError: err instanceof Error ? err.message : 'Unexpected error.' });
		}
	},

	saveSection: async ({ request, locals }) => {
		const fd = await request.formData();
		const isEnabled    = fd.get('isEnabled') === 'true';
		const imagePosition = (fd.get('imagePosition') as string | null) || 'above';
		const title        = (fd.get('title')        as string | null) || '';
		const subheadLine1 = (fd.get('subheadLine1') as string | null) || '';
		const subheadLine2 = (fd.get('subheadLine2') as string | null) || '';
		try {
			await updateLtoSection({ isEnabled, imagePosition, title, subheadLine1, subheadLine2 }, locals.token ?? '');
			return { sectionSaved: true };
		} catch (err) {
			return fail(500, { sectionError: err instanceof Error ? err.message : 'Unexpected error.' });
		}
	},

	saveItem: async ({ request, locals }) => {
		const fd = await request.formData();
		const id          = parseInt((fd.get('id') as string) ?? '0', 10);
		const isEnabled   = fd.get('isEnabled') === 'true';
		const name        = (fd.get('name')        as string | null) || null;
		const imageUrl    = (fd.get('imageUrl')    as string | null) || null;
		const orderNowUrl  = (fd.get('orderNowUrl')  as string | null) || null;
		const seeDetailsUrl = (fd.get('seeDetailsUrl') as string | null) || null;
		try {
			await updateLtoItem(id, { isEnabled, name, imageUrl, orderNowUrl, seeDetailsUrl }, locals.token ?? '');
			return { savedItemId: id, success: true };
		} catch (err) {
			return fail(500, { itemId: id, error: err instanceof Error ? err.message : 'Unexpected error.' });
		}
	},

	addItem: async ({ locals }) => {
		try {
			const item = await addLtoItem(locals.token ?? '');
			return { addedItemId: item.id, success: true };
		} catch (err) {
			return fail(500, { addError: err instanceof Error ? err.message : 'Unexpected error.' });
		}
	},

	deleteItem: async ({ request, locals }) => {
		const fd = await request.formData();
		const id = parseInt((fd.get('id') as string) ?? '0', 10);
		try {
			await deleteLtoItem(id, locals.token ?? '');
			return { deletedItemId: id, success: true };
		} catch (err) {
			return fail(500, { deleteError: err instanceof Error ? err.message : 'Unexpected error.' });
		}
	}
};
