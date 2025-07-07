using System.Collections.Generic;
using IngredientCollectorBackend.Model;

namespace IngredientCollectorBackend.Tests.Parser.RecipeParser.TestFiles;

/// <summary>
/// Test data class for <c>Recipe</c>.
/// </summary>
public record TestRecipe(IEnumerable<Ingredient> Ingredients, string Name);
