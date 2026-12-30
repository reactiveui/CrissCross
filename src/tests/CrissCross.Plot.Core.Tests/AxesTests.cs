// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisRules;
using CrissCross.Plot.Plottables;
using CrissCross.Plot.StarAxes;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.AutoScalerCases;
using static CrissCross.Plot.Core.Tests.DrawnStyleCases;
using static CrissCross.Plot.Core.Tests.SharedShortFormCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>Axes</c>.</summary>
public sealed class AxesTests
{
    /// <summary>Checks an item moved to another plot before it is drawn takes that plot's axes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AutoScaleAll_GivesAMovedItemTheAxesOfItsNewPlot()
    {
        using var first = new Plot();
        using var second = new Plot();
        var item = first.Add.Marker(Past, Past);
        first.Remove(item);
        _ = second.Add.Plottable(item);
        second.Axes.AutoScaler.AutoScaleAll(second.PlottableList);
        await Assert.That(item.Axes.XAxis).IsSameReferenceAs(second.Axes.Bottom);
        await Assert.That(item.Axes.YAxis).IsSameReferenceAs(second.Axes.Left);
    }

    /// <summary>Checks fixing the horizontal or vertical axis also stops it snapping.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SnapRules_LeaveLockedAxesAlone()
    {
        using var plot = AxisRuleCases.Open(new(0, 1), new(0, 1), hasTicks: true);
        var locked = new CoordinateRange(1.0 / AxisRuleCases.MaximumValue, 1);
        plot.Axes.Rules.Add(new LockedHorizontal(plot.Axes.Bottom, locked.Min, locked.Max));
        plot.Axes.Rules.Add(new LockedVertical(plot.Axes.Left, locked.Min, locked.Max));
        plot.Axes.Rules.Add(new SnapToTicksX(plot.Axes.Bottom));
        plot.Axes.Rules.Add(new SnapToTicksY(plot.Axes.Left));

        plot.DrawLayout();

        await Assert.That(plot.Axes.GetLimits()).IsEqualTo(new(locked, locked));
    }

    /// <summary>Checks each side's axis label and ticks are drawn on that side.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Axes_AreDrawnOnTheirSides()
    {
        using var left = Framed();
        using var right = Framed();
        using var bottom = Framed();
        using var top = Framed();
        DrawnStyleCases.Label(left.Axes.Left);
        DrawnStyleCases.Label(right.Axes.Right);
        DrawnStyleCases.Label(bottom.Axes.Bottom);
        DrawnStyleCases.Label(top.Axes.Top);
        var west = Picture.Of(left).Find(DrawnStyleCases.Ink);
        var east = Picture.Of(right).Find(DrawnStyleCases.Ink);
        var south = Picture.Of(bottom).Find(DrawnStyleCases.Ink);
        var north = Picture.Of(top).Find(DrawnStyleCases.Ink);

        // A label sits against its panel, which may reach a few pixels over the edge of the data area.
        const int near = Picture.Margin + Picture.Margin;
        const int far = Picture.Side - near;
        await Assert.That(west.First).IsGreaterThan(0);
        await Assert.That(west.Third).IsLessThan(near);
        await Assert.That(east.First).IsGreaterThan(0);
        await Assert.That(east.Second).IsGreaterThan(far);
        await Assert.That(south.First).IsGreaterThan(0);
        await Assert.That(south.Fourth).IsGreaterThan(far);
        await Assert.That(north.First).IsGreaterThan(0);
        await Assert.That(north.Fifth).IsLessThan(near);
    }

    /// <summary>Checks star axes draw without a rotation.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StarAxes_ShortFormsDrawUnturned()
    {
        using var plot = new Plot();
        _ = plot.GetImage(SharedShortFormCases.Size, SharedShortFormCases.Size);
        using SKBitmap bitmap = new(SharedShortFormCases.Size, SharedShortFormCases.Size);
        using SKCanvas canvas = new(bitmap);
        using RenderPack pack = new(plot, new(0, SharedShortFormCases.Size, SharedShortFormCases.Size, 0), canvas);
        pack.CalculateLayout();
        Axes axes = new() { XAxis = plot.Axes.Bottom, YAxis = plot.Axes.Left };
        PlainSpokes spoked = new();
        CircularStarAxis circular = new();
        PolygonalStarAxis polygonal = new();

        spoked.Render(pack, axes, SharedShortFormCases.Value, SharedShortFormCases.Count);
        spoked.RenderSpokes(pack, axes, SharedShortFormCases.Value, SharedShortFormCases.Count);
        circular.Render(pack, axes, SharedShortFormCases.Value, SharedShortFormCases.Count);
        circular.RenderSpokes(pack, axes, SharedShortFormCases.Value, SharedShortFormCases.Count);
        polygonal.Render(pack, axes, SharedShortFormCases.Value, SharedShortFormCases.Count);
        polygonal.RenderSpokes(pack, axes, SharedShortFormCases.Value, SharedShortFormCases.Count);

        await Assert.That(Array.Exists(bitmap.Pixels, static color => color.Alpha != 0)).IsTrue();
    }
}
