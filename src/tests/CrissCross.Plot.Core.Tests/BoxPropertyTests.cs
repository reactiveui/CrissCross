// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Plot.Testing;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.ReportedFaultCases;
using static CrissCross.Plot.Core.Tests.SharedRemainingContractCases;
using static CrissCross.Plot.Core.Tests.SmallCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Box</c>.</summary>
public sealed partial class BoxPropertyTests
{
    /// <summary>Checks a shown zoom box draws over the plot in its styles.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ZoomBox_IsDrawnInItsStyles()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[0, (OverlayCases.Size / (1 + 1)) - 1], Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (start, horizontalSpan, verticalSpan) = input;
            using var plot = new Plot();
            var box = new ZoomRectangle(plot);
            plot.ZoomRectangle = box;
            var empty = plot.GetImage(OverlayCases.Size, OverlayCases.Size).GetImageBytes();
            box.MouseDown = new(start, start);
            box.MouseUp = new(OverlayCases.Size - start, OverlayCases.Size - start);
            box.HorizontalSpan = horizontalSpan;
            box.VerticalSpan = verticalSpan;
            box.IsVisible = true;
            var drawn = plot.GetImage(OverlayCases.Size, OverlayCases.Size).GetImageBytes();
            box.FillStyle = new() { Color = Colors.Blue };
            box.LineStyle = new() { Color = Colors.Green, Width = 1 };
            var restyled = plot.GetImage(OverlayCases.Size, OverlayCases.Size).GetImageBytes();
            return !drawn.AsSpan().SequenceEqual(empty) && !restyled.AsSpan().SequenceEqual(drawn);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a turned label reports the box around the turned shape.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Label_ReportsItsTurnedBox()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, ReportedFaultCases.FullTurn], Gen.String[Gen.Char.AlphaNumeric, 1, ReportedFaultCases.Maximum], Drawn.Of), static input =>
        {
            var (degrees, text) = input;
            var upright = RenderedBox(text, 0);
            var turned = RenderedBox(text, degrees);
            var radians = degrees * Math.PI / (ReportedFaultCases.QuarterTurn + ReportedFaultCases.QuarterTurn);
            var cos = Math.Abs(Math.Cos(radians));
            var sin = Math.Abs(Math.Sin(radians));
            return Math.Abs(turned.Width - ((upright.Width * cos) + (upright.Height * sin))) < ReportedFaultCases.Tolerance * ReportedFaultCases.Size
                && Math.Abs(turned.Height - ((upright.Width * sin) + (upright.Height * cos))) < ReportedFaultCases.Tolerance * ReportedFaultCases.Size;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the zoom box, the things drawn last and the mouse drags can be reset.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ZoomingParts_ApplyAndReset()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, SharedRemainingContractCases.Most], static size =>
        {
            using var plot = new Plot();
            var control = MockPlotControl.Create();
            plot.RenderInMemory(SharedRemainingContractCases.Side, SharedRemainingContractCases.Side);
            using var surface = Drawing.CreateSurface(SharedRemainingContractCases.Side, SharedRemainingContractCases.Side);
            using RenderPack pack = new(plot, new(0, SharedRemainingContractCases.Side, SharedRemainingContractCases.Side, 0), surface.Canvas);
            pack.CalculateLayout();
            foreach (var zoom in new IZoomRectangle[] { plot.ZoomRectangle })
            {
                zoom.MouseDown = new(size, size);
                zoom.MouseUp = new(size + size, size + size);
                zoom.Apply(plot.Axes.Bottom);
                zoom.Apply(plot.Axes.Left);
                zoom.Render(pack);
            }

            ZoomRectangle box = new(plot){ IsVisible = true, MouseDown = new(size, size), MouseUp = new(size + size, size + size) };
            box.Render(pack);
            Box candle = new() { Width = size, WhiskerSizeFraction = 1.0 / SharedRemainingContractCases.Half, BoxMin = 0, BoxMax = size, BoxMiddle = 1 };
            var axes = plot.Add.Marker(0, 0).Axes;
            axes.XAxis = plot.Axes.Bottom;
            axes.YAxis = plot.Axes.Left;
            candle.Render(pack, axes);
            var whiskers = Math.Abs(candle.WhiskerSize - (size / (double)SharedRemainingContractCases.Half)) < SharedRemainingContractCases.Tolerance;

            foreach (var last in new IRenderLast[] { new LastDrawn() })
            {
                last.RenderLast(pack);
            }

            new Interactivity.UserActionResponses.MouseDragPan(Interactivity.StandardMouseButtons.Left).ResetState(control);
            new Interactivity.UserActionResponses.MouseDragZoom(Interactivity.StandardMouseButtons.Right).ResetState(control);
            var range = new CoordinateRange(0, size).ZoomedByFraction(SharedRemainingContractCases.Half, 0);
            PieSlice slice = new() { Label = "slice" };
            return whiskers && Math.Abs(range.Span - (size / (double)SharedRemainingContractCases.Half)) < SharedRemainingContractCases.Tolerance
                && slice.LabelLastRenderPixelRect.Equals(slice.LabelStyle.LastRenderPixelRect)
                && plot.Axes.GetLimits().IsReal;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the limits of a box hold its body and whiskers, and only upright boxes are drawn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Box_LimitsHoldEveryPart()
    {
        var number = Gen.Int[-SmallCases.Maximum, SmallCases.Maximum];

        var checks = PropertyCheck.Holds(Gen.Select(number, number, number, number, number, Drawn.Of), static input =>
        {
            var (position, first, second, low, high) = input;
            var bottom = Math.Min(first, second);
            var top = Math.Max(first, second);
            var box = new Box { Position = position, BoxMin = bottom, BoxMax = top, BoxMiddle = bottom, WhiskerMin = low, WhiskerMax = high };
            var limits = box.GetAxisLimits();
            var half = box.Width / Dimensions;
            var expected = new AxisLimits(position - half, position + half, Math.Min(bottom, low), Math.Max(top, high));
            box.WhiskerMin = null;
            box.WhiskerMax = null;
            return limits.Equals(expected) && box.GetAxisLimits().VerticalRange == new CoordinateRange(bottom, top);
        });

        using var plot = new Plot();
        var drawn = new Box { Position = 1, BoxMin = 0, BoxMax = 1 };
        var box = plot.Add.Box(drawn);
        var upright = plot.GetImage(SmallCases.Size, SmallCases.Size).GetImageBytes();

        drawn.WhiskerMax = SmallCases.Maximum;
        drawn.WhiskerMin = -1;
        var whiskered = plot.GetImage(SmallCases.Size, SmallCases.Size).GetImageBytes();
        drawn.IsVisible = false;
        _ = plot.GetImage(SmallCases.Size, SmallCases.Size);
        drawn.IsVisible = true;
        drawn.Orientation = Orientation.Horizontal;

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(box.LegendItems).IsNotNull();
        await Assert.That(whiskered.AsSpan().SequenceEqual(upright)).IsFalse();
        await Assert.That(() => plot.GetImage(SmallCases.Size, SmallCases.Size)).Throws<NotSupportedException>();
    }
}
