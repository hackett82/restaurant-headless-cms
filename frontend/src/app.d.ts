// Auth is handled by dual-auth: Microsoft Entra ID (production) and
// local username/password (development/testing).
// The user object is populated in hooks.server.ts after validating
// whichever token type is present in the access_token cookie.
// Auth:LocalAuthEnabled in appsettings controls which paths are active.

declare global {
	namespace App {
		interface Error {
			message: string;
			status?: number;
			code?: string;
		}

		interface Locals {
			user: {
				id: string;              // oid (Entra) or database ID (Local)
				email: string;           // preferred_username (Entra) or email (Local)
				name: string;            // display name from either provider
				role: 'SuperAdmin' | 'ContentEditor' | 'LocationManager' | 'Viewer';
				punchhUserId: string | null;
				authProvider: 'Local' | 'Entra';
			} | null;
			token: string | null;      // forwarded to .NET API as Bearer token
			previewMode: boolean;
			authProvider: 'Local' | 'Entra' | null;
		}

		interface PageData {
			user?: App.Locals['user'];
		}

		// interface PageState {}
		// interface Platform {}
	}
}

export {};
