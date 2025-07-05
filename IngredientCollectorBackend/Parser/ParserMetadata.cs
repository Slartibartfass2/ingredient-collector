using IngredientCollectorBackend.Model;

namespace IngredientCollectorBackend.Parser;

/// <summary>
/// Metadata class for IParser implementations and their supported website hosts.
/// </summary>
/// <param name="parserType">The type of the parser.</param>
/// <param name="supportedWebsiteHosts">The hosts that are supported by the parser.</param>
/// <param name="parserInstance">The parser instance.</param>
public class ParserMetadata(ParserType parserType, IEnumerable<string> supportedWebsiteHosts, IParser parserInstance) {
    public ParserType ParserType { get; } = parserType;
    public IEnumerable<string> SupportedWebsiteHosts { get; } = supportedWebsiteHosts;
    public IParser ParserInstance { get; } = parserInstance;
}
