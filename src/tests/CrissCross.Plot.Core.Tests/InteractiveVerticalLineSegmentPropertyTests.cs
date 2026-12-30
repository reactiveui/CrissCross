// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables.Interactive;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.InteractiveCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>InteractiveVerticalLineSegment</c>.</summary>
public sealed partial class InteractiveVerticalLineSegmentPropertyTests
{
    /// <summary>Checks the ends of a level or upright segment stretch it, and its middle moves it sideways.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Segments_StretchByTheirEndsAndMoveByTheirBody()
    {
        var checks = PropertyCheck.Holds(Drags, static drag =>
        {
            var (low, length, across, toX, toY) = drag;
            var high = low + length;
            var middle = low + (length / (double)(1 + 1));
            var level = new InteractiveHorizontalLineSegment { X1 = low, X2 = high, Y = across };
            var upright = new InteractiveVerticalLineSegment { Y1 = low, Y2 = high, X = across };

            var ok = level.GetHandle(InteractiveCases.Around(high + length, across)) is null && upright.GetHandle(InteractiveCases.Around(across, high + length)) is null
                && level.GetHandle(InteractiveCases.Around(middle, across + length)) is null && upright.GetHandle(InteractiveCases.Around(across + length, middle)) is null;
            ok &= InteractiveCases.Drag(level, InteractiveCases.Around(middle, across), new(toX, toY)) && InteractiveCases.Same(level.Y, toY) && InteractiveCases.Same(level.X1, low);
            ok &= InteractiveCases.Drag(upright, InteractiveCases.Around(across, middle), new(toX, toY)) && InteractiveCases.Same(upright.X, toX) && InteractiveCases.Same(upright.Y1, low);
            ok &= InteractiveCases.Drag(level, InteractiveCases.Around(low, toY), new(toX, across)) && InteractiveCases.Same(level.X1, toX)
                && InteractiveCases.Same(level.XMin, Math.Min(toX, high));
            ok &= InteractiveCases.Drag(upright, InteractiveCases.Around(toX, low), new(across, toY)) && InteractiveCases.Same(upright.Y1, toY)
                && InteractiveCases.Same(upright.YMin, Math.Min(toY, high));
            level.X1 = low;
            upright.Y1 = low;
            ok &= InteractiveCases.Drag(level, InteractiveCases.Around(high, toY), new(toX, across)) && InteractiveCases.Same(level.X2, toX)
                && InteractiveCases.Same(level.XMax, Math.Max(toX, low));
            ok &= InteractiveCases.Drag(upright, InteractiveCases.Around(toX, high), new(across, toY)) && InteractiveCases.Same(upright.Y2, toY)
                && InteractiveCases.Same(upright.YMax, Math.Max(toY, low));
            return ok && InteractiveCases.Same(level.GetAxisLimits().Bottom, toY) && InteractiveCases.Same(upright.GetAxisLimits().Left, toX);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the end ticks of a vertical segment are as long as its handle length.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InteractiveVerticalLineSegment_UsesItsHandleLength()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[PlottablePlacementCases.Thick, 30], static size =>
        {
            using var plot = Picture.Blank();
            var segment = plot.Add.InteractiveVerticalLineSegment(0, -PlottablePlacementCases.Span, PlottablePlacementCases.Span);
            segment.HandleLength = size;
            segment.LineStyle.Color = PlottablePlacementCases.Ink;
            segment.LineStyle.Width = PlottablePlacementCases.Thick;
            var ink = Picture.Of(plot).Find(PlottablePlacementCases.Ink);
            return Math.Abs(ink.Third - ink.Second - size) <= PlottablePlacementCases.Thick && PlottablePlacementCases.Count(segment) == 0;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
