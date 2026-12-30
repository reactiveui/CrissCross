// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisPanels;
using CrissCross.Plot.Plottables;
using CrissCross.Plot.Plottables.Interactive;
using CrissCross.Plot.Reporting;
using CrissCross.Plot.Testing;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.ForwardedCases;
using static CrissCross.Plot.Core.Tests.SharedShortFormCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>RenderPack</c>.</summary>
public sealed class RenderPackTests
{
    /// <summary>Checks the drawing and legend members a derived axis, line and span share with the standard ones.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DerivedItems_DrawAsTheStandardOnes()
    {
        using var plot = new Plot();
        using SKBitmap bitmap = new(ForwardedCases.Largest, ForwardedCases.Largest);
        using SKCanvas canvas = new(bitmap);
        using RenderPack pack = new(plot, new(0, ForwardedCases.Largest, ForwardedCases.Largest, 0), canvas);
        pack.CalculateLayout();
        PlainHorizontal across = new() { Min = 0, Max = ForwardedCases.Largest, TickGenerator = new TickGenerators.NumericAutomatic() };
        PlainVertical up = new() { Min = 0, Max = ForwardedCases.Largest, TickGenerator = new TickGenerators.NumericAutomatic() };
        across.RegenerateTicks(new(ForwardedCases.Largest), pack.Paint);
        up.RegenerateTicks(new(ForwardedCases.Largest), pack.Paint);
        across.Render(pack, ForwardedCases.Largest, 0);
        up.Render(pack, ForwardedCases.Largest, 0);
        XAxisBase.DrawFrame(pack, pack.DataRect, Edge.Bottom, across.FrameLineStyle);
        XAxisBase.DrawTicks(pack, across.TickLabelStyle, pack.DataRect, across.TickGenerator.Ticks, across, across.MajorTickStyle, across.MinorTickStyle);
        YAxisBase.DrawFrame(pack, pack.DataRect, Edge.Left, up.FrameLineStyle);
        YAxisBase.DrawTicks(pack, up.TickLabelStyle, pack.DataRect, up.TickGenerator.Ticks, up, up.MajorTickStyle, up.MinorTickStyle);
        MirroredXAxis mirroredAcross = new(new BottomAxis(), Edge.Top);
        MirroredYAxis mirroredUp = new(new LeftAxis(), Edge.Right);
        mirroredAcross.RegenerateTicks(new(ForwardedCases.Largest), pack.Paint);
        mirroredUp.RegenerateTicks(new(ForwardedCases.Largest), pack.Paint);
        PlainPanelAxis panel = new() { Min = 1, Max = ForwardedCases.Largest };
        PlainLine line = new() { LegendText = "shown", ExcludeFromLegend = true };
        line.Text = "text";

        await Assert.That(Array.Exists(bitmap.Pixels, static color => color.Alpha != 0)).IsTrue();
        await Assert.That(panel.Min).IsEqualTo(1);
        await Assert.That(panel.Max).IsEqualTo(ForwardedCases.Largest);
        await Assert.That(panel.Label).IsSameReferenceAs(panel.LabelStyle);
        await Assert.That(line.Text).IsEqualTo(line.LabelText);
        await Assert.That(Only(line.LegendItems).LabelText).IsEqualTo(string.Empty);
        await Assert.That(PlainSpan.Draws(pack, pack.DataRect)).IsTrue();
    }

    /// <summary>Checks the parts left out or left empty are filled in, and a disposed decorator keeps no render.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LeftOutParts_AreFilledIn()
    {
        using var plot = new Plot();
        PlotCollection collection = new();
        collection.Add(plot, null, null);
        HtmlReport report = new();
        report.Add(plot, null, null);
        var signal = plot.Add.Signal(SharedShortFormCases.SampleValues);
        await Assert.That(plot.Add.Signal((IReadOnlyList<double>)SharedShortFormCases.SampleValues, 1).Data.GetYs().Count).IsEqualTo(signal.Data.GetYs().Count);
        DraggablePlottableDecorator decorator = new(signal);
        decorator.Dispose();
        _ = plot.GetImage(SharedShortFormCases.Size, SharedShortFormCases.Size);
        using SKBitmap bitmap = new(SharedShortFormCases.Size, SharedShortFormCases.Size);
        using SKCanvas canvas = new(bitmap);
        using RenderPack pack = new(plot, new(0, SharedShortFormCases.Size, SharedShortFormCases.Size, 0), canvas);
        pack.CalculateLayout();
        decorator.Render(pack);
        var control = MockPlotControl.Create();
        plot.Axes.Link(control, true);
        var periodic = plot.Add.Signal<double>(SharedShortFormCases.SampleValues, SharedShortFormCases.Value);
        var placement = new SegmentPlacement(1, SharedShortFormCases.Value, Higher);

        await Assert.That(collection.Figures[0].Title).IsEqualTo(string.Empty);
        await Assert.That(periodic.Data.Period).IsEqualTo(SharedShortFormCases.Value);
        await Assert.That(IntervalHandles.MoveSegment(-1, placement, SharedShortFormCases.Size, SharedShortFormCases.Size)).IsEqualTo(placement);
        await Assert.That(Generate.SquareWaveFromSines(SharedShortFormCases.Count, SharedShortFormCases.Value).Length).IsEqualTo(SharedShortFormCases.Count);
    }
}
