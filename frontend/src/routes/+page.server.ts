import { fetchPage, fetchPromotions, fetchEnabledCarouselSlides } from '$lib/server/api';
import type { PageDto, PromotionDto, CarouselSlideDto } from '$lib/types/api';

export interface PageData {
	page: PageDto;
	promotions: PromotionDto[];
	carouselSlides: CarouselSlideDto[];
}

export const load = async (): Promise<PageData> => {
	const [page, promotions, carouselSlides] = await Promise.all([
		fetchPage('home'),
		fetchPromotions({ domain: 'homepage', active: true }),
		fetchEnabledCarouselSlides()
	]);

	return { page, promotions, carouselSlides };
};
