namespace IngredientCollectorBackend.Model.Exception;

/// <summary>
/// Exception that occurs when fetching a recipe website with the passed <c>url</c> failed.
/// </summary>
public class FailedWebsiteFetchingException(string url, System.Exception? cause = null)
    : IngredientCollectorException(url, cause);
