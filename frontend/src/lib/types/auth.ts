export type UserRole =
	| 'SuperAdmin'
	| 'ContentEditor'
	| 'LocationManager'
	| 'Viewer';

// ─── Microsoft Entra ID JWT claims ───────────────────────────────────────────
// Present in tokens issued by Microsoft login.microsoftonline.com
export interface MicrosoftJwtPayload {
	oid: string;                  // Object ID — stable unique AAD user identifier
	sub: string;                  // Subject — unique per app, prefer oid
	preferred_username: string;   // UPN / email address
	name: string;                 // Display name
	email?: string;               // Optional — only if email claim configured
	tid: string;                  // Tenant ID — validate against known tenant
	aud: string;                  // Audience — validate against app client ID
	iss: string;                  // Issuer — 'https://login.microsoftonline.com/...'
	exp: number;
	iat: number;
	nbf: number;
	roles?: string[];             // App role assignments — maps to UserRole
}

// ─── Local dev/test JWT claims ────────────────────────────────────────────────
// Present in tokens issued by our own .NET API when Auth:LocalAuthEnabled=true
// Identified by iss='pfchangs-local'
export interface LocalJwtPayload {
	sub: string;                  // Our database user ID
	email: string;
	name: string;
	role: UserRole;               // Embedded directly — no roles[] array
	punchhUserId: string | null;
	iss: string;                  // Always 'pfchangs-local'
	aud: string;
	exp: number;
	iat: number;
}

// Union type — hooks.server.ts uses the iss claim to discriminate
export type JwtPayload = MicrosoftJwtPayload | LocalJwtPayload;

// Type guard for discriminating at runtime
export function isLocalJwt(payload: JwtPayload): payload is LocalJwtPayload {
	return payload.iss === 'pfchangs-local';
}

export function isMicrosoftJwt(
	payload: JwtPayload
): payload is MicrosoftJwtPayload {
	return payload.iss.startsWith('https://login.microsoftonline.com/');
}

// ─── Normalised user shape ────────────────────────────────────────────────────
// How the rest of the app sees the authenticated user regardless of
// which auth provider was used
export interface AuthUser {
	id: string;                   // oid (Entra) or sub (Local)
	email: string;                // preferred_username (Entra) or email (Local)
	name: string;                 // name claim (both)
	role: UserRole;               // roles[0] (Entra) or role (Local)
	punchhUserId: string | null;  // from DB — not in the token
	authProvider: 'Local' | 'Entra';
}

// ─── Auth configuration ───────────────────────────────────────────────────────
// Returned by GET /api/auth/config
// Tells the frontend which login UI to show
export interface AuthConfigDto {
	localAuthEnabled: boolean;
	provider: 'Local' | 'Entra' | 'Both';
	entra: {
		clientId: string;           // Public — safe in browser
		tenantId: string;           // Public — safe in browser
		redirectUri: string;
		scopes: string[];
	} | null;                     // null when provider = 'Local'
}

// ─── Session response types ───────────────────────────────────────────────────

// Returned by POST /api/auth/login (local auth only)
export interface LocalSessionDto {
	user: AuthUser;
	token: string;               // LocalJwtPayload inside
	refreshToken: string;        // Opaque rotation token
}

// Returned by POST /api/auth/aad-callback (Entra auth)
export interface AadSessionDto {
	user: AuthUser;
	sessionToken: string;        // Our own short-lived token after AAD validation
}
