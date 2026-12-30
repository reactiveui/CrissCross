// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Tests of <see cref="ChartInputValidation"/>.</summary>
public sealed class ChartInputValidationTests
{
    /// <summary>Verifies which texts are finite numbers.</summary>
    /// <param name="text">The text.</param>
    /// <param name="expected">Whether it is accepted.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("1.5", true)]
    [Arguments("-2", true)]
    [Arguments("NaN", false)]
    [Arguments("Infinity", false)]
    [Arguments("x", false)]
    [Arguments("", false)]
    [Arguments(null, false)]
    public async Task TryParseFinite_AcceptsFiniteNumbers(string? text, bool expected) =>
        await Assert.That(ChartInputValidation.TryParseFinite(text, CultureInfo.InvariantCulture, out _)).IsEqualTo(expected);

    /// <summary>Verifies which texts are numbers of points.</summary>
    /// <param name="text">The text.</param>
    /// <param name="expected">Whether it is accepted.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("1", true)]
    [Arguments("0", false)]
    [Arguments("-1", false)]
    [Arguments("1.5", false)]
    [Arguments(null, false)]
    public async Task IsPointCount_AcceptsWholeNumbersAboveZero(string? text, bool expected) =>
        await Assert.That(ChartInputValidation.IsPointCount(text, CultureInfo.InvariantCulture)).IsEqualTo(expected);

    /// <summary>Verifies which texts are line widths.</summary>
    /// <param name="text">The text.</param>
    /// <param name="expected">Whether it is accepted.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("0", true)]
    [Arguments("2.5", true)]
    [Arguments("-1", false)]
    [Arguments("1e39", false)]
    [Arguments("x", false)]
    public async Task IsLineWidth_AcceptsWidthsThatCanBeDrawn(string text, bool expected) =>
        await Assert.That(ChartInputValidation.IsLineWidth(text, CultureInfo.InvariantCulture)).IsEqualTo(expected);

    /// <summary>Verifies which numbers are sizes.</summary>
    /// <param name="value">The number.</param>
    /// <param name="expected">Whether it is accepted.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(0D, true)]
    [Arguments((double)float.MaxValue, true)]
    [Arguments(-1D, false)]
    [Arguments(double.MaxValue, false)]
    [Arguments(double.NaN, false)]
    public async Task IsSize_AcceptsNumbersFromZeroThatFitAFloat(double value, bool expected) =>
        await Assert.That(ChartInputValidation.IsSize(value)).IsEqualTo(expected);

    /// <summary>Verifies which pairs of texts are axis ranges.</summary>
    /// <param name="minimum">The lower limit.</param>
    /// <param name="maximum">The upper limit.</param>
    /// <param name="expected">Whether they are accepted.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("1", "2", true)]
    [Arguments("1", "1", false)]
    [Arguments("2", "1", false)]
    [Arguments("x", "1", false)]
    [Arguments("1", "x", false)]
    public async Task TryParseRange_NeedsIncreasingNumbers(string minimum, string maximum, bool expected) =>
        await Assert.That(ChartInputValidation.TryParseRange(minimum, maximum, CultureInfo.InvariantCulture, out _)).IsEqualTo(expected);

    /// <summary>Verifies which pairs of texts are batch settings.</summary>
    /// <param name="window">The batch window.</param>
    /// <param name="size">The batch size.</param>
    /// <param name="expected">Whether they are accepted.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("0", "1", true)]
    [Arguments("x", "1", false)]
    [Arguments("0", "x", false)]
    [Arguments("-1", "1", false)]
    [Arguments("2147483648", "1", false)]
    [Arguments("0", "0", false)]
    public async Task TryParseBatch_NeedsAWindowAndASize(string window, string size, bool expected) =>
        await Assert.That(ChartInputValidation.TryParseBatch(window, size, CultureInfo.InvariantCulture, out _)).IsEqualTo(expected);
}
