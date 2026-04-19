import { redirect } from '@sveltejs/kit';
import type { RequestHandler } from './$types';

function logout(cookies: Parameters<RequestHandler>[0]['cookies']): never {
	cookies.delete('access_token', { path: '/' });
	cookies.delete('refresh_token', { path: '/' });
	throw redirect(302, '/admin/login');
}

export const GET: RequestHandler = ({ cookies }) => logout(cookies);
export const POST: RequestHandler = ({ cookies }) => logout(cookies);
