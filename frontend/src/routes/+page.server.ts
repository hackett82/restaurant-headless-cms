import { fetchPage, fetchPromotions } from '$lib/server/api';
import type { PageDto, PromotionDto } from '$lib/server/api';

export interface PageData {
	page: PageDto;
	promotions: PromotionDto[];
}

export const load = async (): Promise<PageData> => {
	const [page, promotions] = await Promise.all([
		fetchPage('home'),
		fetchPromotions({ domain: 'homepage', active: true })
	]);

	return { page, promotions };
};
