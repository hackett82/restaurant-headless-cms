import type { Handle } from '@sveltejs/kit';
import { redirect } from '@sveltejs/kit';
import { rotateRefreshToken } from '$lib/server/api';
import {
	isLocalJwt,
	isMicrosoftJwt,
	type JwtPayload,
	type UserRole
} from '$lib/types/auth';

// ─── Cookie names ─────────────────────────────────────────────────────────────

const COOKIE_ACCESS_TOKEN = 'access_token';
const COOKIE_REFRESH_TOKEN = 'refresh_token';

// ─── Cookie max-ages (seconds) ───────────────────────────────────────────────

const ACCESS_TOKEN_MAX_AGE = 60 * 60; // 1 hour
const REFRESH_TOKEN_MAX_AGE = 60 * 60 * 24 * 30; // 30 days

// ─── Session expiry warning window ───────────────────────────────────────────
// When the access token expires within this window, attempt a silent refresh
// (local auth only — Entra handles its own refresh transparently).

const SESSION_WARN_MS = 5 * 60 * 1000; // 5 minutes

// ─── Admin routes that do NOT require authentication ─────────────────────────

const ADMIN_PUBLIC_ROUTES = ['/admin/login', '/admin/login/2fa', '/auth/callback'];

// ─── JWT helpers ─────────────────────────────────────────────────────────────

function decodeJwtPayload(token: string): JwtPayload | null {
	try {
		const parts = token.split('.');
		if (parts.length !== 3) return null;
		const payload = parts[1];
		// Pad base64url to standard base64 then decode
		const padded = payload.replace(/-/g, '+').replace(/_/g, '/');
		const json = Buffer.from(padded, 'base64').toString('utf-8');
		return JSON.parse(json) as JwtPayload;
	} catch {
		return null;
	}
}

function isTokenExpired(payload: JwtPayload): boolean {
	return Date.now() >= payload.exp * 1000;
}

function isTokenExpiringSoon(payload: JwtPayload): boolean {
	return Date.now() >= payload.exp * 1000 - SESSION_WARN_MS;
}

// ─── User normalisation ───────────────────────────────────────────────────────

function normalisedUser(payload: JwtPayload): App.Locals['user'] {
	if (isLocalJwt(payload)) {
		return {
			id: payload.sub,
			email: payload.email,
			name: payload.name,
			role: payload.role,
			punchhUserId: payload.punchhUserId,
			authProvider: 'Local'
		};
	}

	if (isMicrosoftJwt(payload)) {
		const rawRole = payload.roles?.[0];
		const role: UserRole =
			rawRole === 'SuperAdmin' ||
			rawRole === 'ContentEditor' ||
			rawRole === 'LocationManager' ||
			rawRole === 'Viewer'
				? rawRole
				: 'Viewer';

		return {
			id: payload.oid,
			email: payload.preferred_username,
			name: payload.name,
			role,
			punchhUserId: null,
			authProvider: 'Entra'
		};
	}

	return null;
}

// ─── Cookie helpers ───────────────────────────────────────────────────────────

function setAccessTokenCookie(event: Parameters<Handle>[0]['event'], token: string): void {
	event.cookies.set(COOKIE_ACCESS_TOKEN, token, {
		path: '/',
		httpOnly: true,
		secure: true,
		sameSite: 'lax',
		maxAge: ACCESS_TOKEN_MAX_AGE
	});
}

function setRefreshTokenCookie(event: Parameters<Handle>[0]['event'], token: string): void {
	event.cookies.set(COOKIE_REFRESH_TOKEN, token, {
		path: '/',
		httpOnly: true,
		secure: true,
		sameSite: 'lax',
		maxAge: REFRESH_TOKEN_MAX_AGE
	});
}

function clearAuthCookies(event: Parameters<Handle>[0]['event']): void {
	event.cookies.delete(COOKIE_ACCESS_TOKEN, { path: '/' });
	event.cookies.delete(COOKIE_REFRESH_TOKEN, { path: '/' });
}

// ─── Main handle hook ─────────────────────────────────────────────────────────

export const handle: Handle = async ({ event, resolve }) => {
	// Initialise locals to safe defaults
	event.locals.user = null;
	event.locals.token = null;
	event.locals.previewMode = false;
	event.locals.authProvider = null;

	// Preview mode — detected from URL param; secret validated by PagesController
	if (event.url.searchParams.get('preview') === 'true') {
		event.locals.previewMode = true;
	}

	const accessToken = event.cookies.get(COOKIE_ACCESS_TOKEN) ?? null;

	if (accessToken) {
		const payload = decodeJwtPayload(accessToken);

		if (payload && !isTokenExpired(payload)) {
			// Token is valid — populate locals
			event.locals.user = normalisedUser(payload);
			event.locals.token = accessToken;
			event.locals.authProvider = isLocalJwt(payload) ? 'Local' : 'Entra';

			// Silent refresh for local auth when token is expiring soon.
			// Fire-and-forget — never block the page response waiting for this.
			if (isLocalJwt(payload) && isTokenExpiringSoon(payload)) {
				const refreshToken = event.cookies.get(COOKIE_REFRESH_TOKEN) ?? null;
				if (refreshToken) {
					rotateRefreshToken(refreshToken)
						.then((session) => {
							setAccessTokenCookie(event, session.token);
							setRefreshTokenCookie(event, session.refreshToken);
						})
						.catch(() => {
							// Silent refresh failed — user stays logged in until expiry
						});
				}
			}
		} else if (payload && isTokenExpired(payload) && isLocalJwt(payload)) {
			// Expired local token — attempt refresh before giving up
			const refreshToken = event.cookies.get(COOKIE_REFRESH_TOKEN) ?? null;
			if (refreshToken) {
				try {
					const session = await rotateRefreshToken(refreshToken);
					const newPayload = decodeJwtPayload(session.token);
					if (newPayload) {
						setAccessTokenCookie(event, session.token);
						setRefreshTokenCookie(event, session.refreshToken);
						event.locals.user = normalisedUser(newPayload);
						event.locals.token = session.token;
						event.locals.authProvider = 'Local';
					}
				} catch {
					// Refresh failed — clear stale cookies
					clearAuthCookies(event);
				}
			} else {
				clearAuthCookies(event);
			}
		} else if (!payload) {
			// Malformed token — clear it
			clearAuthCookies(event);
		}
	}

	// Admin route protection
	const path = event.url.pathname;
	const isAdminRoute = path.startsWith('/admin') || path.startsWith('/auth/callback');
	const isPublicAdminRoute = ADMIN_PUBLIC_ROUTES.some((r) => path === r || path.startsWith(r));

	if (isAdminRoute && !isPublicAdminRoute && !event.locals.user) {
		redirect(302, `/admin/login?redirectTo=${encodeURIComponent(path)}`);
	}

	return resolve(event);
};
