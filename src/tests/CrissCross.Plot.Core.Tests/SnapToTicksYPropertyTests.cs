// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisRules;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.SnapCases;
namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>SnapToTicksY</c>.</summary>
public sealed partial class SnapToTicksYPropertyTests
{
    /// <summary>Checks a snap rule waits for the layout, since it cannot place ticks without it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SnapRules_WaitForTheLayout()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(SnapCases.Moves, Gen.Bool, Drawn.Of), static input =>
        {
            var ((before, after), across) = input;
            using var plot = new Plot();
            var axes = plot.Axes;
            IAxisRule rule = across ? new SnapToTicksX(axes.Bottom) : new SnapToTicksY(axes.Left);
            IAxis axis = across ? axes.Bottom : axes.Left;
            axis.TickGenerator = new SteppedTicks(1);
            Set(plot, across, before);
            _ = plot.GetImage(SnapCases.Side, SnapCases.Side);
            Set(plot, across, after);
            var set = axis.Range;
            using var surface = Drawing.CreateSurface(SnapCases.Side, SnapCases.Side);
            using RenderPack pack = new(plot, new(0, SnapCases.Side, SnapCases.Side, 0), surface.Canvas);
            rule.Apply(pack, true);
            return SnapCases.Near(axis.Range.Value1, set.Value1) && SnapCases.Near(axis.Range.Value2, set.Value2);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
