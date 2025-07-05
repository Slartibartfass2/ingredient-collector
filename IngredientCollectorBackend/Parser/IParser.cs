using AngleSharp.Html.Dom;
using IngredientCollectorBackend.Model;

namespace IngredientCollectorBackend.Parser;

/// <summary>
/// Interface for all recipe parsers.
/// </summary>
public interface IParser {
    /// <summary>
    /// Parses a <c>IHtmlDocument</c> of a recipe website and uses the <c>ParsingJob</c> to create a
    /// <c>ParsingResult</c>.
    /// </summary>
    /// <param name="document">The retrieved HTML document of the recipe website.</param>
    /// <param name="job">
    /// The job, which is used to configure the language and calculate the correct ingredient amounts.
    /// </param>
    /// <returns>
    /// The <c>ParsingResult</c>, which either contains the successfully parsed recipe or information why the recipe
    /// couldn't be parsed.
    /// </returns>
    RecipeParsingResult ParseRecipe(IHtmlDocument document, ParsingJob job);
}
