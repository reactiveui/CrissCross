// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.SourceCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>SignalSourceDouble</c>.</summary>
public sealed partial class SignalSourceDoublePropertyTests
{
    /// <summary>Checks a position before the first sample has an index before nought.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetIndex_RoundsDownOnBothSidesOfTheStart()
    {
        var checks = PropertyCheck.Holds(
            Gen.Select(Gen.Int[-SourceCases.Reach, SourceCases.Reach], Gen.Int[1, SourceCases.Reach], Gen.Int[-SourceCases.Reach, SourceCases.Reach], Drawn.Of),
            static input =>
        {
            var (halves, period, offset) = input;
            SignalSourceDouble source = new(new double[SourceCases.Reach], period) { XOffset = offset };
            var index = halves >= 0 ? halves / HalvesInOne : -((1 - halves) / HalvesInOne);
            var x = offset + (halves * period / (double)HalvesInOne);
            return source.GetIndex(x, false) == index
                && source.RangeContainsSignal(x - period, x) == (index >= 0 && index - 1 <= SourceCases.Reach - 1);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
