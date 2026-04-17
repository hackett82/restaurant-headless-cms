import { PUBLIC_API_URL } from '$env/static/public';
import type { AuthConfigDto, LocalSessionDto, AadSessionDto } from '$lib/types/auth';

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

interface PaginationMeta {
	page: number;
	pageSize: number;
	total: number;
}

interface ApiEnvelope<T> {
	success: boolean;
	data: T;
	meta: PaginationMeta | null;
	errors: Record<string, string[]> | null;
}

class ApiError extends Error {
	constructor(
		public readonly status: number,
		message: string,
		public readonly errors?: Record<string, string[]>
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
		const firstMessage = envelope.errors
			? Object.values(envelope.errors).flat()[0]
			: undefined;
		throw new ApiError(res.status, firstMessage ?? `HTTP ${res.status}`, envelope.errors ?? undefined);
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

// ─── Auth configuration ───────────────────────────────────────────────────────

// Fetch auth config so the login page knows which UI to show.
// In development: { localAuthEnabled: true, provider: 'Both', entra: {...} }
// In production:  { localAuthEnabled: false, provider: 'Entra', entra: {...} }
export async function fetchAuthConfig(): Promise<AuthConfigDto> {
	return apiFetch<AuthConfigDto>('/api/auth/config');
}

// ─── Local auth (dev/test only) ───────────────────────────────────────────────

// Only works when Auth:LocalAuthEnabled = true in appsettings.
// Returns HTTP 403 in production — the login page hides this form when
// localAuthEnabled is false so users never see an unusable form.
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
// Only used when auth provider is Local.
// AAD handles token refresh transparently — no manual refresh needed.
export async function rotateRefreshToken(
	currentRefreshToken: string
): Promise<LocalSessionDto> {
	return apiFetch<LocalSessionDto>('/api/auth/refresh', {
		method: 'POST',
		body: JSON.stringify({ refreshToken: currentRefreshToken })
	});
}

// ─── Entra ID auth ────────────────────────────────────────────────────────────

// After Microsoft redirects back to /auth/callback with an AAD token,
// exchange it for our own session by calling this endpoint.
// The .NET API validates the AAD token and returns an AuthUser + sessionToken.
export async function exchangeAadToken(
	aadToken: string
): Promise<AadSessionDto> {
	return apiFetch<AadSessionDto>('/api/auth/aad-callback', {
		method: 'POST',
		body: JSON.stringify({ token: aadToken })
	});
}

// ─── Shared auth ──────────────────────────────────────────────────────────────

// Password reset is only available for local auth accounts.
// In production (Entra only) this endpoint returns 403.
// Microsoft self-service password reset handles Entra accounts.
export async function forgotPassword(email: string): Promise<void> {
	await apiFetch<void>('/api/auth/forgot-password', {
		method: 'POST',
		body: JSON.stringify({ email })
	});
}
