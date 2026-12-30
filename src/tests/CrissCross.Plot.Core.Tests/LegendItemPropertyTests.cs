// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.DrawingPrimitiveCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the rules of legend entries.</summary>
public sealed partial class LegendItemPropertyTests
{
    /// <summary>Checks the marker color of a legend entry is its fill color, and there is a list of no entries.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LegendEntries_UseTheFillAsTheMarkerColor()
    {
        var checks = PropertyCheck.Holds(Gen.UInt, static argb =>
        {
            var color = Color.FromARGB(argb);
            var entry = new LegendItem { MarkerColor = color };
            LegendItem[] none = [.. LegendItem.None];
            return entry.MarkerColor == color && entry.MarkerFillColor == color && entry.MarkerLineColor == color && none.Length == 0;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a legend item made for a plottable carries the styles it was made with.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LegendItems_CarryTheirStyles()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, Corner], Gen.String, Drawn.Of), static input =>
        {
            var (width, label) = input;
            using var plot = new Plot();
            var owner = plot.Add.Marker(width, width);
            LineStyle line = new(width);
            MarkerStyle marker = new(MarkerShape.FilledCircle, width);
            FillStyle fill = new() { Color = Colors.Red };
            var whole = new LegendItem { Plottable = owner, LabelText = label, LineStyle = line, MarkerStyle = marker, FillStyle = fill, OutlineStyle = line };
            whole.ArrowStyle = new();
            var ok = ReferenceEquals(One(LegendItem.Single(whole)), whole) && ReferenceEquals(whole.Plottable, owner)
                && ReferenceEquals(whole.LineStyle, line) && ReferenceEquals(whole.MarkerStyle, marker)
                && ReferenceEquals(whole.FillStyle, fill) && ReferenceEquals(whole.OutlineStyle, line) && whole.ArrowStyle is not null;
            var marked = One(LegendItem.Single(owner, label, marker));
            var markedLine = One(LegendItem.Single(owner, label, marker, line));
            var lineMarked = One(LegendItem.Single(owner, label, line, marker));
            var lined = One(LegendItem.Single(owner, label, line));
            var filled = One(LegendItem.Single(owner, label, fill));
            var filledLine = One(LegendItem.Single(owner, label, fill, line));
            return ok && marked.MarkerStyle.Equals(marker) && markedLine.MarkerStyle.Equals(marker) && DrawingPrimitiveCases.Near(markedLine.LineStyle.Width, width)
                && DrawingPrimitiveCases.Near(lineMarked.LineStyle.Width, width) && lineMarked.MarkerStyle.Equals(marker) && DrawingPrimitiveCases.Near(lined.LineStyle.Width, width)
                && filled.FillStyle.Color.Equals(Colors.Red) && filledLine.FillStyle.Color.Equals(Colors.Red) && DrawingPrimitiveCases.Near(filledLine.LineStyle.Width, width)
                && marked.LabelText == label && lined.LabelText == label && filled.LabelText == label;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
