<script lang="ts">
    import { page } from "$app/state";
    import { locales, localizeHref } from "$lib/paraglide/runtime";
    import "./layout.css";
    import favicon from "$lib/assets/favicon.svg";

    let { children } = $props();
</script>

<svelte:head><link href={favicon} rel="icon" /></svelte:head>

{@render children()}
<div style:display="none">
    {#each locales as locale (locale)}
        <!-- eslint-disable svelte/no-navigation-without-resolve -->
        <a href={localizeHref(page.url.pathname, { locale })}>
            {locale}
        </a>
    {/each}
</div>
