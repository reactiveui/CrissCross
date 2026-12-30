// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>Property tests for <see cref="NumberEntry"/>.</summary>
public sealed class NumberEntryPropertyTests
{
    /// <summary>The most key presses in one drawn entry.</summary>
    private const int MostPresses = 24;

    /// <summary>The key that types a separator.</summary>
    private const int SeparatorKey = 10;

    /// <summary>A digit comes from the top row when the key is there, else from the keypad.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DigitFor_PrefersTheTopRow() =>
        await Assert.That(static () => Gen.Select(Gen.Int[-20, 20], Gen.Int[-20, 20], Drawn.Of).Sample(static (top, keypad) =>
        {
            const string Digits = "0123456789";
            var run = top >= 0 && top < Digits.Length ? top : keypad;
            var expected = run >= 0 && run < Digits.Length ? Digits[run..(run + 1)] : null;
            return NumberEntry.DigitFor(top, keypad) == expected;
        })).ThrowsNothing();

    /// <summary>Typing digits and separators always gives a number without a padded zero or a second separator.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AppendDigit_AndAppendSeparator_KeepANumber() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.Int[0, SeparatorKey].Array[0, MostPresses], Gen.OneOf(Gen.Const("."), Gen.Const(",")), Drawn.Of)
            .Sample(static (isNegative, keys, separator) =>
            {
                var text = isNegative ? "-" : string.Empty;
                foreach (var key in keys)
                {
                    text = key == SeparatorKey
                        ? NumberEntry.AppendSeparator(text, separator)
                        : NumberEntry.AppendDigit(text, key.ToString(CultureInfo.InvariantCulture));
                }

                var digits = isNegative ? text[1..] : text;
                var isPadded = digits.Length > 1 && digits[0] == '0' && digits[1] != separator[0];
                return !isPadded
                    && digits.IndexOf(separator[0]) == digits.LastIndexOf(separator[0])
                    && (digits.Length == 0 || char.IsDigit(digits[0]));
            })).ThrowsNothing();
}
