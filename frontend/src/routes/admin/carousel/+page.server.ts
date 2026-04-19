import { fail } from '@sveltejs/kit';
import { fetchCarouselSlides, updateCarouselSlide } from '$lib/server/api';
import type { CarouselSlideDto } from '$lib/types/api';
import type { Actions, PageServerLoad } from './$types';

export interface PageData {
	slides: CarouselSlideDto[];
}

export const load: PageServerLoad = async ({ locals }) => {
	const slides = await fetchCarouselSlides(locals.token);
	return { slides };
};

export const actions: Actions = {
	saveSlide: async ({ request, locals }) => {
		const formData = await request.formData();

		const slotIndex = parseInt((formData.get('slotIndex') as string) ?? '0', 10);
		if (slotIndex < 1 || slotIndex > 8) {
			return fail(400, { slotIndex, error: 'Invalid slot index.' });
		}

		const isEnabled = formData.get('isEnabled') === 'true';
		const heroHeadline = (formData.get('heroHeadline') as string | null) || null;
		const heroSubheading = (formData.get('heroSubheading') as string | null) || null;
		const primaryCTAText = (formData.get('primaryCTAText') as string | null) || null;
		const primaryCTAUrl = (formData.get('primaryCTAUrl') as string | null) || null;
		const secondaryCTAText = (formData.get('secondaryCTAText') as string | null) || null;
		const secondaryCTAUrl = (formData.get('secondaryCTAUrl') as string | null) || null;
		const backgroundImageUrl = (formData.get('backgroundImageUrl') as string | null) || null;
		const backgroundVideoUrl = (formData.get('backgroundVideoUrl') as string | null) || null;
		const textPlacement = (formData.get('textPlacement') as string | null) || 'TopCenter';
		const buttonPlacement = (formData.get('buttonPlacement') as string | null) || 'Center';

		try {
			await updateCarouselSlide(
				slotIndex,
				{
					isEnabled,
					heroHeadline,
					heroSubheading,
					primaryCTAText,
					primaryCTAUrl,
					secondaryCTAText,
					secondaryCTAUrl,
					backgroundImageUrl,
					backgroundVideoUrl,
					textPlacement,
					buttonPlacement
				},
				locals.token ?? ''
			);
			return { savedSlot: slotIndex, success: true };
		} catch (err) {
			const message = err instanceof Error ? err.message : 'Unexpected error.';
			return fail(500, { slotIndex, error: message });
		}
	}
};
