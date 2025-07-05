namespace IngredientCollectorBackend.Model;

/// <summary>
/// Data class that represents the result of a <c>ParsingJob</c>.
/// </summary>
/// <param name="Recipe">The parsed recipe or null if an error occurred.</param>
public record RecipeParsingResult(Recipe? Recipe);
