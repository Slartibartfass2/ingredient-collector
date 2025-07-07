using AngleSharp.Dom;
using IngredientCollectorBackend.Model;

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
}
