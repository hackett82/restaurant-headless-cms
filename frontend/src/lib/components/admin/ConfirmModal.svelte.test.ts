import { render } from 'vitest-browser-svelte';
import { expect, test, vi } from 'vitest';
import ConfirmModal from './ConfirmModal.svelte';

test('renders title and message', async () => {
  const screen = render(ConfirmModal, {
    title: 'Delete Item',
    message: 'Are you sure you want to delete this?',
    onconfirm: vi.fn(),
    oncancel: vi.fn()
  });
  await expect.element(screen.getByRole('dialog')).toBeInTheDocument();
  await expect.element(screen.getByText('Delete Item')).toBeInTheDocument();
  await expect.element(screen.getByText('Are you sure you want to delete this?')).toBeInTheDocument();
});

test('renders default confirm and cancel labels', async () => {
  const screen = render(ConfirmModal, {
    title: 'Title',
    message: 'Msg',
    onconfirm: vi.fn(),
    oncancel: vi.fn()
  });
  await expect.element(screen.getByText('Delete')).toBeInTheDocument();
  await expect.element(screen.getByText('Cancel')).toBeInTheDocument();
});

test('renders custom button labels', async () => {
  const screen = render(ConfirmModal, {
    title: 'Title',
    message: 'Msg',
    confirmLabel: 'Remove',
    cancelLabel: 'Go Back',
    onconfirm: vi.fn(),
    oncancel: vi.fn()
  });
  await expect.element(screen.getByText('Remove')).toBeInTheDocument();
  await expect.element(screen.getByText('Go Back')).toBeInTheDocument();
});

test('calls onconfirm when confirm button clicked', async () => {
  const onconfirm = vi.fn();
  const screen = render(ConfirmModal, {
    title: 'Title',
    message: 'Msg',
    onconfirm,
    oncancel: vi.fn()
  });
  await screen.getByText('Delete').click();
  expect(onconfirm).toHaveBeenCalledOnce();
});

test('calls oncancel when cancel button clicked', async () => {
  const oncancel = vi.fn();
  const screen = render(ConfirmModal, {
    title: 'Title',
    message: 'Msg',
    onconfirm: vi.fn(),
    oncancel
  });
  await screen.getByText('Cancel').click();
  expect(oncancel).toHaveBeenCalledOnce();
});

test('calls oncancel when overlay backdrop clicked', async () => {
  const oncancel = vi.fn();
  const { container } = render(ConfirmModal, {
    title: 'Title',
    message: 'Msg',
    onconfirm: vi.fn(),
    oncancel
  });
  const overlay = container.querySelector('.overlay') as HTMLElement;
  overlay.click();
  expect(oncancel).toHaveBeenCalledOnce();
});

test('has role=dialog and aria-modal=true', async () => {
  const screen = render(ConfirmModal, {
    title: 'Title',
    message: 'Msg',
    onconfirm: vi.fn(),
    oncancel: vi.fn()
  });
  const dialog = screen.getByRole('dialog');
  await expect.element(dialog).toHaveAttribute('aria-modal', 'true');
});

test('danger variant applies danger class to confirm button', async () => {
  const { container } = render(ConfirmModal, {
    title: 'Title',
    message: 'Msg',
    variant: 'danger',
    onconfirm: vi.fn(),
    oncancel: vi.fn()
  });
  const btn = container.querySelector('.btn-confirm') as HTMLElement;
  expect(btn.classList.contains('danger')).toBe(true);
});
