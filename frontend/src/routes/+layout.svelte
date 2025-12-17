<script lang="ts">
    import { page } from "$app/state";
    import { locales, localizeHref } from "$lib/paraglide/runtime";
    import "./layout.css";
    import favicon from "$lib/assets/favicon.svg";
    import { IS_IN_DEV_MODE } from "$lib/constants";

    let { children } = $props();

    if (IS_IN_DEV_MODE) {
        console.warn("Running in development mode");
    }
</script>

<svelte:head><link href={favicon} rel="icon" /></svelte:head>

<div class="mx-auto flex h-screen w-screen max-w-5xl flex-row px-6 py-10">
    {@render children()}
</div>

<div style:display="none">
    {#each locales as locale (locale)}
        <!-- eslint-disable svelte/no-navigation-without-resolve -->
        <a href={localizeHref(page.url.pathname, { locale })}>
            {locale}
        </a>
    {/each}
</div>

{#if IS_IN_DEV_MODE}
    <div
        class="absolute right-1 bottom-1 rounded-md bg-red-300 px-1.5 sm:bg-green-300 md:bg-yellow-300 lg:bg-blue-300 xl:bg-purple-300 2xl:bg-pink-300"
    >
        <div class="max-sm:visible sm:hidden">--</div>
        <div class="max-sm:hidden sm:visible md:hidden">sm</div>
        <div class="max-md:hidden md:visible lg:hidden">md</div>
        <div class="max-lg:hidden lg:visible xl:hidden">lg</div>
        <div class="max-xl:hidden xl:visible 2xl:hidden">xl</div>
        <div class="max-2xl:hidden 2xl:visible">2xl</div>
    </div>
{/if}
