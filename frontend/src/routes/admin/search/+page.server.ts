import { fail, redirect } from '@sveltejs/kit';
import type { Actions, PageServerLoad } from './$types';

interface SearchConfigDto {
	id: number;
	pagesEnabled: boolean;
	promotionsEnabled: boolean;
	locationsEnabled: boolean;
	maxResultsPerCategory: number;
	minQueryLength: number;
}

interface PageData {
	config: SearchConfigDto;
	saved: boolean;
}

export const load: PageServerLoad = async ({ locals, fetch }): Promise<PageData> => {
	const token = locals.token;
	if (!token) redirect(302, '/admin/login');

	const res = await fetch('http://localhost:5000/api/admin/search-config', {
		headers: { Authorization: `Bearer ${token}` }
	});

	if (!res.ok) {
		return {
			config: {
				id: 1,
				pagesEnabled: true,
				promotionsEnabled: true,
				locationsEnabled: true,
				maxResultsPerCategory: 10,
				minQueryLength: 2
			},
			saved: false
		};
	}

	const envelope = await res.json();
	return { config: envelope.data, saved: false };
};

export const actions: Actions = {
	save: async ({ request, locals, fetch }) => {
		const token = locals.token;
		if (!token) return fail(401, { error: 'Unauthorized' });

		const form = await request.formData();

		const body = {
			pagesEnabled: form.get('pagesEnabled') === 'on',
			promotionsEnabled: form.get('promotionsEnabled') === 'on',
			locationsEnabled: form.get('locationsEnabled') === 'on',
			maxResultsPerCategory: Number(form.get('maxResultsPerCategory') ?? 10),
			minQueryLength: Number(form.get('minQueryLength') ?? 2)
		};

		const res = await fetch('http://localhost:5000/api/admin/search-config', {
			method: 'PUT',
			headers: {
				'Content-Type': 'application/json',
				Authorization: `Bearer ${token}`
			},
			body: JSON.stringify(body)
		});

		if (!res.ok) {
			const envelope = await res.json();
			const firstError = envelope.errors
				? Object.values(envelope.errors as Record<string, string[]>).flat()[0]
				: 'Failed to save.';
			return fail(400, { error: firstError });
		}

		const envelope = await res.json();
		return { config: envelope.data, saved: true };
	}
};
