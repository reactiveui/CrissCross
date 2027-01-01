// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Globalization;
using System.Text;

namespace CrissCross.ControlRules;

/// <summary>The text rules BBCode controls share: list markers and font sizes.</summary>
internal static class BbCodeText
{
    /// <summary>The number of letters a lettered list can use.</summary>
    private const int AlphabetLength = 26;

    /// <summary>The largest number Roman numerals write.</summary>
    private const int LargestRoman = 3999;

    /// <summary>The font size of <c>small</c>.</summary>
    private const double SmallFontSize = 11D;

    /// <summary>The font size of <c>large</c>.</summary>
    private const double LargeFontSize = 22D;

    /// <summary>The font size of <c>x-large</c>.</summary>
    private const double ExtraLargeFontSize = 28D;

    /// <summary>The largest font size a tag can ask for.</summary>
    private const double MaximumFontSize = 200D;

    /// <summary>The font size that one hundred percent stands for.</summary>
    private const double PercentageFontBase = 14D;

    /// <summary>One hundred percent.</summary>
    private const double PercentageDivisor = 100D;

    /// <summary>The Roman numerals, largest first.</summary>
    private static readonly RomanNumeral[] RomanMap =
    [
        new(1000, "M"),
        new(900, "CM"),
        new(500, "D"),
        new(400, "CD"),
        new(100, "C"),
        new(90, "XC"),
        new(50, "L"),
        new(40, "XL"),
        new(10, "X"),
        new(9, "IX"),
        new(5, "V"),
        new(4, "IV"),
        new(1, "I"),
    ];

    /// <summary>Gets the marker in front of a list item.</summary>
    /// <param name="style">The list style: a number, letter or Roman style, a shape, or anything else for a bullet.</param>
    /// <param name="number">The position of the item, starting at one.</param>
    /// <returns>The marker text.</returns>
    internal static string ListMarker(string style, int number) =>
        (number > LargestRoman && style is "i" or "I" ? "1" : style) switch
        {
            "1" => $"{number.ToString(CultureInfo.InvariantCulture)}.",
            "a" => $"{((char)('a' + ((number - 1) % AlphabetLength))).ToString(CultureInfo.InvariantCulture)}.",
            "A" => $"{((char)('A' + ((number - 1) % AlphabetLength))).ToString(CultureInfo.InvariantCulture)}.",
            "i" => $"{ToRoman(number).ToLowerInvariant()}.",
            "I" => $"{ToRoman(number)}.",
            "circle" => "\u25CB",
            "square" => "\u25AA",
            _ => "\u2022", // bullet
        };

    /// <summary>Reads the value of a size tag: a number, a percentage, <c>small</c>, <c>large</c> or <c>x-large</c>.</summary>
    /// <param name="value">The value of the tag.</param>
    /// <param name="size">The font size read.</param>
    /// <returns><see langword="true"/> for a size above zero and no larger than 200.</returns>
    internal static bool TryParseFontSize(string? value, out double size)
    {
        size = double.NaN;
        if (value is null)
        {
            return false;
        }

        var trimmed = value.Trim();
        if (trimmed.Length == 0)
        {
            return false;
        }

        size = NamedSize(trimmed);
        var parsed = !double.IsNaN(size) || TryParseNumericSize(trimmed, out size);
        return parsed && size is > 0D and <= MaximumFontSize;
    }

    /// <summary>Gets the size a name stands for. Case is ignored.</summary>
    /// <param name="value">The trimmed value.</param>
    /// <returns>The size, or not a number for any other text.</returns>
    private static double NamedSize(string value)
    {
        if (string.Equals(value, "small", StringComparison.OrdinalIgnoreCase))
        {
            return SmallFontSize;
        }

        if (string.Equals(value, "large", StringComparison.OrdinalIgnoreCase))
        {
            return LargeFontSize;
        }

        return string.Equals(value, "x-large", StringComparison.OrdinalIgnoreCase) ? ExtraLargeFontSize : double.NaN;
    }

    /// <summary>Reads a number or percentage.</summary>
    /// <param name="value">The trimmed value.</param>
    /// <param name="size">The font size read.</param>
    /// <returns><see langword="true"/> when the value is a number.</returns>
    private static bool TryParseNumericSize(string value, out double size)
    {
        var isPercentage = value.EndsWith('%');
        var numeric = value.TrimEnd('%');
        if (!double.TryParse(numeric, NumberStyles.Float, CultureInfo.InvariantCulture, out size))
        {
            return false;
        }

        size = isPercentage ? PercentageFontBase * size / PercentageDivisor : size;
        return true;
    }

    /// <summary>Writes a number in Roman numerals.</summary>
    /// <param name="value">The number.</param>
    /// <returns>The numerals.</returns>
    private static string ToRoman(int value)
    {
        StringBuilder result = new();
        foreach (var (amount, text) in RomanMap)
        {
            while (value >= amount)
            {
                _ = result.Append(text);
                value -= amount;
            }
        }

        return result.ToString();
    }
}
