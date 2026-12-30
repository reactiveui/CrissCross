// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.MemoryLimitCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>Legend</c>.</summary>
public sealed class LegendTests
{
    /// <summary>Checks the legend shows an item's color in the corner asked for, and nothing when hidden.</summary>
    /// <param name="alignment">The corner.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodDataSource(typeof(DrawnStyleCases), nameof(DrawnStyleCases.Alignments))]
    public async Task Legend_IsShownWhereAsked(Alignment alignment)
    {
        using var plot = Picture.Blank();
        var line = plot.Add.Line(-DrawnStyleCases.Near, -DrawnStyleCases.Near, -DrawnStyleCases.Near, -DrawnStyleCases.Near);
        line.LineColor = DrawnStyleCases.Ink;
        line.LineWidth = DrawnStyleCases.Thick;
        line.LegendText = "item";

        // Text for the legend shows it, so hide it to see the line alone.
        _ = plot.HideLegend();
        var without = Picture.Of(plot).Find(DrawnStyleCases.Ink).First;
        _ = plot.ShowLegend(alignment);
        var shown = Picture.Of(plot).Find(DrawnStyleCases.Ink);
        _ = plot.HideLegend();
        var hidden = Picture.Of(plot).Find(DrawnStyleCases.Ink).First;
        var name = alignment.ToString();
        const int middle = Picture.Side / 2;
        await Assert.That(shown.First).IsGreaterThan(without);
        await Assert.That(hidden).IsEqualTo(without);
        if (name.EndsWith("Right", StringComparison.Ordinal))
        {
            await Assert.That(shown.Third).IsGreaterThan(middle);
        }

        if (name.StartsWith("Upper", StringComparison.Ordinal))
        {
            await Assert.That(shown.Fourth).IsLessThan(middle);
        }
    }

    /// <summary>Checks a legend made huge by its text is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Legend_WithTooMuchText_IsRefused()
    {
        using var plot = new Plot();
        plot.Add.Marker(0, 0).LegendText = new string('\n', LegendLines) + new string('x', LegendColumns);
        await Assert.That(plot.GetLegendImage).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Checks an item with a legend text appears in the legend.</summary>
    /// <param name="name">The item.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    [MethodDataSource(typeof(PlottableDrawingCases), nameof(PlottableDrawingCases.GetNames))]
    public async Task LegendText_AddsLegendItem(string name)
    {
        using var plot = new Plot();
        var item = PlottableCatalogue.Items[name][0](plot);
        List<LegendItem> before = [.. item.LegendItems];
        if (item is IHasLegendText named)
        {
            named.LegendText = name;
            List<LegendItem> after = [.. item.LegendItems];
            await Assert.That(after.Exists(entry => entry.LabelText == name)).IsTrue();
        }

        _ = plot.ShowLegend();
        plot.RenderInMemory(PlottableDrawingCases.Width, PlottableDrawingCases.Height);

        await Assert.That(before.TrueForAll(static entry => entry is not null)).IsTrue();
    }
}
