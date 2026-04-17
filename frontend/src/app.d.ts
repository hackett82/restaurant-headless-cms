// See https://kit.svelte.dev/docs/types#app
// for information about these interfaces

declare global {
	namespace App {
		interface Error {
			message: string;
			status?: number;
			code?: string;
		}

		interface Locals {
			user: {
				id: string;
				email: string;
				role: 'SuperAdmin' | 'ContentEditor' | 'LocationManager' | 'Viewer';
				punchhUserId: string | null;
			} | null;
			token: string | null;
			previewMode: boolean;
		}

		interface PageData {
			user?: App.Locals['user'];
		}

		// interface PageState {}
		// interface Platform {}
	}
}

export {};
