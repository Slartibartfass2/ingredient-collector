namespace IngredientCollectorBackend.Model;

/// <summary>
/// Data class that represents the result of parsing a HTML element representing an ingredient.
/// </summary>
/// <param name="Ingredients">
/// The list of parsed ingredients. Empty when an error occurred, 1 element when the parsing was successful, several
/// elements when HTML element contained more than one ingredient.
/// </param>
public record IngredientParsingResult(IEnumerable<Ingredient> Ingredients);
