using AngleSharp.Dom;
using AngleSharp.Html.Dom;

namespace IngredientCollectorBackend.Parser;

public static class HtmlHelper {
    /// <summary>
    /// Checks whether the passed <c>element</c> has a "value" attribute with an integer value.
    /// </summary>
    /// <param name="element">The element to check.</param>
    /// <returns>True if there's an integer value attribute; false otherwise.</returns>
    public static bool HasIntValueAttribute(IElement element) {
        if (!element.HasAttribute("value")) {
            return false;
        }

        var inputElement = element as IHtmlInputElement;

        return int.TryParse(inputElement?.Attributes["value"]?.Value, out _);
    }
}
