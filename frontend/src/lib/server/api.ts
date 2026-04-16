import { PUBLIC_API_URL } from '$env/static/public';

export interface PageDto {
	id: number;
	slug: string;
	title: string;
	heroJson: string;
	sectionsJson: string;
	heroHeadline: string | null;
	heroSubheading: string | null;
	heroCTAPrimaryText: string | null;
	heroCTAPrimaryUrl: string | null;
	heroCTASecondaryText: string | null;
	heroCTASecondaryUrl: string | null;
}

export interface PromotionDto {
	id: number;
	title: string;
	body: string;
	imageUrl: string;
	domain: string;
	isActive: boolean;
	startsAt: string | null;
	endsAt: string | null;
}

export interface UpdateHeroFieldsDto {
	heroHeadline: string | null;
	heroSubheading: string | null;
	heroCTAPrimaryText: string | null;
	heroCTAPrimaryUrl: string | null;
	heroCTASecondaryText: string | null;
	heroCTASecondaryUrl: string | null;
}

interface ApiEnvelope<T> {
	success: boolean;
	data: T;
	error: string | null;
}

class ApiError extends Error {
	constructor(
		public readonly status: number,
		message: string
	) {
		super(message);
		this.name = 'ApiError';
	}
}

async function apiFetch<T>(path: string, init?: RequestInit): Promise<T> {
	const url = `${PUBLIC_API_URL}${path}`;
	const res = await fetch(url, init);

	const envelope: ApiEnvelope<T> = await res.json();

	if (!envelope.success) {
		throw new ApiError(res.status, envelope.error ?? `HTTP ${res.status}`);
	}

	return envelope.data;
}

export function fetchPage(slug: string): Promise<PageDto> {
	return apiFetch<PageDto>(`/api/pages/${encodeURIComponent(slug)}`);
}

export function fetchPromotions(params: { domain: string; active?: boolean }): Promise<PromotionDto[]> {
	const qs = new URLSearchParams({ domain: params.domain });
	if (params.active !== undefined) {
		qs.set('active', String(params.active));
	}
	return apiFetch<PromotionDto[]>(`/api/promotions?${qs}`);
}

export function updatePageHeroFields(slug: string, fields: UpdateHeroFieldsDto): Promise<PageDto> {
	return apiFetch<PageDto>(`/api/pages/${encodeURIComponent(slug)}`, {
		method: 'PUT',
		headers: { 'Content-Type': 'application/json' },
		body: JSON.stringify(fields)
	});
}
