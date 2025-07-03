namespace IngredientCollectorBackend.Model;

/// <summary>
/// Data class that holds information about a single recipe.
/// </summary>
/// <param name="Ingredients">The ingredients of the recipe.</param>
/// <param name="Name">The name of the recipe, e.g. "Shepherds Pie".</param>
/// <param name="Servings">The number of servings of the recipe.</param>
public record Recipe(IEnumerable<Ingredient> Ingredients, string Name, int Servings);
