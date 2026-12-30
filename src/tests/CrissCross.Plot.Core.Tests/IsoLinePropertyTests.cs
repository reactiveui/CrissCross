// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.SharedTailContractCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>IsoLine</c>.</summary>
public sealed class IsoLinePropertyTests
{
    /// <summary>Checks isoline labels are placed, or left out, wherever their lines cross.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsoLineLabels_StayInsideTheirBounds()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[-SharedTailContractCases.Most, SharedTailContractCases.Most], Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (intercept, exterior, upsideDown) = input;
            using var plot = new Plot();
            IsoLines lines = new() { ExteriorTickLabels = exterior };
            lines.AddManualPosition(new(intercept, "here"));
            _ = plot.Add.Plottable(lines);

            // Lines end at the bottom of an upside down view, which leaves no room for a label under them.
            plot.Axes.SetLimits(0, HalfOfMost, upsideDown ? HalfOfMost : 0, upsideDown ? 0 : HalfOfMost);
            plot.RenderInMemory(SharedTailContractCases.Side, SharedTailContractCases.Side);
            return plot.RenderManager.RenderCount > 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
