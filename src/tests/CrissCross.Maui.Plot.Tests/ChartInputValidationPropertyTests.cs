// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of the checks on typed chart settings.</summary>
public sealed class ChartInputValidationPropertyTests
{
    /// <summary>The bound of the generated limits, small enough that equal limits are common.</summary>
    private const int Bound = 3;

    /// <summary>Gets a generator of typed limits, some of which are not numbers.</summary>
    private static Gen<TextAndNumber> Limit { get; } = Gen.OneOf(
        Gen.OneOf(string.Empty, "x", "NaN", "Infinity").Select(static text => new TextAndNumber(text, (int?)null)),
        Gen.Int[-Bound, Bound].Select(static number => new TextAndNumber(number.ToString(CultureInfo.InvariantCulture), (int?)number)));

    /// <summary>Checks a range is accepted only when both limits are numbers and the lower one is below the upper one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TryParseRange_NeedsTwoOrderedNumbers()
    {
        Gen.Select(Limit, Limit, Drawn.Of).Sample(
            static (minimum, maximum) =>
            {
                var isRange = ChartInputValidation.TryParseRange(minimum.Text, maximum.Text, CultureInfo.InvariantCulture, out var range);
                return isRange == (minimum.Number < maximum.Number)
                    && (!isRange || range == new ValueRange(minimum.Number.GetValueOrDefault(), maximum.Number.GetValueOrDefault()));
            },
            iter: 1000);

        await Assert.That(ChartInputValidation.TryParseRange(null, null, CultureInfo.InvariantCulture, out _)).IsFalse();
    }
}
