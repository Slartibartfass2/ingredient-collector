<script lang="ts">
    import RecipeEntry from "$lib/components/composites/RecipeEntry.svelte";
    import * as Tabs from "$lib/components/ui/tabs/index.js";
    import { Textarea } from "$lib/components/ui/textarea/index.js";
    import { Button } from "$lib/components/ui/button/index.js";
    import type { Recipe } from "$lib/model/recipe";
    import { m } from "$lib/paraglide/messages";

    let recipes = $state<Recipe[]>([
        { url: "http://localhost:5173/", servings: 2 },
        { url: "http://localhost:1234/", servings: 5 },
    ]);

    function addRecipe() {
        const newRecipe: Recipe = {
            url: "",
            servings: "" as unknown as number,
        };
        recipes = [...recipes, newRecipe];
    }
</script>

<main class="flex h-full w-full flex-col gap-6 rounded-xl border p-4">
    <section class="flex w-full flex-col items-center gap-6">
        <div class="flex w-full flex-col gap-3">
            {#each recipes as recipe, i (i)}
                <RecipeEntry {recipe} />
            {/each}
        </div>
        <div class="flex w-full flex-col gap-3">
            <Button class="w-full" onclick={() => addRecipe()} variant="secondary">
                {m["main_view.add_recipe_btn_txt"]()}
            </Button>
            <Button class="w-full">{m["main_view.collect_ingredients_btn_txt"]()}</Button>
        </div>
    </section>
    <section class="flex w-full flex-col gap-2">
        <div class="flex flex-row items-start">
            <Tabs.Root value="plaintext">
                <Tabs.List>
                    <Tabs.Trigger value="plaintext">{m["ingredients_output.plaintext"]()}</Tabs.Trigger>
                    <Tabs.Trigger value="markdown">{m["ingredients_output.markdown"]()}</Tabs.Trigger>
                </Tabs.List>
            </Tabs.Root>
        </div>
        <Textarea class="w-full resize-none" placeholder={m["ingredients_output.textarea_placeholder"]()} rows={12} />
    </section>
</main>
