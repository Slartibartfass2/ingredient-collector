namespace IngredientCollectorBackend.Model.Exception;

/// <summary>
/// Custom parent exception for all exceptions in this application.
/// </summary>
public abstract class IngredientCollectorException(string? message, System.Exception? cause = null)
    : System.Exception(message, cause);
