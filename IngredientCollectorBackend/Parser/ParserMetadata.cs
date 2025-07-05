using IngredientCollectorBackend.Model;

namespace IngredientCollectorBackend.Parser;

/// <summary>
/// Metadata class for IParser implementations and their supported websites.
/// </summary>
/// <param name="parserType"></param>
/// <param name="supportedWebsites"></param>
/// <param name="parserClassType"></param>
public class ParserMetadata(ParserType parserType, IEnumerable<string> supportedWebsites, Type parserClassType) {
    public ParserType ParserType { get; } = parserType;
    public IEnumerable<string> SupportedWebsites { get; } = supportedWebsites;
    private Type ParserClassType { get; } = parserClassType;

    public IParser CreateParserInstance() => (IParser)Activator.CreateInstance(ParserClassType);
}
