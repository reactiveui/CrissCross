// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>BarPlot</c>.</summary>
public sealed partial class BarPlotPropertyTests
{
    /// <summary>Checks collections with nothing in them report nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EmptyCollections_ReportNothing()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, OptionCases.Most], static size =>
        {
            using var plot = new Plot();
            BarPlot bars = new([]);
            BoxPlot boxes = new();
            Coordinates[] nothing = [];
            Coordinates[] one = [new(size, size)];
            var empty = plot.Add.Markers(nothing, MarkerShape.FilledCircle, size);
            var hidden = plot.Add.Markers(one, MarkerShape.None, size);
            _ = plot.Add.Polygon(Polygon.Empty.Coordinates);
            plot.Legend.IsVisible = true;
            plot.RenderInMemory(OptionCases.Side, OptionCases.Side);
            return !bars.LabelsOnTop && !bars.Horizontal && bars.Color.Equals(default(Color)) && boxes.FillColor.Equals(default(Color))
                && boxes.LineColor.Equals(default(Color)) && boxes.LineWidth.CompareTo(0) == 0 && empty is not null && hidden is not null;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the shortcuts of bar plots and annotations.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BarPlot_AndAnnotation_ShortcutsAreTheirStyles()
    {
        var checks = PropertyCheck.Holds(PlottableAliasCases.SampleValues, static v =>
        {
            var bars = new BarPlot([]);
            var note = new Annotation();
            var shortcuts = PlottableAliasCases.Same(new(() => bars.ValueLabel, x => bars.ValueLabel = x), new(() => bars.ValueLabelStyle.Text, x => bars.ValueLabelStyle.Text = x), v.Texts);

            note.OffsetX = v.Sizes.First;
            note.OffsetY = v.Sizes.Second;
            return shortcuts && Exactly.Same(note.PixelOffset.X, v.Sizes.First) && Exactly.Same(note.PixelOffset.Y, v.Sizes.Second)
                && Exactly.Same(note.OffsetX, v.Sizes.First) && Exactly.Same(note.OffsetY, v.Sizes.Second);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a bar plot draws its bars from zero to their values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BarPlot_DrawsItsBars()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(PlottablePlacementCases.Length, PlottablePlacementCases.Length, Drawn.Of), static input =>
        {
            var (first, second) = input;
            using var plot = Picture.Blank();
            var bars = plot.Add.Bars([0.0, PlottablePlacementCases.Half], [(double)first, second]);
            foreach (var bar in bars.Bars)
            {
                bar.FillColor = PlottablePlacementCases.Ink;
                bar.LineWidth = 0;
                bar.Size = 1;
            }

            var ink = Picture.Of(plot).Find(PlottablePlacementCases.Ink);
            return Math.Abs(ink.Third - ink.Second - ((PlottablePlacementCases.Half + 1) * Picture.Unit)) <= PlottablePlacementCases.Rounding
                && Math.Abs(ink.Fifth - ink.Fourth - (Math.Max(first, second) * Picture.Unit)) <= PlottablePlacementCases.Rounding;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks bar labels on top are drawn over things added later, and the others under them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BarPlot_LabelsOnTopAreDrawnLast()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[1, PlottableSettingDrawingCases.Span - PlottableSettingDrawingCases.Rounding], Gen.Bool, Drawn.Of), static input =>
        {
            var (height, onTop) = input;
            using var plot = Picture.Blank();
            var bars = plot.Add.Bars([(double)height]);
            bars.Bars[0].Label = "MM";
            bars.ValueLabelStyle.ForeColor = PlottableSettingDrawingCases.Other;
            bars.ValueLabelStyle.FontSize = PlottableSettingDrawingCases.LargeText;
            bars.LabelsOnTop = onTop;
            var cover = plot.Add.Rectangle(-Picture.Reach, Picture.Reach, -Picture.Reach, Picture.Reach);
            cover.FillColor = PlottableSettingDrawingCases.Ink;

            return Picture.Of(plot).Find(PlottableSettingDrawingCases.Other).First > 0 == onTop;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
