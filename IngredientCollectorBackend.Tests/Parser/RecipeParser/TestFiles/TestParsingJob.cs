using System;

namespace IngredientCollectorBackend.Tests.Parser.RecipeParser.TestFiles;

/// <summary>
/// Test data class for <c>ParsingJob</c>.
/// </summary>
public record TestParsingJob(Uri Url, int Servings, string Locale = "");
