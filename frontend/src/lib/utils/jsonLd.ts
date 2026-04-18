import type { LocationDto } from '$lib/types/api';

// ─── Location page schemas ────────────────────────────────────────────────────
// Used on every /locations/{state}/{city}/{slug} page.
// Patterns confirmed from live pfchangs.com RioSEO location pages.

export function buildRestaurantJsonLd(location: LocationDto): Record<string, unknown> {
	const state = location.state.toLowerCase();
	const city = location.city.toLowerCase().replace(/\s+/g, '-');
	const url = `https://pfchangs.com/locations/${state}/${city}/${location.slug}`;

	return {
		'@context': 'https://schema.org',
		'@type': 'Restaurant',
		name: `P.F. Chang's ${location.name}`,
		address: {
			'@type': 'PostalAddress',
			streetAddress: location.address,
			addressLocality: location.city,
			addressRegion: location.state,
			postalCode: location.zip,
			addressCountry: 'US'
		},
		telephone: location.phone,
		geo: {
			'@type': 'GeoCoordinates',
			latitude: location.latitude,
			longitude: location.longitude
		},
		servesCuisine: ['Asian', 'Chinese', 'American'],
		priceRange: '$$',
		url,
		hasMenu: 'https://pfchangs.com/order'
	};
}

export function buildFaqJsonLd(location: LocationDto): Record<string, unknown> {
	return {
		'@context': 'https://schema.org',
		'@type': 'FAQPage',
		mainEntity: [
			{
				'@type': 'Question',
				name: `What are the hours for P.F. Chang's ${location.name}?`,
				acceptedAnswer: {
					'@type': 'Answer',
					text:
						`Please visit our location page or call ${location.phone} ` +
						`for current hours at P.F. Chang's ${location.name}.`
				}
			},
			{
				'@type': 'Question',
				name: `Where is P.F. Chang's ${location.name} located?`,
				acceptedAnswer: {
					'@type': 'Answer',
					text:
						`P.F. Chang's ${location.name} is located at ` +
						`${location.address}, ${location.city}, ` +
						`${location.state} ${location.zip}.`
				}
			},
			{
				'@type': 'Question',
				name: `Does P.F. Chang's ${location.name} offer takeout or delivery?`,
				acceptedAnswer: {
					'@type': 'Answer',
					text: `Yes. Order online at pfchangs.com/order or call ${location.phone}.`
				}
			},
			{
				'@type': 'Question',
				name: `Does P.F. Chang's ${location.name} take reservations?`,
				acceptedAnswer: {
					'@type': 'Answer',
					text:
						`Yes. Make a reservation online at pfchangs.com/reserve ` +
						`or call ${location.phone}.`
				}
			}
		]
	};
}

// ─── Homepage schema ──────────────────────────────────────────────────────────

export function buildWebsiteJsonLd(): Record<string, unknown> {
	return {
		'@context': 'https://schema.org',
		'@type': 'WebSite',
		name: "P.F. Chang's",
		url: 'https://pfchangs.com',
		potentialAction: {
			'@type': 'SearchAction',
			target: {
				'@type': 'EntryPoint',
				urlTemplate: 'https://pfchangs.com/search?q={search_term_string}'
			},
			'query-input': 'required name=search_term_string'
		}
	};
}
