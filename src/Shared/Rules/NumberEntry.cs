// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules;

/// <summary>Changes the text of a number as the keys of a number pad are pressed.</summary>
internal static class NumberEntry
{
    /// <summary>The sign in front of a negative number.</summary>
    private const string Minus = "-";

    /// <summary>The digit zero.</summary>
    private const string Zero = "0";

    /// <summary>The number of the last digit.</summary>
    private const int LastDigit = 9;

    /// <summary>Gets the digit of a key, from where the key stands in the two runs of digit keys.</summary>
    /// <param name="fromTopRowZero">The key code less the code of the zero key of the top row.</param>
    /// <param name="fromKeypadZero">The key code less the code of the zero key of the keypad.</param>
    /// <returns>The digit, or null when the key is in neither run.</returns>
    internal static string? DigitFor(int fromTopRowZero, int fromKeypadZero)
    {
        if (fromTopRowZero is >= 0 and <= LastDigit)
        {
            return ((char)('0' + fromTopRowZero)).ToString();
        }

        return fromKeypadZero is >= 0 and <= LastDigit ? ((char)('0' + fromKeypadZero)).ToString() : null;
    }

    /// <summary>Adds a digit. A digit typed after a lone zero takes its place.</summary>
    /// <param name="text">The number so far.</param>
    /// <param name="digit">The digit.</param>
    /// <returns>The number with the digit.</returns>
    internal static string AppendDigit(string text, string digit) =>
        text switch
        {
            Zero => digit,
            Minus + Zero => Minus + digit,
            _ => text + digit,
        };

    /// <summary>Adds the decimal separator, with a zero in front of it when there is no whole part.</summary>
    /// <param name="text">The number so far.</param>
    /// <param name="separator">The decimal separator.</param>
    /// <returns>The number with the separator, or the same text when it already has one.</returns>
    internal static string AppendSeparator(string text, string separator)
    {
        if (text.Contains(separator, StringComparison.Ordinal))
        {
            return text;
        }

        return text is "" or Minus ? $"{text}{Zero}{separator}" : text + separator;
    }
}
