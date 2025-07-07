using AngleSharp.Dom;
using IngredientCollectorBackend.Model;
using IngredientCollectorBackend.Model.Exception;

namespace IngredientCollectorBackend.Parser;

public static class ParsingHelper {
    /// <summary>
    /// Parses the <c>elements</c> using the <c>parseIngredientFunc</c> with the provided arguments.
    /// </summary>
    /// <param name="elements">HTML elements representing ingredients.</param>
    /// <param name="job">The recipe parsing job.</param>
    /// <param name="servings">The number of servings that is used to multiply the amount of each ingredient.</param>
    /// <param name="recipeName">The name of the recipe.</param>
    /// <param name="parseIngredientFunc">
    /// The function that parses an HTML element to its representative ingredient(s).
    /// </param>
    /// <returns>The result of the parsed recipe.</returns>
    public static RecipeParsingResult CreateResultFromIngredientParsing(
        IEnumerable<IElement> elements,
        ParsingJob job,
        int servings,
        string recipeName,
        Func<IElement, Uri, string, IngredientParsingResult> parseIngredientFunc
    ) {
        // First, parse each element
        var ingredientParsingResults =
            elements.Select(element => parseIngredientFunc(element, job.Url, job.Locale));

        // Calculate servings multiplier
        var servingsMultiplier = job.Servings / servings;

        // Concat all ingredients to a single list
        var ingredients = ingredientParsingResults.SelectMany(result => result.Ingredients)
            .Select(i => i.WithAmount(i.Amount * servingsMultiplier));

        // Create resulting recipe
        return new RecipeParsingResult(new Recipe(ingredients, recipeName, job.Servings));
    }

    /// <summary>
    /// Verifies that the elements of the recipe website are valid.
    /// </summary>
    /// <exception cref="InvalidWebsiteStructureException">If the recipe website structure is invalid.</exception>
    public static void VerifyRecipeWebsiteStructure(
        Uri url,
        IEnumerable<IElement> recipeNameElements,
        IEnumerable<IElement> servingsElements,
        IEnumerable<IElement> ingredientElements
    ) {
        var numberOfRecipeNameElements = recipeNameElements.Count();
        var numberOfServingsElements = servingsElements.Count();
        var numberOfIngredientElements = ingredientElements.Count();

        // There has to be at exactly one recipe name element, exactly one servings element, and at least one ingredient
        // element
        if (numberOfRecipeNameElements != 1 || numberOfServingsElements != 1 || numberOfIngredientElements == 0) {
            throw new InvalidWebsiteStructureException(
                url,
                numberOfRecipeNameElements,
                numberOfServingsElements,
                numberOfIngredientElements
            );
        }
    }
}
