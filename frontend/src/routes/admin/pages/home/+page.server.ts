import { fail } from '@sveltejs/kit';
import { fetchPage, updatePageHeroFields } from '$lib/server/api';
import type { PageDto } from '$lib/server/api';
import type { Actions } from './$types';

export interface PageData {
	page: PageDto;
}

export const load = async (): Promise<PageData> => {
	const page = await fetchPage('home');
	return { page };
};

export const actions: Actions = {
	save: async ({ request }) => {
		const formData = await request.formData();

		const heroHeadline = (formData.get('heroHeadline') as string | null) ?? '';
		const heroSubheading = (formData.get('heroSubheading') as string | null) ?? '';
		const heroCTAPrimaryText = (formData.get('heroCTAPrimaryText') as string | null) ?? '';
		const heroCTAPrimaryUrl = (formData.get('heroCTAPrimaryUrl') as string | null) ?? '';
		const heroCTASecondaryText = (formData.get('heroCTASecondaryText') as string | null) ?? '';
		const heroCTASecondaryUrl = (formData.get('heroCTASecondaryUrl') as string | null) ?? '';

		try {
			await updatePageHeroFields('home', {
				heroHeadline: heroHeadline || null,
				heroSubheading: heroSubheading || null,
				heroCTAPrimaryText: heroCTAPrimaryText || null,
				heroCTAPrimaryUrl: heroCTAPrimaryUrl || null,
				heroCTASecondaryText: heroCTASecondaryText || null,
				heroCTASecondaryUrl: heroCTASecondaryUrl || null
			});
			return { success: true };
		} catch (err) {
			const message = err instanceof Error ? err.message : 'Unexpected error.';
			return fail(500, { error: message });
		}
	}
};
