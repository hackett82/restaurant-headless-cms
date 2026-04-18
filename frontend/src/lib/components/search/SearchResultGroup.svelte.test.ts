import { render } from 'vitest-browser-svelte';
import { expect, test } from 'vitest';
import SearchResultGroup from './SearchResultGroup.svelte';

const sampleItems = [
  { id: 1, title: 'Home Page', slug: 'home', href: '/home' },
  { id: 2, title: 'Menu', slug: 'menu', href: '/menu' }
];

test('renders nothing when items array is empty', async () => {
  const { container } = render(SearchResultGroup, {
    heading: 'Pages',
    items: []
  });
  expect(container.querySelector('section')).toBeNull();
});

test('renders heading when items exist', async () => {
  const screen = render(SearchResultGroup, {
    heading: 'Pages',
    items: sampleItems
  });
  await expect.element(screen.getByText('Pages')).toBeInTheDocument();
});

test('renders one list item per result', async () => {
  const { container } = render(SearchResultGroup, {
    heading: 'Pages',
    items: sampleItems
  });
  const links = container.querySelectorAll('.result-link');
  expect(links).toHaveLength(2);
});

test('renders item titles', async () => {
  const screen = render(SearchResultGroup, {
    heading: 'Pages',
    items: sampleItems
  });
  await expect.element(screen.getByText('Home Page')).toBeInTheDocument();
  await expect.element(screen.getByText('Menu')).toBeInTheDocument();
});

test('renders correct href on each result link', async () => {
  const { container } = render(SearchResultGroup, {
    heading: 'Pages',
    items: sampleItems
  });
  const links = container.querySelectorAll<HTMLAnchorElement>('.result-link');
  expect(links[0].href).toContain('/home');
  expect(links[1].href).toContain('/menu');
});

test('renders thumbnail image when imageUrl is provided', async () => {
  const itemsWithImage = [
    { id: 1, title: 'Happy Hour', href: '/offers/happy-hour', imageUrl: '/images/happy-hour.jpg' }
  ];
  const { container } = render(SearchResultGroup, {
    heading: 'Promotions',
    items: itemsWithImage
  });
  const img = container.querySelector<HTMLImageElement>('.result-thumb');
  expect(img).not.toBeNull();
  expect(img!.src).toContain('/images/happy-hour.jpg');
});
