import { fetchSearch } from '$lib/server/api';
import type { SearchResultsDto } from '$lib/types/api';
import { ApiError } from '$lib/types/api';

export interface PageData {
	query: string;
	results: SearchResultsDto | null;
	error: string | null;
}

export const load = async ({ url }: { url: URL }): Promise<PageData> => {
	const query = url.searchParams.get('q')?.trim() ?? '';

	if (!query) {
		return { query: '', results: null, error: null };
	}

	if (query.length < 2) {
		return { query, results: null, error: 'Search query must be at least 2 characters.' };
	}

	try {
		const results = await fetchSearch(query);
		return { query, results, error: null };
	} catch (err) {
		if (err instanceof ApiError) {
			const first = err.errors ? Object.values(err.errors).flat()[0] : err.message;
			return { query, results: null, error: first ?? 'Search failed.' };
		}
		return { query, results: null, error: 'Search is temporarily unavailable.' };
	}
};
