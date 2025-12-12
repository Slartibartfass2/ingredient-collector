using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using FluentAssertions;
using IngredientCollectorBackend.Manager;
using IngredientCollectorBackend.Model;
using IngredientCollectorBackend.Tests.Parser.RecipeParser.TestFiles;
using Microsoft.Extensions.Logging;
using NUnit.Framework;

namespace IngredientCollectorBackend.Tests.Parser.RecipeParser;

public abstract class RecipeParserTest {
    private static readonly ILogger<RecipeManager> Logger =
        LoggerFactory.Create(b => b.AddConsole()).CreateLogger<RecipeManager>();

    private static readonly HttpClient Client = new();

    protected static string TestFilesParentDirectory => Path.Combine(
        AppDomain.CurrentDomain.BaseDirectory,
        @"..\..\..",
        "Parser",
        "RecipeParser",
        "TestFiles"
    );

    protected static IEnumerable<ParserTestFile> GetTestFiles(string testFilesDirectoryPath) =>
        Directory.GetFiles(testFilesDirectoryPath, "*.json")
            .Select(file => JsonSerializer.Deserialize<ParserTestFile>(
                    File.ReadAllText(file),
                    TestHelper.SerializerOptions
                )
            );

    protected static async Task TestParserTestFile(ParserTestFile testFile) {
        var testJob = testFile.Job;
        var job = new ParsingJob(testJob.Url, testJob.Servings, testJob.Locale);
        var result = await new RecipeManager(Logger, Client).GetRecipeParsingResult(job);

        result.Recipe.Should().NotBeNull();
        var actual = result.Recipe.As<Recipe>();
        var expected = testFile.Recipe;

        // First match the name
        actual.Name.Should().BeEquivalentTo(expected.Name);

        // Check whether ingredient lists match
        var missingExpected = (from expectedIngredient in expected.Ingredients
                               let isInActual = actual.Ingredients.Contains(expectedIngredient)
                               where !isInActual
                               select expectedIngredient).ToList();
        var missingActual = (from actualIngredient in actual.Ingredients
                             let isInExpected = expected.Ingredients.Contains(actualIngredient)
                             where !isInExpected
                             select actualIngredient).ToList();

        var message = "";

        // If there are ingredients missing in the expected list, then add it to the failure output
        if (missingExpected.Count > 0) {
            var missingExpectedIngredientsString = string.Join("\n", missingExpected.Select(i => $"- {i}"));
            message += $"The following ingredients weren't found in the actual recipe '{expected.Name}':"
                       + $"\n{missingExpectedIngredientsString}'";
        }

        // If there are ingredients missing in the actual list, then add it to the failure output
        if (missingActual.Count > 0) {
            if (message.Length > 0) {
                message += "\n";
            }

            var missingActualIngredientsString = string.Join("\n", missingActual.Select(i => $"- {i}"));
            message += $"The following ingredients weren't found in the expected recipe '{expected.Name}':"
                       + $"\n{missingActualIngredientsString}'";
        }

        if (message.Length > 0) {
            Assert.Fail(message);
        }
    }
}
