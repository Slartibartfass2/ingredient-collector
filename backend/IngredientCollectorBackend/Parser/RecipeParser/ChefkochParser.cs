using AngleSharp.Dom;
using AngleSharp.Html.Dom;
using IngredientCollectorBackend.Model;

namespace IngredientCollectorBackend.Parser.RecipeParser;

public class ChefkochParser(ILogger<ChefkochParser> logger) : IParser {
    public RecipeParsingResult ParseRecipe(IHtmlDocument document, ParsingJob job) {
        var recipeNameElements = document.GetElementsByClassName("recipe-header")
            .SelectMany(e => e.GetElementsByTagName("h1"))
            .ToList();
        var servingsElements = document.GetElementsByClassName("recipe-servings")
            .SelectMany(e => e.GetElementsByTagName("input"))
            .Where(HtmlHelper.HasIntValueAttribute)
            .Cast<IHtmlInputElement>()
            .ToList();
        var ingredientElements = document.GetElementsByClassName("ingredients")
            .SelectMany(e => e.GetElementsByTagName("tbody"))
            .SelectMany(e => e.GetElementsByTagName("tr"))
            .ToList();

        ParsingHelper.VerifyRecipeWebsiteStructure(job.Url, recipeNameElements, servingsElements, ingredientElements);

        // Recipe Name
        var recipeName = recipeNameElements[0].TextContent.Trim();

        // Servings
        var servings = int.Parse(servingsElements[0].Value);

        return ParsingHelper.CreateResultFromIngredientParsing(
            ingredientElements,
            job,
            servings,
            recipeName,
            ParseIngredient
        );
    }

    private IngredientParsingResult ParseIngredient(IElement element, Uri url, string locale) {
        return new IngredientParsingResult(new List<Ingredient>());
    }
}
