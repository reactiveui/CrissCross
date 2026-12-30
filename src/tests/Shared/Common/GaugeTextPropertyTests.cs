// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Globalization;
using CrissCross.ControlRules;
using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>Property tests for <see cref="GaugeText"/>.</summary>
public sealed class GaugeTextPropertyTests
{
    /// <summary>The base of a decimal place.</summary>
    private const double DecimalBase = 10D;

    /// <summary>The text reads back to the value rounded to the asked places.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task ReadingReadsBack() =>
        await Assert.That(static () => Gen.Select(Gen.Double[-1_000_000D, 1_000_000D], Gen.Int[0, 6], Drawn.Of).Sample(static (value, decimals) =>
        {
            var text = GaugeText.Reading(value, decimals, CultureInfo.InvariantCulture);
            return Math.Abs(double.Parse(text, CultureInfo.InvariantCulture) - value) <= Math.Pow(DecimalBase, -decimals);
        })).ThrowsNothing();
}
