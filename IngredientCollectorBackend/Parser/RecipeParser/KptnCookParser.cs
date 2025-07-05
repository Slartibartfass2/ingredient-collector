using System.Text.RegularExpressions;
using AngleSharp.Dom;
using AngleSharp.Html.Dom;
using AngleSharp.Text;
using IngredientCollectorBackend.Model;

namespace IngredientCollectorBackend.Parser.RecipeParser;

/// <summary>
/// Parser implementation for <c>ParserType.KptnCook</c>.
/// </summary>
public partial class KptnCookParser(ILogger<KptnCookParser> logger) : IParser {
    [GeneratedRegex("[0-9]+")]
    private static partial Regex ServingsRegex();

    public RecipeParsingResult ParseRecipe(IHtmlDocument document, ParsingJob job) {
        var recipeNameElements = document.GetElementsByClassName("kptn-recipetitle");
        var servingsElements = document.GetElementsByClassName("kptn-person-count");
        var listContainers = document.GetElementsByClassName("col-md-offset-3");

        logger.LogTrace("Recipe Name Elements: {RecipeNameElements}", recipeNameElements);
        logger.LogTrace("Serving Elements: {ServingsElements}", servingsElements);
        logger.LogTrace("List Containers: {ListContainers}", listContainers);

        // Check whether lists are empty

        // Recipe Name
        var recipeName = recipeNameElements.First().TextContent.Trim();

        // Servings
        var servingsDescription = servingsElements.First().TextContent.Trim();
        var servingsMatch = ServingsRegex().Match(servingsDescription).Value;
        var servings = int.Parse(servingsMatch);
        var servingsMultiplier = job.Servings / servings;

        // Ingredients
        var ingredientElements = listContainers[2].Children.Skip(2);

        return ParsingHelper.CreateResultFromIngredientParsing(
            ingredientElements,
            job,
            servingsMultiplier,
            recipeName,
            ParseIngredient
        );
    }

    private IngredientParsingResult ParseIngredient(
        IElement element,
        double servingsMultiplier,
        Uri url,
        string locale
    ) {
        var name = "";
        var nameElements = element.GetElementsByClassName("kptn-ingredient");
        if (nameElements.Length != 0) {
            name = nameElements.First().TextContent.Trim();
        } else {
            // TODO: else error
            logger.LogError("No ingredient name found for recipe {Url} and element {Element}", url, element.OuterHtml);
        }

        var amount = 0.0;
        var unit = "";
        var measureElements = element.GetElementsByClassName("kptn-ingredient-measure");
        if (measureElements.Length == 0) {
            // Return ingredient with only a name, e.g, 'Salt'
            return new IngredientParsingResult([new Ingredient(amount, unit, name)]);
        }

        var amountUnitStrings = measureElements.First().TextContent.Trim().SplitSpaces();
        var amountString = amountUnitStrings[0];
        var parsedAmount = AmountParser.TryParseAmount(amountString, locale);

        if (parsedAmount != null) {
            amount = parsedAmount.Value * servingsMultiplier;
        } else {
            // TODO: else add log error
            logger.LogError(
                "No ingredient amount found for recipe {Url} and element {Element}",
                url,
                element.OuterHtml
            );
        }

        if (amountUnitStrings.Length == 2) {
            unit = amountUnitStrings[1];
        }

        return new IngredientParsingResult([new Ingredient(amount, unit, name)]);
    }
}
