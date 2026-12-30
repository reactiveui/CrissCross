// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="FinancialTimeAxisState"/>.</summary>
public sealed class FinancialTimeAxisStatePropertyTests
{
    /// <summary>Checks that a change of one value leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task With_KeepsTheOtherValues()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Double[0, 100], Gen.Int[-1, 100], Gen.Int[0, 100], Gen.Int[0, 100], Drawn.Of), static run =>
        {
            var (width, start, skip, other) = run;
            var state = new FinancialTimeAxisState(width, start, skip);
            var spaced = state with { StartIndex = -1, CandlesToSkip = other };
            var anchored = spaced with { StartIndex = other };
            return spaced.WidthOfCandle.CompareTo(width) == 0 && spaced.StartIndex == -1 && spaced.CandlesToSkip == other
                && anchored.CandlesToSkip == other && anchored.StartIndex == other
                && state.StartIndex == start && state.CandlesToSkip == skip;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
