namespace IngredientCollectorBackend.Model.Exception;

/// <summary>
/// Exception that occurs when no parser was found for the passed <c>url</c>.
/// </summary>
public class NoParserFoundException(string url)
    : IngredientCollectorException($"No recipe parser found for URL '{url}'");
