using IngredientCollectorBackend.Model;
using IngredientCollectorBackend.Parser.RecipeParser;

namespace IngredientCollectorBackend.Parser;

/// <summary>
/// Registry for recipe parsers. This class maps all parser types to their respective implementations with their
/// supported website URLs.
/// </summary>
public static class ParserRegistry {
    private static readonly ILoggerFactory LoggerFactory =
        Microsoft.Extensions.Logging.LoggerFactory.Create(builder => builder.AddConsole().AddDebug());

    private static readonly Dictionary<ParserType, ParserMetadata> Registry = new() {
        {
            ParserType.KptnCook,
            new ParserMetadata(
                ParserType.KptnCook,
                ["mobile.kptncook.com", "share.kptncook.com"],
                new KptnCookParser(LoggerFactory.CreateLogger<KptnCookParser>())
            )
        }, {
            ParserType.Chefkoch,
            new ParserMetadata(
                ParserType.Chefkoch,
                ["www.chefkoch.de"],
                new ChefkochParser(LoggerFactory.CreateLogger<ChefkochParser>())
            )
        }
    };

    /// <summary>
    /// Returns a list of all supported websites by their host name.
    /// </summary>
    public static IEnumerable<string> GetSupportedWebsites() =>
        Registry.Values.SelectMany(x => x.SupportedWebsiteHosts);

    /// <summary>
    /// Returns the parser metadata that contains the parser that is capable of parsing the recipe on the website of the
    /// passed <c>url</c> or null if no parser in the registry supports this URL.
    /// </summary>
    /// <param name="url">The URL of the recipe.</param>
    /// <returns>The parser metadata for the passed website or null.</returns>
    public static ParserMetadata? GetParserMetadataForWebsite(Uri url) => Registry.Values.FirstOrDefault(metadata =>
        metadata.SupportedWebsiteHosts.Any(host => url.Host == host)
    );
}
