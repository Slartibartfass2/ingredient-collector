<script lang="ts">
    import { Input } from "$lib/components/ui/input/index.js";
    import type { Recipe } from "$lib/model/recipe";
    import { EllipsisVertical } from "@lucide/svelte";
    import Button from "../ui/button/button.svelte";

    interface Props {
        recipe: Recipe;
    }

    let { recipe }: Props = $props();
</script>

<div class="flex w-full flex-row gap-2">
    <Input class="w-full" placeholder="Recipe URL" type="url" value={recipe.url} />
    <Input class="w-24" placeholder="Servings" type="number" value={recipe.servings} />
    <span class="flex flex-col justify-center"><EllipsisVertical /></span>
</div>
