<script lang="ts">
	let { title }: { title: string } = $props();
</script>

<h1 class="page-heading">{title}</h1>

<style>
	.page-heading {
		font-size: 24px;
		font-weight: 700;
		margin: 0 0 6px;
	}
</style>
