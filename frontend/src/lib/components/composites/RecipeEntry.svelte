<script lang="ts">
    import { Input } from "$lib/components/ui/input/index.js";
    import type { Recipe } from "$lib/model/recipe";

    interface Props {
        recipe: Recipe;
    }

    let { recipe }: Props = $props();
</script>

<div class="flex w-full flex-row gap-2">
    <Input class="w-full" placeholder="Recipe URL" type="url" value={recipe.url} />
    <Input class="w-24" placeholder="Servings" type="number" value={recipe.servings} />
    <span>options</span>
</div>
