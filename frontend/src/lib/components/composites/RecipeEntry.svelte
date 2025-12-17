<script lang="ts">
    import { Input } from "$lib/components/ui/input/index.js";
    import type { Recipe } from "$lib/model/recipe";
    import { EllipsisVertical } from "@lucide/svelte";
    import { m } from "$lib/paraglide/messages";
    import * as DropdownMenu from "$lib/components/ui/dropdown-menu/index.js";

    interface Props {
        recipe: Recipe;
    }

    let { recipe }: Props = $props();

    const ariaLabel = m["recipe_entry.open_menu"]();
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
        <DropdownMenu.Root>
            <DropdownMenu.Trigger aria-label={ariaLabel}>
                {#snippet child({ props })}
                    <div {...props} class="flex flex-col justify-center hover:cursor-pointer">
                        <EllipsisVertical class="size-5" />
                    </div>
                {/snippet}
            </DropdownMenu.Trigger>
            <DropdownMenu.Content>
                <DropdownMenu.Group>
                    <DropdownMenu.Item onSelect={() => console.log("Remove me")}>
                        {m["recipe_entry.remove_recipe"]()}
                    </DropdownMenu.Item>
                    <DropdownMenu.Item onSelect={() => console.log("Modify me")}>
                        {m["recipe_entry.modify_recipe"]()}
                    </DropdownMenu.Item>
                    <DropdownMenu.Item onSelect={() => console.log("Add note to me")}>
                        {m["recipe_entry.add_note"]()}
                    </DropdownMenu.Item>
                </DropdownMenu.Group>
            </DropdownMenu.Content>
        </DropdownMenu.Root>
    </div>
</div>
