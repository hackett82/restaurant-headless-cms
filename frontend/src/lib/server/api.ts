import { PUBLIC_API_URL } from '$env/static/public';
import type {
	ApiResponse,
	PageDto,
	PromotionDto,
	LocationDto,
	RewardsTierDto,
	SearchResultsDto,
	SeedStatusDto,
	CarouselSlideDto,
	LtoSectionDto,
	LtoItemDto,
	FoodCategorySummaryDto,
	FoodCategoryDto,
	FoodItemDto
} from '$lib/types/api';
import { ApiError } from '$lib/types/api';
import type { AuthConfigDto, LocalSessionDto, AadSessionDto } from '$lib/types/auth';

// ─── Core fetch helper ────────────────────────────────────────────────────────

const API_TIMEOUT_MS = 5000;

async function apiFetch<T>(
	path: string,
	options: RequestInit = {},
	token?: string | null
): Promise<T> {
	const baseUrl = PUBLIC_API_URL ?? 'http://localhost:5000';
	const url = `${baseUrl}${path}`;

	const headers: Record<string, string> = {
		'Content-Type': 'application/json',
		...((options.headers as Record<string, string>) ?? {})
	};

	if (token) {
		headers['Authorization'] = `Bearer ${token}`;
	}

	const controller = new AbortController();
	const timer = setTimeout(() => controller.abort(), API_TIMEOUT_MS);

	let response: Response;
	try {
		response = await fetch(url, { ...options, headers, signal: controller.signal });
	} finally {
		clearTimeout(timer);
	}

	// Handle 204 No Content — no body to parse
	if (response.status === 204) {
		return undefined as unknown as T;
	}

	const envelope: ApiResponse<T> = await response.json();

	if (!envelope.success) {
		throw new ApiError(
			response.status,
			envelope.errors,
			envelope.errors
				? Object.values(envelope.errors).flat().join(', ')
				: `API error ${response.status}`
		);
	}

	return envelope.data as T;
}

// ─── Auth configuration ───────────────────────────────────────────────────────

// Fetch auth config so the login page knows which UI to show.
// Development:  { localAuthEnabled: true, provider: 'Both', entra: {...} }
// Production:   { localAuthEnabled: false, provider: 'Entra', entra: {...} }
// The login page reads this and hides the email/password form when
// localAuthEnabled is false — no code change needed to flip auth modes.
export async function fetchAuthConfig(): Promise<AuthConfigDto> {
	return apiFetch<AuthConfigDto>('/api/auth/config');
}

// ─── Local auth (dev/test only) ───────────────────────────────────────────────

// Only works when Auth:LocalAuthEnabled = true in appsettings.
// Returns HTTP 403 in production when local auth is disabled.
// The login page hides this form when localAuthEnabled is false so
// users never see a form that does not work.
export async function login(
	email: string,
	password: string
): Promise<LocalSessionDto> {
	return apiFetch<LocalSessionDto>('/api/auth/login', {
		method: 'POST',
		body: JSON.stringify({ email, password })
	});
}

// Rotate the local refresh token.
// Only called by hooks.server.ts when the auth provider is Local.
// Entra ID handles token refresh transparently — no manual rotation needed.
export async function rotateRefreshToken(
	currentRefreshToken: string
): Promise<LocalSessionDto> {
	return apiFetch<LocalSessionDto>('/api/auth/refresh', {
		method: 'POST',
		body: JSON.stringify({ refreshToken: currentRefreshToken })
	});
}

// ─── Entra ID auth ────────────────────────────────────────────────────────────

// After Microsoft redirects to /auth/callback with an AAD token,
// exchange it for a session by posting to this endpoint.
// The .NET API validates the token, looks up or creates the user in our DB,
// maps AAD roles[] to our UserRole enum, and returns AuthUser + sessionToken.
export async function exchangeAadToken(aadToken: string): Promise<AadSessionDto> {
	return apiFetch<AadSessionDto>('/api/auth/aad-callback', {
		method: 'POST',
		body: JSON.stringify({ token: aadToken })
	});
}

// ─── Shared auth ──────────────────────────────────────────────────────────────

// Password reset is only available for local auth accounts.
// Returns HTTP 403 when Auth:LocalAuthEnabled = false (production).
// Microsoft self-service password reset handles Entra accounts.
// Always returns HTTP 200 regardless of whether the email exists
// to prevent user enumeration — PRD Section 16.3.
export async function forgotPassword(email: string): Promise<void> {
	await apiFetch<void>('/api/auth/forgot-password', {
		method: 'POST',
		body: JSON.stringify({ email })
	});
}

// ─── Pages ────────────────────────────────────────────────────────────────────

export async function fetchPage(
	slug: string,
	token?: string | null,
	preview?: boolean,
	previewSecret?: string
): Promise<PageDto> {
	let path = `/api/pages/${encodeURIComponent(slug)}`;
	if (preview && previewSecret) {
		path += `?preview=true&secret=${encodeURIComponent(previewSecret)}`;
	}
	return apiFetch<PageDto>(path, {}, token);
}

export async function updatePage(
	slug: string,
	data: Partial<PageDto>,
	token: string
): Promise<PageDto> {
	return apiFetch<PageDto>(
		`/api/pages/${encodeURIComponent(slug)}`,
		{ method: 'PUT', body: JSON.stringify(data) },
		token
	);
}

// ─── Promotions ───────────────────────────────────────────────────────────────

export async function fetchPromotions(
	params: { domain?: string; active?: boolean },
	token?: string | null
): Promise<PromotionDto[]> {
	const query = new URLSearchParams();
	if (params.domain) query.set('domain', params.domain);
	if (params.active !== undefined) query.set('active', String(params.active));
	return apiFetch<PromotionDto[]>(`/api/promotions?${query}`, {}, token);
}

// ─── Locations ────────────────────────────────────────────────────────────────

export async function fetchLocations(
	params?: {
		active?: boolean;
		state?: string;
		near?: string;
		limit?: number;
	},
	token?: string | null
): Promise<LocationDto[]> {
	const query = new URLSearchParams();
	if (params?.active !== undefined) query.set('active', String(params.active));
	if (params?.state) query.set('state', params.state);
	if (params?.near) query.set('near', params.near);
	if (params?.limit) query.set('limit', String(params.limit));
	const qs = query.toString();
	return apiFetch<LocationDto[]>(`/api/locations${qs ? '?' + qs : ''}`, {}, token);
}

export async function fetchLocation(
	slug: string,
	token?: string | null
): Promise<LocationDto> {
	return apiFetch<LocationDto>(`/api/locations/${encodeURIComponent(slug)}`, {}, token);
}

// ─── Rewards ──────────────────────────────────────────────────────────────────

export async function fetchRewardsTiers(token?: string | null): Promise<RewardsTierDto[]> {
	return apiFetch<RewardsTierDto[]>('/api/rewards/tiers', {}, token);
}

// ─── Search ───────────────────────────────────────────────────────────────────

export async function fetchSearch(
	query: string,
	token?: string | null
): Promise<SearchResultsDto> {
	if (!query || query.trim().length < 2) {
		throw new ApiError(
			400,
			{ q: ['Search query must be at least 2 characters.'] },
			'Query too short'
		);
	}
	return apiFetch<SearchResultsDto>(
		`/api/search?q=${encodeURIComponent(query.trim())}`,
		{},
		token
	);
}

// ─── Search ───────────────────────────────────────────────────────────────────

export async function fetchSearchConfig(token: string): Promise<unknown> {
	return apiFetch<unknown>('/api/admin/search-config', {}, token);
}

export async function updateSearchConfig(
	config: {
		pagesEnabled: boolean;
		promotionsEnabled: boolean;
		locationsEnabled: boolean;
		maxResultsPerCategory: number;
		minQueryLength: number;
	},
	token: string
): Promise<unknown> {
	return apiFetch<unknown>('/api/admin/search-config', {
		method: 'PUT',
		body: JSON.stringify(config)
	}, token);
}

// ─── Audit log ───────────────────────────────────────────────────────────────

export async function createAuditLog(
	action: string,
	entityType: string,
	token: string,
	entityId?: string,
	detail?: string
): Promise<{ id: number }> {
	return apiFetch<{ id: number }>(
		'/api/admin/audit',
		{ method: 'POST', body: JSON.stringify({ action, entityType, entityId, detail }) },
		token
	);
}

// ─── Menu (Olo proxy) ─────────────────────────────────────────────────────────

// Menu data comes from Olo via the .NET API proxy.
// The .NET API caches Olo menu responses for 5 minutes.
// There is no MenuItem entity in our database — Olo is the sole source of truth.
export async function fetchMenu(
	restaurantId?: string,
	token?: string | null
): Promise<unknown> {
	const path = restaurantId
		? `/api/menu?restaurantId=${encodeURIComponent(restaurantId)}`
		: '/api/menu';
	return apiFetch<unknown>(path, {}, token);
}

// ─── Carousel slides ──────────────────────────────────────────────────────────

export async function fetchCarouselSlides(token?: string | null): Promise<CarouselSlideDto[]> {
	return apiFetch<CarouselSlideDto[]>('/api/carousel', {}, token);
}

export async function fetchEnabledCarouselSlides(): Promise<CarouselSlideDto[]> {
	return apiFetch<CarouselSlideDto[]>('/api/carousel/enabled');
}

export async function updateCarouselSlide(
	slotIndex: number,
	data: {
		isEnabled: boolean;
		heroHeadline: string | null;
		heroSubheading: string | null;
		primaryCTAText: string | null;
		primaryCTAUrl: string | null;
		secondaryCTAText: string | null;
		secondaryCTAUrl: string | null;
		backgroundImageUrl: string | null;
		backgroundVideoUrl: string | null;
		textPlacement: string;
		buttonPlacement: string;
	},
	token: string
): Promise<CarouselSlideDto> {
	return apiFetch<CarouselSlideDto>(
		`/api/carousel/${slotIndex}`,
		{ method: 'PUT', body: JSON.stringify(data) },
		token
	);
}

// ─── LTO section ─────────────────────────────────────────────────────────────

export async function fetchLtoSection(token?: string): Promise<LtoSectionDto> {
	return apiFetch<LtoSectionDto>('/api/lto/section', {}, token);
}

export async function updateLtoSection(
	data: { isEnabled: boolean; imagePosition: string; title: string; subheadLine1: string; subheadLine2: string },
	token: string
): Promise<LtoSectionDto> {
	return apiFetch<LtoSectionDto>('/api/lto/section', { method: 'PUT', body: JSON.stringify(data) }, token);
}

export async function fetchLtoItems(token: string): Promise<LtoItemDto[]> {
	return apiFetch<LtoItemDto[]>('/api/lto/items', {}, token);
}

export async function fetchEnabledLtoItems(): Promise<LtoItemDto[]> {
	return apiFetch<LtoItemDto[]>('/api/lto/items/enabled');
}

export async function updateLtoItem(
	id: number,
	data: { isEnabled: boolean; name: string | null; imageUrl: string | null; orderNowUrl: string | null; seeDetailsUrl: string | null },
	token: string
): Promise<LtoItemDto> {
	return apiFetch<LtoItemDto>(`/api/lto/items/${id}`, { method: 'PUT', body: JSON.stringify(data) }, token);
}

export async function addLtoItem(token: string): Promise<LtoItemDto> {
	return apiFetch<LtoItemDto>('/api/lto/items', { method: 'POST' }, token);
}

export async function deleteLtoItem(id: number, token: string): Promise<void> {
	await apiFetch<null>(`/api/lto/items/${id}`, { method: 'DELETE' }, token);
}

// ─── Food Categories ──────────────────────────────────────────────────────────

export async function fetchFoodCategories(
	token?: string | null
): Promise<FoodCategorySummaryDto[]> {
	return apiFetch<FoodCategorySummaryDto[]>('/api/food-categories', {}, token);
}

export async function fetchFoodCategory(slug: string): Promise<FoodCategoryDto | null> {
	try {
		return await apiFetch<FoodCategoryDto>(
			`/api/food-categories/${encodeURIComponent(slug)}`
		);
	} catch (err) {
		if (err instanceof ApiError && err.status === 404) return null;
		throw err;
	}
}

export async function fetchFoodCategoryById(
	id: number,
	token: string
): Promise<FoodCategoryDto> {
	return apiFetch<FoodCategoryDto>(`/api/food-categories/by-id/${id}`, {}, token);
}

export async function createFoodCategory(
	data: {
		name: string;
		slug: string;
		description: string | null;
		isVisible: boolean;
		sortOrder: number;
	},
	token: string
): Promise<FoodCategorySummaryDto> {
	return apiFetch<FoodCategorySummaryDto>(
		'/api/food-categories',
		{ method: 'POST', body: JSON.stringify(data) },
		token
	);
}

export async function updateFoodCategory(
	id: number,
	data: {
		name: string;
		slug: string;
		description: string | null;
		isVisible: boolean;
		sortOrder: number;
	},
	token: string
): Promise<FoodCategorySummaryDto> {
	return apiFetch<FoodCategorySummaryDto>(
		`/api/food-categories/${id}`,
		{ method: 'PUT', body: JSON.stringify(data) },
		token
	);
}

export async function deleteFoodCategory(id: number, token: string): Promise<void> {
	await apiFetch<null>(`/api/food-categories/${id}`, { method: 'DELETE' }, token);
}

export async function addFoodItem(
	categoryId: number,
	data: {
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
	},
	token: string
): Promise<FoodItemDto> {
	return apiFetch<FoodItemDto>(
		`/api/food-categories/${categoryId}/items`,
		{ method: 'POST', body: JSON.stringify(data) },
		token
	);
}

export async function updateFoodItem(
	categoryId: number,
	itemId: number,
	data: {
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
	},
	token: string
): Promise<FoodItemDto> {
	return apiFetch<FoodItemDto>(
		`/api/food-categories/${categoryId}/items/${itemId}`,
		{ method: 'PUT', body: JSON.stringify(data) },
		token
	);
}

export async function deleteFoodItem(
	categoryId: number,
	itemId: number,
	token: string
): Promise<void> {
	await apiFetch<null>(
		`/api/food-categories/${categoryId}/items/${itemId}`,
		{ method: 'DELETE' },
		token
	);
}

// ─── Seed validation ──────────────────────────────────────────────────────────

export async function fetchSeedStatus(token: string): Promise<SeedStatusDto> {
	return apiFetch<SeedStatusDto>('/api/admin/seed/status', {}, token);
}

export async function triggerSeedFill(token: string): Promise<SeedStatusDto> {
	return apiFetch<SeedStatusDto>('/api/admin/seed/fill', { method: 'POST' }, token);
}
