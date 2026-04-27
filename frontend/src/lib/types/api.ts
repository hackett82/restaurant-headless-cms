// Auth-related DTOs (AuthConfigDto, LocalSessionDto, AadSessionDto) live in
// auth.ts, not here. This file contains only data/content DTOs.

export interface ApiResponse<T> {
	success: boolean;
	data: T | null;
	meta: PaginationMeta | null;
	errors: Record<string, string[]> | null;
}

export interface PaginationMeta {
	page: number;
	pageSize: number;
	total: number;
	totalPages: number;
}

export class ApiError extends Error {
	constructor(
		public readonly status: number,
		public readonly errors: Record<string, string[]> | null,
		message: string
	) {
		super(message);
		this.name = 'ApiError';
	}
}

export interface PageDto {
	id: number;
	slug: string;
	title: string;
	heroHeadline: string;
	heroSubheading: string;
	heroCTAPrimaryText: string;
	heroCTAPrimaryUrl: string;
	heroCTASecondaryText: string;
	heroCTASecondaryUrl: string;
	sectionsJson: string;
	isPublished: boolean;
	publishedAt: string | null;
}

export interface PromotionDto {
	id: number;
	title: string;
	body: string;
	imageUrl: string | null;
	domain: string;
	isActive: boolean;
	startsAt: string | null;
	endsAt: string | null;
}

export interface LocationDto {
	id: number;
	slug: string;
	name: string;
	address: string;
	city: string;
	state: string;
	zip: string;
	phone: string;
	isActive: boolean;
	latitude: number;
	longitude: number;
	googlePlaceId: string | null;
	oloRestaurantId: string;
	hoursJson: string;
	parkingInfo: string | null;
	orderModesJson: string;
	highlightsJson: string;
	happyHourDescription: string | null;
	specialEventsJson: string;
	aboutCopy: string | null;
	operatingPartnerName: string | null;
	executiveChefName: string | null;
}

export interface RewardsTierDto {
	id: number;
	name: string;
	pointsRequired: number;
	perksJson: string;
	color: string;
	sortOrder: number;
}

export interface SearchResultsDto {
	locations: LocationSearchResultDto[];
	pages: PageSearchResultDto[];
	promotions: PromotionSearchResultDto[];
	meta: { query: string; totalResults: number };
}

export interface LocationSearchResultDto {
	id: number;
	name: string;
	slug: string;
	address: string;
	city: string;
	state: string;
	phone: string;
}

export interface PageSearchResultDto {
	id: number;
	title: string;
	slug: string;
}

export interface PromotionSearchResultDto {
	id: number;
	title: string;
	imageUrl: string | null;
	domain: string;
}

export interface CarouselSlideDto {
	id: number;
	slotIndex: number;
	isEnabled: boolean;
	heroHeadline: string | null;
	heroSubheading: string | null;
	primaryCTAText: string | null;
	primaryCTAUrl: string | null;
	secondaryCTAText: string | null;
	secondaryCTAUrl: string | null;
	backgroundImageUrl: string | null;
	backgroundVideoUrl: string | null;
	textPlacement: 'TopLeft' | 'TopCenter' | 'TopRight';
	buttonPlacement: 'Left' | 'Center' | 'Right';
	updatedAt: string;
}

export interface LtoSectionDto {
	id: number;
	isEnabled: boolean;
	imagePosition: string;
	title: string;
	subheadLine1: string;
	subheadLine2: string;
	updatedAt: string;
}

export interface LtoItemDto {
	id: number;
	sortOrder: number;
	isEnabled: boolean;
	name: string | null;
	imageUrl: string | null;
	orderNowUrl: string | null;
	seeDetailsUrl: string | null;
	updatedAt: string;
}

export interface FoodCategorySummaryDto {
	id: number;
	name: string;
	slug: string;
	isVisible: boolean;
	sortOrder: number;
}

export interface FoodCategoryDto {
	id: number;
	name: string;
	slug: string;
	description: string | null;
	isVisible: boolean;
	sortOrder: number;
	items: FoodItemDto[];
}

export interface FoodItemDto {
	id: number;
	foodCategoryId: number;
	name: string;
	slug: string | null;
	description: string | null;
	imageUrl: string | null;
	isSpicy: boolean;
	isVegetarian: boolean;
	hasGlutenFreeOption: boolean;
	isNew: boolean;
	isRawItem: boolean;
	oloUrl: string | null;
	sortOrder: number;
	isVisible: boolean;
	updatedAt: string;
}

export interface SeedCategoryStatus {
	category: string;
	status: 'seeded' | 'empty' | 'locked';
	count: number;
}

export interface SeedStatusDto {
	homePage: SeedCategoryStatus;
	promotions: SeedCategoryStatus;
	isProductionEnvironment: boolean;
}

