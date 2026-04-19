import { render } from 'vitest-browser-svelte';
import { expect, test, describe } from 'vitest';
import Page from './+page.svelte';
import type { CarouselSlideDto } from '$lib/types/api';

const layoutBase = { user: null, authProvider: null, previewMode: false };

function makeSlide(slotIndex: number, overrides: Partial<CarouselSlideDto> = {}): CarouselSlideDto {
	return {
		id: slotIndex,
		slotIndex,
		isEnabled: slotIndex <= 3,
		heroHeadline: `Headline ${slotIndex}`,
		heroSubheading: `Subheading ${slotIndex}`,
		primaryCTAText: 'Reserve',
		primaryCTAUrl: '/reservations',
		secondaryCTAText: null,
		secondaryCTAUrl: null,
		backgroundImageUrl: '/images/slide.jpg',
		backgroundVideoUrl: null,
		textPlacement: 'TopCenter',
		buttonPlacement: 'Center',
		updatedAt: '2026-01-01T00:00:00Z',
		...overrides
	};
}

const eightSlides = Array.from({ length: 8 }, (_, i) => makeSlide(i + 1));
const baseData = { ...layoutBase, slides: eightSlides };

describe('Admin carousel page', () => {
	test('renders 8 tabs', async () => {
		const screen = render(Page, { props: { data: baseData as any, form: null } });
		for (let i = 1; i <= 8; i++) {
			await expect.element(screen.getByRole('tab', { name: new RegExp(`Slide ${i}`) })).toBeInTheDocument();
		}
	});

	test('shows Slide 1 content by default (first tab active)', async () => {
		const screen = render(Page, { props: { data: baseData as any, form: null } });
		await expect.element(screen.getByRole('textbox', { name: /Hero Headline/ }).first()).toHaveValue('Headline 1');
	});

	test('switching to tab 2 activates tab 2', async () => {
		const screen = render(Page, { props: { data: baseData as any, form: null } });
		const tab2 = screen.getByRole('tab', { name: /Slide 2/ });
		await tab2.click();
		await expect.element(tab2).toHaveClass('tab--active');
	});

	test('Text Placement dropdown defaults to TopCenter', async () => {
		const screen = render(Page, { props: { data: baseData as any, form: null } });
		const select = screen.getByLabelText(/Text Placement/).first();
		await expect.element(select).toHaveValue('TopCenter');
	});

	test('Text Placement dropdown has all three options', async () => {
		// All 8 panels are in the DOM; use first() to scope to the active (visible) panel
		const screen = render(Page, { props: { data: baseData as any, form: null } });
		await expect.element(screen.getByRole('option', { name: 'Top Left' }).first()).toBeInTheDocument();
		await expect.element(screen.getByRole('option', { name: 'Top Center' }).first()).toBeInTheDocument();
		await expect.element(screen.getByRole('option', { name: 'Top Right' }).first()).toBeInTheDocument();
	});

	test('Button Placement radio group has Left, Center, Right options', async () => {
		const screen = render(Page, { props: { data: baseData as any, form: null } });
		await expect.element(screen.getByRole('radio', { name: 'Left' }).first()).toBeInTheDocument();
		await expect.element(screen.getByRole('radio', { name: 'Center' }).first()).toBeInTheDocument();
		await expect.element(screen.getByRole('radio', { name: 'Right' }).first()).toBeInTheDocument();
	});

	test('Center radio is checked by default', async () => {
		const screen = render(Page, { props: { data: baseData as any, form: null } });
		await expect.element(screen.getByRole('radio', { name: 'Center' }).first()).toBeChecked();
	});

	test('success alert appears for the saved slide', async () => {
		const screen = render(Page, {
			props: { data: baseData as any, form: { savedSlot: 1, success: true } }
		});
		await expect.element(screen.getByText(/Slide 1 saved/)).toBeVisible();
	});

	test('error alert appears for the failed slide', async () => {
		const screen = render(Page, {
			props: { data: baseData as any, form: { slotIndex: 1, error: 'Server error.' } }
		});
		await expect.element(screen.getByText('Server error.')).toBeVisible();
	});

	test('disabled slide shows Hidden from site badge', async () => {
		const slides = eightSlides.map((s) => ({ ...s, isEnabled: false }));
		const screen = render(Page, {
			props: { data: { ...layoutBase, slides } as any, form: null }
		});
		await expect.element(screen.getByText('Hidden from site').first()).toBeVisible();
	});

	test('Hero Headline field has a descriptive field-hint', async () => {
		const screen = render(Page, { props: { data: baseData as any, form: null } });
		await expect.element(screen.getByText(/Main title displayed on the slide/).first()).toBeVisible();
	});
});
