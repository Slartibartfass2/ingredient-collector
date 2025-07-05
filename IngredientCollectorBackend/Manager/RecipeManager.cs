using System.Diagnostics;
using AngleSharp.Html.Parser;
using IngredientCollectorBackend.Model;
using IngredientCollectorBackend.Parser;
using System.Net.Http.Headers;
using AngleSharp.Html.Dom;
using IngredientCollectorBackend.Model.Exception;

namespace IngredientCollectorBackend.Manager;

/// <summary>
/// Manager for turning parsing jobs into parsing results.
/// </summary>
public class RecipeManager(ILogger<RecipeManager> logger, HttpClient httpClient) {
    private readonly Stopwatch _stopwatch = new();

    /// <summary>
    /// Returns the <c>RecipeParsingResult</c> for the passed <c>job</c>.
    /// </summary>
    /// <param name="job">The parsing job for the recipe website.</param>
    /// <returns>The parsing result.</returns>
    public async Task<RecipeParsingResult> GetRecipeParsingResult(ParsingJob job) {
        var url = job.Url.OriginalString;
        logger.LogDebug("Processing job for recipe on website '{Url}'", url);

        // First get the parser for the job
        var recipeParser = GetParserForWebsite(job.Url);

        // Second fetch the website's HTML code
        var response = await FetchRecipeWebsite(job);

        // Third parse the HTML source to an accessible DOM object
        var document = await ParseHtmlSource(response.Content, url);

        // Fourth parse the HTML DOM object to a recipe
        return ParseHtmlDocument(recipeParser, document, job);
    }

    private IParser GetParserForWebsite(Uri url) {
        var urlString = url.OriginalString;
        // Get parser metadata form URL
        var parserMetadata = ParserRegistry.GetParserMetadataForWebsite(url);

        // If no parser is found, we have to abort the parsing
        if (parserMetadata == null) {
            logger.LogDebug("No parser found for website '{Url}'", urlString);
            throw new NoParserFoundException(urlString);
        }

        logger.LogDebug("Chose parser '{Type}' to parse '{Url}'", parserMetadata.ParserType, urlString);

        return parserMetadata.ParserInstance;
    }

    private async Task<HttpResponseMessage> FetchRecipeWebsite(ParsingJob job) {
        var url = job.Url.OriginalString;

        _stopwatch.Restart();

        httpClient.DefaultRequestHeaders.Clear();
        httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        httpClient.DefaultRequestHeaders.AcceptLanguage.Add(new StringWithQualityHeaderValue(job.Locale));

        HttpResponseMessage response;
        try {
            logger.LogTrace("Fetching recipe website '{Url}'", url);
            response = await httpClient.GetAsync(url);
        } catch (Exception e) {
            logger.LogError(e, "Couldn't fetch the recipe website '{Url}': {Message}", url, e.Message);
            throw new FailedWebsiteFetchingException(url, e);
        }

        _stopwatch.Stop();

        logger.LogTrace("Fetched recipe website '{Url}' in {Time}ms", url, _stopwatch.ElapsedMilliseconds);

        if (response.IsSuccessStatusCode) {
            return response;
        }

        logger.LogError("Fetching the recipe website '{Url}' wasn't successful: Code {Code}", url, response.StatusCode);
        throw new FailedWebsiteFetchingException(url);
    }

    private async Task<IHtmlDocument> ParseHtmlSource(HttpContent content, string url) {
        _stopwatch.Restart();

        logger.LogTrace("Parsing response body to HTML document of recipe '{Url}'", url);
        var documentString = await content.ReadAsStringAsync();
        var htmlParser = new HtmlParser();
        var document = await htmlParser.ParseDocumentAsync(documentString);

        _stopwatch.Stop();
        logger.LogTrace(
            "Parsed response body to HTML document of recipe '{Url}' in {Time}ms",
            url,
            _stopwatch.ElapsedMilliseconds
        );

        return document;
    }

    private RecipeParsingResult ParseHtmlDocument(IParser parser, IHtmlDocument document, ParsingJob job) {
        var url = job.Url.OriginalString;

        _stopwatch.Restart();

        logger.LogTrace("Parsing HTML document of recipe '{Url}'", url);
        var parsingResult = parser.ParseRecipe(document, job);

        _stopwatch.Stop();
        logger.LogTrace("Parsed HTML document of recipe '{Url}' in {Time}ms", url, _stopwatch.ElapsedMilliseconds);

        return parsingResult;
    }
}
