<script lang="ts">
    import RecipeEntry from "$lib/components/composites/RecipeEntry.svelte";
    import * as Tabs from "$lib/components/ui/tabs/index.js";
    import { Textarea } from "$lib/components/ui/textarea/index.js";
    import { Button } from "$lib/components/ui/button/index.js";
    import type { Recipe } from "$lib/model/recipe";

    let recipes = $state<Recipe[]>([
        { url: "http://localhost:5173/", servings: 2 },
        { url: "http://localhost:1234/", servings: 5 },
    ]);

    function addRecipe() {
        const newRecipe: Recipe = {
            url: "",
            servings: 4,
        };
        recipes = [...recipes, newRecipe];
    }
</script>

<main class="flex h-full w-full flex-col gap-6">
    <section class="flex w-full flex-col items-center gap-6">
        <div class="flex w-full flex-col gap-3">
            {#each recipes as recipe, i (i)}
                <RecipeEntry {recipe} />
            {/each}
        </div>
        <div class="flex w-full flex-col gap-3">
            <Button class="w-full" onclick={() => addRecipe()} variant="secondary">Add Recipe</Button>
            <Button class="w-full">Collect Ingredients</Button>
        </div>
    </section>
    <section class="flex w-full flex-col gap-2">
        <div class="flex flex-row items-start">
            <Tabs.Root value="plain">
                <Tabs.List>
                    <Tabs.Trigger value="plain">Plaintext</Tabs.Trigger>
                    <Tabs.Trigger value="markdown">Markdown</Tabs.Trigger>
                </Tabs.List>
                <!-- <Tabs.Content value="account">Make changes to your account here.</Tabs.Content>
                <Tabs.Content value="password">Change your password here.</Tabs.Content> -->
            </Tabs.Root>
        </div>
        <Textarea class="w-full resize-none" placeholder="The collected ingredients are listed here." rows={12} />
    </section>
</main>
