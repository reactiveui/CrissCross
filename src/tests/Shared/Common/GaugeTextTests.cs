// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CrissCross.ControlRules;

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="GaugeText"/>.</summary>
public sealed class GaugeTextTests
{
    /// <summary>A count of places far past the limit.</summary>
    private const int TooManyPlaces = 1_000;

    /// <summary>The length of a one written with the most places.</summary>
    private const int LongestReading = 101;

    /// <summary>A reading has the asked number of places, held from 0 to 99.</summary>
    /// <param name="value">The reading.</param>
    /// <param name="decimals">The number of places.</param>
    /// <param name="expected">The text.</param>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    [Arguments(1.5, 2, "1.50")]
    [Arguments(1.25, -3, "1")]
    [Arguments(2D, 0, "2")]
    [Arguments(1.5, 6, "1.500000")]
    [Arguments(1.5, 7, "1.5000000")]
    public async Task ReadingWritesPlaces(double value, int decimals, string expected) =>
        await Assert.That(GaugeText.Reading(value, decimals, CultureInfo.InvariantCulture)).IsEqualTo(expected);

    /// <summary>A very large count of places is limited.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task ReadingLimitsPlaces() => await Assert.That(GaugeText.Reading(1D, TooManyPlaces, CultureInfo.InvariantCulture).Length).IsEqualTo(LongestReading);
}
