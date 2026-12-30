// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisPanels;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.AxisPanelCases;
using static CrissCross.Plot.Core.Tests.ForwardedCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the paddings of an axis take the room they say.</summary>
public sealed partial class AxisBasePropertyTests
{
    /// <summary>The largest padding added.</summary>
    private const int Maximum = 40;

    /// <summary>The rounding allowed.</summary>
    private const float Tolerance = 0.01F;

    /// <summary>Checks an axis with no range yet takes the size for no data.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SizeWhenNoData_IsTheSizeBeforeAnyData()
    {
        var checks = PropertyCheck.Holds(Gen.Int[0, Maximum], static size =>
        {
            using var plot = new Plot();
            ((IStandardAxis)plot.Axes.Left).SizeWhenNoData = size;
            using var paint = Paint.NewDisposablePaint();
            return Math.Abs(plot.Axes.Left.Measure(paint) - size) < Tolerance;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks growing a padding grows a drawn axis by the same amount.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Paddings_AddTheirSize()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[0, Maximum], Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (extra, labelled, outside) = input;
            using var plot = new Plot();
            plot.Axes.SetLimits(0, 1, 0, 1);
            var axis = (IStandardAxis)plot.Axes.Left;
            axis.LabelText = labelled ? "label" : string.Empty;
            plot.RenderInMemory();
            using var paint = Paint.NewDisposablePaint();
            var before = plot.Axes.Left.Measure(paint);
            PixelPadding more = new(extra, 0, 0, 0);
            if (!labelled)
            {
                axis.EmptyLabelPadding = new(axis.EmptyLabelPadding.Left + more.Left, axis.EmptyLabelPadding.Right, 0, 0);
            }
            else if (outside)
            {
                axis.PaddingOutsideAxisLabels = new(axis.PaddingOutsideAxisLabels.Left + more.Left, axis.PaddingOutsideAxisLabels.Right, 0, 0);
            }
            else
            {
                axis.PaddingBetweenTickAndAxisLabels = new(axis.PaddingBetweenTickAndAxisLabels.Left + more.Left, axis.PaddingBetweenTickAndAxisLabels.Right, 0, 0);
            }

            return Math.Abs(plot.Axes.Left.Measure(paint) - before - extra) < Tolerance;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a derived panel axis takes its color and ticks.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DerivedPanelAxis_TakesColorAndTicks()
    {
        var checks = PropertyCheck.Holds(ForwardedCases.SampleValues, static values =>
        {
            PlainPanelAxis axis = new();
            axis.Color(values.Color);
            axis.SetTicks([values.Number], [values.Text]);
            axis.TickGenerator.Regenerate(CoordinateRange.NotSet, Edge.Left, new(ForwardedCases.Largest), Paint.NewDisposablePaint(), new());

            return axis.LabelFontColor == values.Color
                && axis.TickLabelStyle.ForeColor == values.Color
                && axis.MajorTickStyle.Color == values.Color
                && axis.MinorTickStyle.Color == values.Color
                && axis.FrameLineStyle.Color == values.Color
                && axis.TickGenerator.Ticks[0].Label == values.Text
                && axis.ToString()!.Contains(' ', StringComparison.Ordinal);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the frame and tick drawing each mark the canvas on the side asked for.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FramesAndTicks_AreDrawnOnTheirSide()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, AxisPanelCases.Two + 1], Gen.Int[AxisPanelCases.Wide, AxisPanelCases.Size - AxisPanelCases.Wide], Drawn.Of), static input =>
        {
            var (side, place) = input;
            var edge = (Edge)side;
            using var plot = new Plot();
            using SKBitmap bitmap = new(AxisPanelCases.Size, AxisPanelCases.Size);
            using SKCanvas canvas = new(bitmap);
            PixelRect figure = new(0, AxisPanelCases.Size, AxisPanelCases.Size, 0);
            using var pack = new RenderPack(plot, figure, canvas);
            PixelRect panel = new(AxisPanelCases.Wide, AxisPanelCases.Size - AxisPanelCases.Wide, AxisPanelCases.Size - AxisPanelCases.Wide, AxisPanelCases.Wide);
            LineStyle line = new() { Width = AxisPanelCases.Two, Color = Colors.Red, AntiAlias = false };
            AxisBase.DrawFrame(pack, panel, edge, line);
            var framed = Painted(bitmap);

            var axis = AxisPanelCases.Make(side);
            axis.Min = 0;
            axis.Max = AxisPanelCases.Size;
            canvas.Clear();
            TickMarkStyle mark = new() { Length = AxisPanelCases.Wide, Width = AxisPanelCases.Two, Color = Colors.Blue };
            AxisBase.DrawTicks(pack, axis.TickLabelStyle, panel, [Tick.Major(place, "tick"), Tick.Minor(place + 1)], (IAxis)axis, mark, mark);
            return framed && Painted(bitmap);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
