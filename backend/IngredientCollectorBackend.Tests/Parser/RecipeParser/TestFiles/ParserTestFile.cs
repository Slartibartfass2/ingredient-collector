namespace IngredientCollectorBackend.Tests.Parser.RecipeParser.TestFiles;

/// <summary>
/// Structure of a parser test file. Used to test recipe parsers.
/// </summary>
/// <param name="Job">The job that is given to a certain recipe parser.</param>
/// <param name="Recipe">The resulting recipe for the parsing job.</param>
public record ParserTestFile(TestParsingJob Job, TestRecipe Recipe);
