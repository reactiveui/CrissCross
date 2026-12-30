// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks what the pointer holds on a span over every combination.</summary>
public sealed partial class AxisSpansPropertyTests
{
    /// <summary>Verifies something is held exactly when an edge of a resizable span, or a draggable body, is under the pointer.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HitTest_AnyCombination_HoldsOnlyWhatIsAllowed()
    {
        var flag = Gen.Bool;
        var inputs = Gen.Select(flag, flag, flag, flag, flag, Drawn.Of);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var (resizable, draggable, first, second, body) = input;
            var span = new HorizontalSpan { IsResizable = resizable, IsDraggable = draggable };

            var held = AxisSpans.HitTest(span, Coordinates.Origin, new(0, 1), first, second, body);

            var isExpected = (resizable && (first || second)) || (draggable && body);
            return (held is not null) == isExpected && (held is null || ReferenceEquals(held.Span, span));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the span of an axis can be set about its middle.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AxisSpans_KeepTheMiddle()
    {
        var checks = PropertyCheck.Holds(
            Gen.Select(
            Gen.Int[-AxisAndPanelCases.Maximum, AxisAndPanelCases.Maximum],
            Gen.Int[1, AxisAndPanelCases.Maximum],
            Gen.Int[1, AxisAndPanelCases.Maximum],
            Drawn.Of),
            static input =>
        {
            var (low, width, span) = input;
            using var plot = new Plot();
            plot.Axes.SetLimits(low, low + width, low, low + width);
            var axes = new Axes { XAxis = plot.Axes.Bottom, YAxis = plot.Axes.Left };
            var middle = low + (width / AxisAndPanelCases.Half);
            axes.SetSpanX(span);
            axes.SetSpanY(span);
            var limits = plot.Axes.GetLimits();
            var path = axes.GetPixelPaths([new CoordinatePath([new(low, low), new(middle, middle)], true)]);
            return Math.Abs(limits.HorizontalSpan - span) < AxisAndPanelCases.Tolerance && Math.Abs(limits.VerticalSpan - span) < AxisAndPanelCases.Tolerance
                && Math.Abs(limits.HorizontalCenter - middle) < AxisAndPanelCases.Tolerance && Math.Abs(limits.VerticalCenter - middle) < AxisAndPanelCases.Tolerance
                && path.Length == 1 && path[0].Close && path[0].Pixels.Count == 2 && path[0].Pixels[1] == axes.GetPixel(new(middle, middle));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
