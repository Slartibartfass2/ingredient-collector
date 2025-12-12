using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using IngredientCollectorBackend.Parser.RecipeParser;
using IngredientCollectorBackend.Tests.Parser.RecipeParser.TestFiles;
using NUnit.Framework;

namespace IngredientCollectorBackend.Tests.Parser.RecipeParser;

[TestFixture]
[TestOf(typeof(KptnCookParser))]
public class KptnCookParserTest : RecipeParserTest {
    private static string TestFilesDirectoryPath => Path.Combine(TestFilesParentDirectory, "KptnCook");

    private static IEnumerable<ParserTestFile> TestFiles => GetTestFiles(TestFilesDirectoryPath);

    [TestCaseSource(nameof(TestFiles))]
    public async Task TestParseFile(ParserTestFile testFile) => await TestParserTestFile(testFile);
}
