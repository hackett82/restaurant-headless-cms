<svelte:options runes={true} />

<script lang="ts">
  interface Props {
    title: string;
    message: string;
    confirmLabel?: string;
    cancelLabel?: string;
    variant?: 'danger' | 'warning';
    onconfirm: () => void;
    oncancel: () => void;
  }

  const {
    title,
    message,
    confirmLabel = 'Delete',
    cancelLabel = 'Cancel',
    variant = 'danger',
    onconfirm,
    oncancel
  }: Props = $props();

  function handleKeydown(e: KeyboardEvent) {
    if (e.key === 'Escape') oncancel();
  }
</script>

<svelte:window onkeydown={handleKeydown} />

<!-- svelte-ignore a11y_click_events_have_key_events -->
<div class="overlay" role="presentation" onclick={oncancel}>
  <!-- svelte-ignore a11y_click_events_have_key_events a11y_no_noninteractive_element_interactions -->
  <div
    class="dialog"
    role="dialog"
    aria-modal="true"
    aria-labelledby="modal-title"
    aria-describedby="modal-message"
    tabindex="-1"
    onclick={(e) => e.stopPropagation()}
  >
    <h2 id="modal-title">{title}</h2>
    <p id="modal-message">{message}</p>
    <div class="actions">
      <button class="btn-confirm {variant}" onclick={onconfirm}>{confirmLabel}</button>
      <!-- svelte-ignore a11y_autofocus -->
      <button autofocus class="btn-cancel" onclick={oncancel}>{cancelLabel}</button>
    </div>
  </div>
</div>

<style>
  .overlay {
    position: fixed;
    inset: 0;
    background: rgba(0, 0, 0, 0.6);
    display: flex;
    align-items: center;
    justify-content: center;
    z-index: 2000;
  }

  .dialog {
    background: #fff;
    border-radius: 6px;
    padding: 2rem;
    max-width: 480px;
    width: 90%;
    box-shadow: 0 8px 32px rgba(0, 0, 0, 0.24);
  }

  h2 {
    margin: 0 0 0.75rem;
    font-size: 1.25rem;
    text-transform: none;
  }

  p {
    margin: 0 0 1.5rem;
    color: #444;
  }

  .actions {
    display: flex;
    gap: 0.75rem;
    justify-content: flex-end;
  }

  button {
    padding: 0.5rem 1.25rem;
    border-radius: 4px;
    border: none;
    font-weight: 700;
    cursor: pointer;
    font-size: 0.95rem;
  }

  .btn-cancel {
    background: #e5e5e5;
    color: #333;
  }

  .btn-cancel:hover {
    background: #d0d0d0;
  }

  .btn-confirm.danger {
    background: var(--pfc-red, #a6262f);
    color: #fff;
  }

  .btn-confirm.danger:hover {
    background: #8b1e26;
  }

  .btn-confirm.warning {
    background: #b45309;
    color: #fff;
  }

  .btn-confirm.warning:hover {
    background: #92400e;
  }
</style>
