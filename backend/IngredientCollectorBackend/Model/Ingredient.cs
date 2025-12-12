namespace IngredientCollectorBackend.Model;

/// <summary>
/// Data class that holds information about a single ingredient.
/// </summary>
/// <param name="Amount">The amount of the ingredient, e.g. "2", "3.4".</param>
/// <param name="Unit">The unit of the ingredient, e.g. "ml", "g", "oz".</param>
/// <param name="Name">The name of the ingredient, e.g. "carrot", "apple".</param>
public record Ingredient(double Amount, string Unit, string Name) {
    public Ingredient WithAmount(double amount) => this with { Amount = amount };
}
