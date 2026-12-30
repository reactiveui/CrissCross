// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>CsCheck properties for <see cref="BbCodeText"/>.</summary>
public sealed class BbCodeTextPropertyTests
{
    /// <summary>The largest font size a tag can ask for.</summary>
    private const int LargestSize = 200;

    /// <summary>The Roman digits, smallest first.</summary>
    private const string RomanDigits = "IVXLCDM";

    /// <summary>The values of the Roman digits, in the same order.</summary>
    private static readonly int[] RomanValues = [1, 5, 10, 50, 100, 500, 1000];

    /// <summary>A Roman marker reads back as the number it was written from.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ListMarker_WritesRomanNumbersThatReadBack() =>
        await Assert.That(static () => Gen.Int[1, 3999].Sample(static number =>
            ReadRoman(BbCodeText.ListMarker("I", number).TrimEnd('.')) == number)).ThrowsNothing();

    /// <summary>A written number is accepted exactly when it is above zero and no larger than 200.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TryParseFontSize_AcceptsNumbersInRange() =>
        await Assert.That(static () => Gen.Int[-500, 500].Sample(static number =>
        {
            var isSize = BbCodeText.TryParseFontSize(number.ToString(CultureInfo.InvariantCulture), out var size);
            return isSize == (number is > 0 and <= LargestSize) && (!isSize || (int)size == number);
        })).ThrowsNothing();

    /// <summary>Reads Roman numerals: a smaller digit before a larger one is taken away.</summary>
    /// <param name="text">The numerals.</param>
    /// <returns>The number.</returns>
    private static int ReadRoman(string text)
    {
        var total = 0;
        for (var index = 0; index < text.Length; index++)
        {
            var value = Digit(text[index]);
            total += index + 1 < text.Length && Digit(text[index + 1]) > value ? -value : value;
        }

        return total;
    }

    /// <summary>Gets the value of one Roman digit.</summary>
    /// <param name="digit">The digit.</param>
    /// <returns>Its value.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static int Digit(char digit) => RomanValues[RomanDigits.IndexOf(digit)];
}
