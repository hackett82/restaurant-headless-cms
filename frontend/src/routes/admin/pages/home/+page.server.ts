import { fail } from '@sveltejs/kit';
import { fetchPage, updatePage } from '$lib/server/api';
import type { PageDto } from '$lib/types/api';
import type { Actions, PageServerLoad } from './$types';

export interface PageData {
	page: PageDto;
}

export const load: PageServerLoad = async ({ locals }) => {
	const page = await fetchPage('home', locals.token);
	return { page };
};

export const actions: Actions = {
	save: async ({ request, locals }) => {
		const formData = await request.formData();

		const heroHeadline = (formData.get('heroHeadline') as string | null) ?? '';
		const heroSubheading = (formData.get('heroSubheading') as string | null) ?? '';
		const heroCTAPrimaryText = (formData.get('heroCTAPrimaryText') as string | null) ?? '';
		const heroCTAPrimaryUrl = (formData.get('heroCTAPrimaryUrl') as string | null) ?? '';
		const heroCTASecondaryText = (formData.get('heroCTASecondaryText') as string | null) ?? '';
		const heroCTASecondaryUrl = (formData.get('heroCTASecondaryUrl') as string | null) ?? '';

		try {
			await updatePage(
				'home',
				{
					heroHeadline,
					heroSubheading,
					heroCTAPrimaryText,
					heroCTAPrimaryUrl,
					heroCTASecondaryText,
					heroCTASecondaryUrl
				},
				locals.token ?? ''
			);
			return { success: true };
		} catch (err) {
			const message = err instanceof Error ? err.message : 'Unexpected error.';
			return fail(500, { error: message });
		}
	}
};
