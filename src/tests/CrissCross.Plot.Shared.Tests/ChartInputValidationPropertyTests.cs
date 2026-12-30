// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Checks how text typed into the chart settings is read, in cultures with different decimal marks.</summary>
public sealed class ChartInputValidationPropertyTests
{
    /// <summary>A culture that writes a decimal point and one that writes a decimal comma.</summary>
    private static readonly Gen<CultureInfo> Culture = Gen.OneOf(CultureInfo.InvariantCulture, CultureInfo.GetCultureInfo("de-DE"));

    /// <summary>Finite and special numbers, with zero and the ends of the accepted ranges common.</summary>
    private static readonly Gen<double> Number = Gen.OneOf(
        Gen.Double,
        Gen.Double.Special,
        Gen.OneOf(0D, -1D, 1D, int.MaxValue, int.MaxValue + 1D, float.MaxValue, double.MaxValue));

    /// <summary>Checks a written number reads back exactly when it is finite.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TryParseFinite_ReadsOnlyFiniteNumbers()
    {
        Gen.Select(Number, Culture, Drawn.Of).Sample(static (number, culture) =>
        {
            var parsed = ChartInputValidation.TryParseFinite(number.ToString("R", culture), culture, out var value);
            var finite = !double.IsNaN(number) && !double.IsInfinity(number);
            return parsed == finite && (!finite || value.CompareTo(number) == 0);
        });
        await Assert.That(ChartInputValidation.TryParseFinite(null, CultureInfo.InvariantCulture, out _)).IsFalse();
        await Assert.That(ChartInputValidation.TryParseFinite("one", CultureInfo.InvariantCulture, out _)).IsFalse();
    }

    /// <summary>Checks a point count is a whole number above zero.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsPointCount_AcceptsPositiveWholeNumbers()
    {
        Gen.Select(Gen.Int, Culture, Drawn.Of).Sample(static (number, culture) =>
            ChartInputValidation.IsPointCount(number.ToString(culture), culture) == (number > 0));
        await Assert.That(ChartInputValidation.IsPointCount("1.5", CultureInfo.InvariantCulture)).IsFalse();
    }

    /// <summary>Checks a line width is finite, not negative and fits a float.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsLineWidth_AcceptsWidthsThatCanBeDrawn()
    {
        Gen.Select(Number, Culture, Drawn.Of).Sample(static (number, culture) =>
            ChartInputValidation.IsLineWidth(number.ToString("R", culture), culture) == (number >= 0 && number <= float.MaxValue));
        await Assert.That(ChartInputValidation.IsLineWidth(string.Empty, CultureInfo.InvariantCulture)).IsFalse();
    }

    /// <summary>Checks a range needs two finite numbers in increasing order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TryParseRange_NeedsIncreasingFiniteLimits()
    {
        Gen.Select(Number, Number, Culture, Drawn.Of).Sample(static (minimum, maximum, culture) =>
        {
            var parsed = ChartInputValidation.TryParseRange(minimum.ToString("R", culture), maximum.ToString("R", culture), culture, out var range);
            var expected = double.MinValue <= minimum && minimum < maximum && maximum <= double.MaxValue;
            return parsed == expected && (!expected || range == new ValueRange(minimum, maximum));
        });
        await Assert.That(ChartInputValidation.TryParseRange("1", "1", CultureInfo.InvariantCulture, out _)).IsFalse();
        await Assert.That(ChartInputValidation.TryParseRange("x", "1", CultureInfo.InvariantCulture, out _)).IsFalse();
        await Assert.That(ChartInputValidation.TryParseRange("1", "x", CultureInfo.InvariantCulture, out _)).IsFalse();
        await Assert.That(ChartInputValidation.TryParseRange("1", "2", CultureInfo.InvariantCulture, out _)).IsTrue();
    }

    /// <summary>Checks batching needs a window that a time span can hold and a size above zero.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TryParseBatch_NeedsAWindowAndASize()
    {
        Gen.Select(Number, Gen.Int[-2, 100], Culture, Drawn.Of).Sample(static (window, size, culture) =>
        {
            var parsed = ChartInputValidation.TryParseBatch(window.ToString("R", culture), size.ToString(culture), culture, out var batch);
            var expected = window >= 0 && window <= int.MaxValue && size > 0;
            return parsed == expected && (!expected || batch == new BatchLimits(window, size));
        });
        await Assert.That(ChartInputValidation.TryParseBatch("0", "x", CultureInfo.InvariantCulture, out _)).IsFalse();
    }
}
