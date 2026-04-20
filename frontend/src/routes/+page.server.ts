import { fetchPage, fetchPromotions, fetchEnabledCarouselSlides, fetchLtoSection, fetchEnabledLtoItems } from '$lib/server/api';
import type { PageDto, PromotionDto, CarouselSlideDto, LtoSectionDto, LtoItemDto } from '$lib/types/api';

export interface PageData {
	page: PageDto;
	promotions: PromotionDto[];
	carouselSlides: CarouselSlideDto[];
	ltoSection: LtoSectionDto;
	ltoItems: LtoItemDto[];
}

export const load = async (): Promise<PageData> => {
	const [page, promotions, carouselSlides, ltoSection, ltoItems] = await Promise.all([
		fetchPage('home'),
		fetchPromotions({ domain: 'homepage', active: true }),
		fetchEnabledCarouselSlides(),
		fetchLtoSection(),
		fetchEnabledLtoItems()
	]);

	return { page, promotions, carouselSlides, ltoSection, ltoItems };
};
