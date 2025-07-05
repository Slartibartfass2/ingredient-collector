using IngredientCollectorBackend.Model;
using IngredientCollectorBackend.Parser.RecipeParser;

namespace IngredientCollectorBackend.Parser;

/// <summary>
/// Registry for recipe parsers. This class maps all parser types to their respective implementations with their
/// supported website URLs.
/// </summary>
public static class ParserRegistry {
    private static readonly Dictionary<ParserType, ParserMetadata> Registry = new() {
        {
            ParserType.KptnCook,
            new ParserMetadata(
                ParserType.KptnCook,
                ["mobile.kptncook.com", "share.kptncook.com"],
                typeof(KptnCookParser)
            )
        }
    };

    /// <summary>
    /// Returns a list of all supported websites by their host name.
    /// </summary>
    public static IEnumerable<string> GetSupportedWebsites() => Registry.Values.SelectMany(x => x.SupportedWebsites);
}
