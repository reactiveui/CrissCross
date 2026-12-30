// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.AxisManagerCases;
using static CrissCross.Plot.Core.Tests.LimitCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>PixelOffset</c>.</summary>
public sealed class PixelOffsetPropertyTests
{
    /// <summary>Checks panning slides the view without resizing it, and zooming resizes it about its middle.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PanAndZoom_MoveAndResize()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Limits, Gen.Int[-AxisManagerCases.Largest, AxisManagerCases.Largest], Gen.Int[1, AxisManagerCases.Sides], Drawn.Of), static input =>
        {
            var ((left, width, bottom, height), move, factor) = input;
            using var plot = new Plot();
            _ = plot.GetImage(AxisManagerCases.Size, AxisManagerCases.Size);
            plot.Axes.SetLimits(left, left + width, bottom, bottom + height);
            plot.Axes.Pan(new PixelOffset(move, move));
            var panned = plot.Axes.GetLimits();
            var slid = AxisManagerCases.Near(panned.HorizontalSpan, width) && AxisManagerCases.Near(panned.VerticalSpan, height) && (move == 0 || !AxisManagerCases.Near(panned.Left, left));

            plot.Axes.SetLimits(left, left + width, bottom, bottom + height);
            plot.Axes.Zoom(factor, factor);
            var zoomed = plot.Axes.GetLimits();
            return slid
                && AxisManagerCases.Near(zoomed.HorizontalSpan, width / (double)factor) && AxisManagerCases.Near(zoomed.VerticalSpan, height / (double)factor)
                && AxisManagerCases.Near(zoomed.HorizontalCenter, left + (width / (double)AxisManagerCases.Two))
                && AxisManagerCases.Near(zoomed.VerticalCenter, bottom + (height / (double)AxisManagerCases.Two));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks turning an axis round, pointing it forwards, and panning and zooming by pixels.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PanningAndZooming_MoveByTheExpectedAmounts()
    {
        var checks = PropertyCheck.HoldsForSlowRule(
            Gen.Select(
            LimitCases.SampleEnds,
            LimitCases.SampleEnds,
            Gen.Int[-LimitCases.Far, LimitCases.Far],
            Gen.Int[-LimitCases.Far, LimitCases.Far],
            Gen.Int[1, 8],
            Drawn.Of),
            static input =>
        {
            var (across, up, dx, dy, halves) = input;
            using var plot = new Plot();
            var axes = plot.Axes;
            var lowX = Math.Min(across.First, across.Second);
            var highX = Math.Max(across.First, across.Second);
            var lowY = Math.Min(up.First, up.Second);
            var highY = Math.Max(up.First, up.Second);
            axes.SetLimits(across.First, across.Second, up.First, up.Second);
            axes.Pan(new PixelOffset(dx, dy));
            var before = Are(axes.GetLimits(), across.First, across.Second, up.First, up.Second);
            axes.InvertX();
            axes.InvertY();
            var inverted = Are(axes.GetLimits(), highX, lowX, highY, lowY);
            axes.RectifyX();
            axes.RectifyY();
            var rectified = Are(axes.GetLimits(), lowX, highX, lowY, highY);

            _ = plot.GetImage(LimitCases.Width, LimitCases.Height);
            var data = plot.RenderManager.LastRender.DataRect;
            var perX = (highX - lowX) / data.Width;
            var perY = (highY - lowY) / data.Height;
            axes.Pan(new PixelOffset(dx, dy));
            var panned = Are(axes.GetLimits(), lowX + (dx * perX), highX + (dx * perX), lowY + (dy * perY), highY + (dy * perY));
            axes.SetLimits(lowX, highX, lowY, highY);
            Pixel pressed = new(LimitCases.Far, LimitCases.Far);
            Pixel released = new(LimitCases.Far + dx, LimitCases.Far + dy);
            axes.Pan(pressed, released);
            var dragged = Are(axes.GetLimits(), lowX - (dx * perX), highX - (dx * perX), lowY + (dy * perY), highY + (dy * perY));
            axes.SetLimits(lowX, highX, lowY, highY);
            axes.Pan(new CoordinateOffset(dx, dy));
            var moved = Are(axes.GetLimits(), lowX + dx, highX + dx, lowY + dy, highY + dy);

            var fraction = halves / LimitCases.Half;
            axes.SetLimits(lowX, highX, lowY, highY);
            axes.Zoom(fraction, fraction);
            var centerX = (lowX + highX) / LimitCases.Half;
            var centerY = (lowY + highY) / LimitCases.Half;
            var halfX = (highX - lowX) / LimitCases.Half / fraction;
            var halfY = (highY - lowY) / LimitCases.Half / fraction;
            var zoomed = Are(axes.GetLimits(), centerX - halfX, centerX + halfX, centerY - halfY, centerY + halfY);
            return before && inverted && rectified && panned && dragged && moved && zoomed;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks an offset changes one part at a time.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PixelOffsets_ChangeOnePartAtATime()
    {
        var checks = PropertyCheck.Holds(ValueCases.Numbers, static input =>
        {
            var (a, b, c, d) = input;
            PixelOffset offset = new(a, b);
            var across = offset.WithX(c);
            var down = offset.WithY(d);
            return ValueCases.Near(across.X, c) && ValueCases.Near(across.Y, b) && ValueCases.Near(down.X, a) && ValueCases.Near(down.Y, d)
                && ValueCases.Near(PixelOffset.Zero.X, 0) && ValueCases.Near(PixelOffset.Zero.Y, 0) && float.IsNaN(PixelOffset.NaN.X) && float.IsNaN(PixelOffset.NaN.Y);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
