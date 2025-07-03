namespace IngredientCollectorBackend.Model;

/// <summary>
/// Data class that holds the recipe url, the number of servings and the locale for a recipe to be parsed.
/// </summary>
/// <param name="Url">The URL of the recipe.</param>
/// <param name="Servings">The number of servings.</param>
/// <param name="Locale">The locale that should be used to parse the recipe.</param>
public record ParsingJob(Uri Url, int Servings, string Locale = "");
