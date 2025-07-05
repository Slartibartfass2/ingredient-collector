using System.Globalization;
using AngleSharp.Text;

namespace IngredientCollectorBackend.Parser;

/// <summary>
/// Helper class for parsing amount strings.
/// </summary>
public static class AmountParser {
    private static readonly string[] RangeChars = ["-", "–"];

    private static readonly string[] FractionChars = ["/", "⁄"];

    /// <summary>
    /// Fraction characters and their respective double value.
    /// </summary>
    private static readonly Dictionary<string, double> Fractions = new() {
        { "¼", 0.25 },
        { "½", 0.5 },
        { "¾", 0.75 },
        { "⅐", 0.1429 },
        { "⅑", 0.1111 },
        { "⅒", 0.1 },
        { "⅓", 0.3333 },
        { "⅔", 0.6667 },
        { "⅕", 0.2 },
        { "⅖", 0.4 },
        { "⅗", 0.6 },
        { "⅘", 0.8 },
        { "⅙", 0.1667 },
        { "⅚", 0.8333 },
        { "⅛", 0.125 },
        { "⅜", 0.375 },
        { "⅝", 0.625 },
        { "⅞", 0.875 },
    };

    /// <summary>
    /// Tries to parse the passed <c>amountString</c> to a double value or null if the parsing fails.
    /// <br />
    /// Parsing capabilities: <br />
    /// - simple numbers, e.g., '6,4' -> 6.4 <br />
    /// - ranges, e.g., '2-3' -> 2.5 <br />
    /// - fractions, e.g. '⅕' -> 0.2
    /// </summary>
    /// <param name="amountString">The amount as string.</param>
    /// <param name="locale">The locale used to parse decimal numbers.</param>
    /// <returns>The parsed value or null if it couldn't be parsed.</returns>
    public static double? TryParseAmount(string amountString, string locale) {
        // First check whether string can simply be parsed to a double
        if (double.TryParse(amountString, CultureInfo.GetCultureInfo(locale), out var amount)) {
            return amount;
        }

        var words = amountString.SplitSpaces();

        // Check whether input is empty or blank
        if (words.Length == 0) {
            return null;
        }

        return words.Length == 1
            ? TryParseSingleWordAmount(words[0], locale)
            : TryParseMultipleWordsAmount(words, locale);
    }

    public static double? TryParseSingleWordAmount(string word, string locale) {
        // First try to parse the word as range
        var range = TryParseRange(word, locale);
        if (range != null) {
            return range;
        }

        // Second try to parse the word as fraction
        var fraction = TryParseFraction(word, locale);
        if (fraction != null) {
            return fraction;
        }

        // Third try to parse the word as number in parentheses
        var number = TryParseNumberInParentheses(word, locale);
        if (number != null) {
            return number;
        }

        // At last check whether the word contains 'optional' meaning the amount can be zero
        if (word.Contains("optional", StringComparison.InvariantCultureIgnoreCase)) {
            return 0;
        }

        return null;
    }

    public static double? TryParseMultipleWordsAmount(IList<string> inputWords, string locale) {
        // First check whether words can be combined to a range or fraction
        var words = new List<string>();
        if (inputWords.Count >= 3) {
            for (var i = 0; i < inputWords.Count - 2; i++) {
                var input = inputWords[i] + inputWords[i + 1] + inputWords[i + 2];
                // First check whether 3 words are in parentheses, if so unwrap them
                // Then whether they represent a range or fraction
                var value = TryParseNumberInParentheses(input, locale)
                            ?? TryParseRange(input, locale) ?? TryParseFraction(input, locale);
                if (value != null) {
                    // Add parsed value to the list and continue checking
                    words.Add(value.Value.ToString(CultureInfo.GetCultureInfo(locale)));
                    i += 2;
                } else {
                    words.Add(inputWords[i]);
                }
            }
        } else {
            words = inputWords.ToList();
        }

        var parsedWords = words.Select(w => TryParseAmount(w, locale)).OfType<double>().ToList();

        // If there are several words representing numbers, we sum them
        // Example: 1 1/2 -> 1.5
        if (parsedWords.Count == words.Count) {
            return parsedWords.Sum();
        }

        // Sometimes there's a leading word, e.g., "approx." or "ca."
        if (parsedWords.Count == 1 && words.Count == 2) {
            return parsedWords[0];
        }

        return null;
    }

    /// <summary>
    /// Tries to parse the passed <c>rangeString</c> to a double value or null if the parsing fails.
    ///
    /// <example>
    /// Input: "1 - 3"
    /// <br />
    /// Output: 2 (average value)
    /// </example>
    /// </summary>
    /// <param name="rangeString">The string representing the range.</param>
    /// <param name="locale">The locale used to parse the string.</param>
    /// <returns>The range as double value or null.</returns>
    public static double? TryParseRange(string rangeString, string locale) {
        foreach (var rangeChar in RangeChars) {
            var rangeValue = TryParseRangeForChar(rangeString, rangeChar, locale);
            if (rangeValue != null) {
                return rangeValue;
            }
        }

        return null;
    }

    /// <summary>
    /// Tries to parse the passed <c>rangeString</c> according to the passed <c>rangeChar</c> to a double value or null
    /// if the parsing fails.
    /// </summary>
    private static double? TryParseRangeForChar(string rangeString, string rangeChar, string locale) {
        var parts = rangeString.Split(
            rangeChar,
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries
        );

        if (parts.Length != 2) {
            return null;
        }

        var from = TryParseAmount(parts[0], locale);
        var to = TryParseAmount(parts[1], locale);

        if (from == null || to == null) {
            return null;
        }

        // TODO: Use separate type for representing ranges, e.g, Range(1, 2), which then can be scaled and converted
        // back to a range string (no information is lost by average assumption).
        return (from + to) / 2;
    }

    /// <summary>
    /// Tries to parse the passed <c>fractionString</c> to a double value or null if the parsing fails.
    ///
    /// <example>
    /// Input: "1/3"
    /// <br />
    /// Output: 0.333
    /// </example>
    /// </summary>
    /// <param name="fractionString">The string representing the fraction.</param>
    /// <param name="locale">The locale used to parse the string.</param>
    /// <returns>The fraction as double value or null.</returns>
    public static double? TryParseFraction(string fractionString, string locale) {
        // Check whether string is a fraction character.
        if (Fractions.TryGetValue(fractionString, out var fraction)) {
            return fraction;
        }

        foreach (var rangeChar in FractionChars) {
            var fractionValue = TryParseFractionForChar(fractionString, rangeChar, locale);
            if (fractionValue != null) {
                return fractionValue;
            }
        }

        return null;
    }

    /// <summary>
    /// Tries to parse the passed <c>fractionString</c> according to the passed <c>fractionChar</c> to a double value or
    /// null if the parsing fails.
    /// </summary>
    private static double? TryParseFractionForChar(string fractionString, string fractionChar, string locale) {
        var parts = fractionString.Split(fractionChar, StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length != 2) {
            return null;
        }

        var numerator = TryParseAmount(parts[0], locale);
        var denominator = TryParseAmount(parts[1], locale);

        if (numerator == null || denominator == null || Math.Abs(denominator ?? 0) < Constants.Epsilon) {
            return null;
        }

        return numerator / denominator;
    }

    /// <summary>
    /// Tries to parse the passed <c>numberString</c> as a value in parentheses or null if the parsing fails.
    ///
    /// <example>
    /// Input: "(3.4)"
    /// <br />
    /// Output: 3.4
    /// </example>
    /// </summary>
    /// <param name="numberString">The string representing th number in parentheses.</param>
    /// <param name="locale">The locale used to parse the string.</param>
    /// <returns>The number value in the parantheses or null.</returns>
    public static double? TryParseNumberInParentheses(string numberString, string locale) {
        if (numberString.StartsWith('(') && numberString.EndsWith(')')) {
            return TryParseAmount(numberString.Substring(1, numberString.Length - 2), locale);
        }

        return null;
    }
}
