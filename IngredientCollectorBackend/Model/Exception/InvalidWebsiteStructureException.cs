namespace IngredientCollectorBackend.Model.Exception;

/// <summary>
/// Exception that occurs when a recipe website has an invalid structure in a way that the parsing can't continue.
/// </summary>
public class InvalidWebsiteStructureException(
    Uri url,
    int numberOfRecipeElements,
    int numberOfServingsElements,
    int numberOfIngredientElements
) : IngredientCollectorException(
    $"The recipe website with the Url '{url.OriginalString}' has an invalid structure. It has {numberOfRecipeElements} "
    + $"recipe elements, {numberOfServingsElements} servings elements and {numberOfIngredientElements} ingredient "
    + "elements."
);
