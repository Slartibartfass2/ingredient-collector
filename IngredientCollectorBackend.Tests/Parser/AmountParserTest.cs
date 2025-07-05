using System.Linq;
using FluentAssertions;
using IngredientCollectorBackend.Parser;
using NUnit.Framework;

namespace IngredientCollectorBackend.Tests.Parser;

[TestFixture]
[TestOf(typeof(AmountParser))]
public class AmountParserTest {
    private static readonly string[] InvalidStrings =
        ["", " ", "  ", "a", "foo", "bar", "1a2", "a/b", "1/0", "1-a", "a-c", "a g", "a b/c", "d e-f"];

    private static readonly (string, double)[] NumbersEn = [
        ("4.1", 4.1),
        ("5.2", 5.2),
        ("6.3", 6.3)
    ];

    private static readonly (string, double)[] NumbersDe = [
        ("3,6", 3.6),
        ("2,5", 2.5),
        ("1,4", 1.4)
    ];

    private static readonly (string, double)[] Integers = [
        ("1", 1),
        ("12", 12),
        ("103", 103)
    ];

    private static readonly (string, double)[] Ranges = [
        ("1-3", 2),
        ("2-5", 3.5),
        ("4–5", 4.5),
        ("7–9", 8),
        ("1 - 4", 2.5),
        ("3 – 6", 4.5),
    ];

    private static readonly (string, double)[] Fractions = [
        ("1/3", 0.3333),
        ("2/5", 0.4),
        ("3/4", 0.75),
        ("½", 0.5),
        ("⅞", 0.875),
        ("4⁄7", 0.5714),
        ("9⁄23", 0.3913)
    ];

    private static readonly (string, double)[] NumbersInParentheses =
        Fractions.Concat(Ranges)
            .Select(pair => ($"({pair.Item1})", pair.Item2))
            .ToArray();

    private static readonly (string, double)[] ValidInputs =
        Fractions.Concat(Ranges).Concat(NumbersInParentheses).ToArray();

    private static readonly string[] Locales = ["en", "de"];

    [TestFixture]
    public class TryParseAmountTest {
        [Test]
        public void WhenInvalidStringIsPassedThenReturnNull(
            [ValueSource(typeof(AmountParserTest), nameof(InvalidStrings))]
            string input,
            [ValueSource(typeof(AmountParserTest), nameof(Locales))]
            string locale
        ) {
            var result = AmountParser.TryParseAmount(input, locale);
            result.Should().BeNull();
        }

        [Test]
        public void WhenValidInputIsPassedThenReturnValue(
            [ValueSource(typeof(AmountParserTest), nameof(ValidInputs))]
            (string, double) validPair,
            [ValueSource(typeof(AmountParserTest), nameof(Locales))]
            string locale
        ) {
            var (input, value) = validPair;
            var result = AmountParser.TryParseAmount(input, locale);
            result.Should().BeApproximately(value, Constants.Epsilon);
        }

        [Test]
        public void WhenValidNumberIsPassedThenReturnValueEn(
            [ValueSource(typeof(AmountParserTest), nameof(NumbersEn))]
            (string, double) validPair
        ) {
            var (input, value) = validPair;
            var result = AmountParser.TryParseAmount(input, "en");
            result.Should().BeApproximately(value, Constants.Epsilon);
        }

        [Test]
        public void WhenValidNumberIsPassedThenReturnValueDe(
            [ValueSource(typeof(AmountParserTest), nameof(NumbersDe))]
            (string, double) validPair
        ) {
            var (input, value) = validPair;
            var result = AmountParser.TryParseAmount(input, "de");
            result.Should().BeApproximately(value, Constants.Epsilon);
        }
    }

    [TestFixture]
    public class TryParseSingleWordAmountTest {
        [Test]
        public void WhenInvalidStringIsPassedThenReturnNull(
            [ValueSource(typeof(AmountParserTest), nameof(InvalidStrings))]
            string input,
            [ValueSource(typeof(AmountParserTest), nameof(Locales))]
            string locale
        ) {
            var result = AmountParser.TryParseSingleWordAmount(input, locale);
            result.Should().BeNull();
        }

        [Test]
        public void WhenValidInputIsPassedThenReturnValue(
            [ValueSource(typeof(AmountParserTest), nameof(ValidInputs))]
            (string, double) singleWordPair,
            [ValueSource(typeof(AmountParserTest), nameof(Locales))]
            string locale
        ) {
            var (input, value) = singleWordPair;
            var result = AmountParser.TryParseSingleWordAmount(input, locale);
            result.Should().BeApproximately(value, Constants.Epsilon);
        }

        [Test]
        public void WhenValidInputIsPassedThenReturnValue(
            [ValueSource(typeof(AmountParserTest), nameof(Locales))]
            string locale
        ) {
            var result = AmountParser.TryParseSingleWordAmount("optional", locale);
            result.Should().Be(0);
        }
    }

    [TestFixture]
    public class TryParseMultipleWordsAmountTest {
        [Test]
        public void WhenInvalidStringIsPassedThenReturnNull(
            [ValueSource(typeof(AmountParserTest), nameof(InvalidStrings))]
            string input,
            [ValueSource(typeof(AmountParserTest), nameof(Locales))]
            string locale
        ) {
            var result = AmountParser.TryParseMultipleWordsAmount([input], locale);
            result.Should().BeNull();
        }

        [Test]
        public void WhenValidInputIsPassedThenReturnValue(
            [ValueSource(typeof(AmountParserTest), nameof(Integers))]
            (string, double) integerPair,
            [ValueSource(typeof(AmountParserTest), nameof(Fractions))]
            (string, double) fractionPair,
            [ValueSource(typeof(AmountParserTest), nameof(Locales))]
            string locale
        ) {
            var (input1, value1) = integerPair;
            var (input2, value2) = fractionPair;
            var result = AmountParser.TryParseMultipleWordsAmount([input1, input2], locale);
            result.Should().BeApproximately(value1 + value2, Constants.Epsilon);
        }
    }

    [TestFixture]
    public class TryParseRangeTest {
        [Test]
        public void WhenInvalidStringIsPassedThenReturnNull(
            [ValueSource(typeof(AmountParserTest), nameof(InvalidStrings))]
            string input,
            [ValueSource(typeof(AmountParserTest), nameof(Locales))]
            string locale
        ) {
            var result = AmountParser.TryParseRange(input, locale);
            result.Should().BeNull();
        }

        [Test]
        public void WhenValidInputIsPassedThenReturnValue(
            [ValueSource(typeof(AmountParserTest), nameof(Ranges))]
            (string, double) rangePair,
            [ValueSource(typeof(AmountParserTest), nameof(Locales))]
            string locale
        ) {
            var (input, value) = rangePair;
            var result = AmountParser.TryParseRange(input, locale);
            result.Should().BeApproximately(value, Constants.Epsilon);
        }
    }

    [TestFixture]
    public class TryParseFractionTest {
        [Test]
        public void WhenInvalidStringIsPassedThenReturnNull(
            [ValueSource(typeof(AmountParserTest), nameof(InvalidStrings))]
            string input,
            [ValueSource(typeof(AmountParserTest), nameof(Locales))]
            string locale
        ) {
            var result = AmountParser.TryParseFraction(input, locale);
            result.Should().BeNull();
        }

        [Test]
        public void WhenValidInputIsPassedThenReturnValue(
            [ValueSource(typeof(AmountParserTest), nameof(Fractions))]
            (string, double) fractionPair,
            [ValueSource(typeof(AmountParserTest), nameof(Locales))]
            string locale
        ) {
            var (input, value) = fractionPair;
            var result = AmountParser.TryParseFraction(input, locale);
            result.Should().BeApproximately(value, Constants.Epsilon);
        }
    }

    [TestFixture]
    public class TryParseNumberInParenthesesTest {
        [Test]
        public void WhenInvalidStringIsPassedThenReturnNull(
            [ValueSource(typeof(AmountParserTest), nameof(InvalidStrings))]
            string input,
            [ValueSource(typeof(AmountParserTest), nameof(Locales))]
            string locale
        ) {
            var result = AmountParser.TryParseNumberInParentheses(input, locale);
            result.Should().BeNull();
        }

        [Test]
        public void WhenValidInputIsPassedThenReturnValue(
            [ValueSource(typeof(AmountParserTest), nameof(NumbersInParentheses))]
            (string, double) numbersPair,
            [ValueSource(typeof(AmountParserTest), nameof(Locales))]
            string locale
        ) {
            var (input, value) = numbersPair;
            var result = AmountParser.TryParseNumberInParentheses(input, locale);
            result.Should().BeApproximately(value, Constants.Epsilon);
        }
    }
}
