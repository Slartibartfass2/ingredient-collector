namespace IngredientCollectorBackend.Model;

/// <summary>
/// Types for parsers of supported recipe websites.
/// </summary>
public enum ParserType {
    /// <summary>
    /// Parser type for https://www.kptncook.com.
    /// </summary>
    KptnCook,

    /// <summary>
    /// Parser type for https://biancazapatka.com.
    /// </summary>
    BiancaZapatka,

    /// <summary>
    /// Parser type for https://www.eat-this.org.
    /// </summary>
    EatThis,

    /// <summary>
    /// Parser type for https://www.chefkoch.de.
    /// </summary>
    Chefkoch,

    /// <summary>
    /// Parser type for https://www.noracooks.com.
    /// </summary>
    NoraCooks,

    /// <summary>
    /// Parser type for https://simple-veganista.com.
    /// </summary>
    SimpleVeganista,
}
