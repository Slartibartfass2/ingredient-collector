<script lang="ts">
    import { Input } from "$lib/components/ui/input/index.js";
    import type { Recipe } from "$lib/model/recipe";
    import { EllipsisVertical } from "@lucide/svelte";
    import { m } from "$lib/paraglide/messages";
    import Button from "../ui/button/button.svelte";

    interface Props {
        recipe: Recipe;
    }

    let { recipe }: Props = $props();

    const ariaLabel = m["recipe_entry.open_menu"]();

    function onOpenMenuClick() {
        console.log("Open menu");
    }
</script>

<div class="flex w-full flex-row gap-2.5">
    <Input class="w-full" placeholder={m["recipe_entry.url_placeholder"]()} type="url" value={recipe.url} />
    <div class="flex flex-row gap-0.5">
        <Input
            class="w-26.5 md:w-25"
            placeholder={m["recipe_entry.servings_placeholder"]()}
            type="number"
            value={recipe.servings}
        />
        <Button aria-label={ariaLabel} onclick={onOpenMenuClick} size="fit" variant="none">
            <EllipsisVertical class="size-5" />
        </Button>
    </div>
</div>
