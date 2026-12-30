// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.TickGenerators;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.TickCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>LabelFormatters</c>.</summary>
public sealed class LabelFormattersPropertyTests
{
    /// <summary>Checks a number is grouped when it is whole or large, and otherwise written in full.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task NumberLabels_GroupWholeAndLargeNumbers()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[-3000, 3000], Gen.Int[0, 3], Drawn.Of), static input =>
        {
            var value = input.First + Offsets[input.Second];
            var whole = Math.Abs(value - Math.Truncate(value)) <= 0;
            var expected = whole || Math.Abs(value) > TickCases.Large ? value.ToString("N0") : Math.Round(value, Places).ToString("G");
            var negativeZero = expected == (-0.0).ToString("G");
            return LabelFormatters.Numeric(value) == (negativeZero ? "0" : expected);
        });
        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(LabelFormatters.Numeric(TickCases.Large)).IsEqualTo(TickCases.Large.ToString("N0"));
    }
}
