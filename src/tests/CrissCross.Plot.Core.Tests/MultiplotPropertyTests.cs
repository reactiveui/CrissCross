// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.MultiplotLayouts;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.HostCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks figures with several plots share out their space, and keep track of their plots.</summary>
public sealed class MultiplotPropertyTests
{
    /// <summary>The number of plots in a small figure.</summary>
    private const int Pair = 2;

    /// <summary>The largest position of a figure on its canvas.</summary>
    private const int MaximumOffset = 200;

    /// <summary>The smallest side of a figure.</summary>
    private const int MinimumSide = 50;

    /// <summary>The largest side of a figure.</summary>
    private const int MaximumSide = 1_000;

    /// <summary>The largest rounding error allowed, in pixels.</summary>
    private const float Tolerance = 0.01F;

    /// <summary>Makes figures, some of which do not start at the corner of their canvas.</summary>
    private static readonly Gen<PixelRect> _figures =
        from left in Gen.Int[0, MaximumOffset]
        from top in Gen.Int[0, MaximumOffset]
        from width in Gen.Int[MinimumSide, MaximumSide]
        from height in Gen.Int[MinimumSide, MaximumSide]
        select new PixelRect(left, left + width, top + height, top);

    /// <summary>Checks several plots drawn on a scaled surface are laid out in the coordinates of the canvas.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RenderOnAScaledSurface_LaysTheFigureOutInCanvasUnits()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[MinimumSide, MaximumOffset], Gen.Int[MinimumSide, MaximumOffset], Gen.Int[1, Pair + 1], Drawn.Of), static input =>
        {
            var (width, height, scale) = input;
            using var plot = new Plot();
            var multiplot = new Multiplot();
            multiplot.Reset(plot);
            using var surface = SKSurface.Create(new SKImageInfo(width * scale, height * scale));
            surface.Canvas.Scale(scale);
            multiplot.Render(surface);
            PixelRect expected = new(0, width, height, 0);
            return plot.LastRender.FigureRect.Equals(expected);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks dragging a divider moves it, keeps both rows a usable height, and leaves the rest of the figure alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DraggingADivider_MovesOnlyItsRows()
    {
        const int MaximumRows = 6;
        var inputs = Gen.Select(Gen.Int[2, MaximumRows], _figures, Gen.Int[0, MaximumRows], Gen.Int[0, MaximumRows], Gen.Int[-MaximumSide, MaximumSide + MaximumOffset], Drawn.Of);
        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var (count, figure, dividerSeed, expandingSeed, target) = input;
            var plots = CreatePlots(count);
            var layout = new DraggableRows { ExpandingPlotIndex = expandingSeed % count };
            var before = layout.GetSubplotRectangles(plots, figure);
            var divider = dividerSeed % (count - 1);
            var found = layout.GetDivider(before[divider].Bottom);
            layout.SetDivider(divider, target);
            var after = layout.GetSubplotRectangles(plots, figure);
            var smallest = Math.Min(layout.MinimumHeight, before[divider].Height) - Tolerance;
            var isKept = true;
            for (var i = 0; i < count; i++)
            {
                isKept &= i == divider || i == divider + 1 ? after[i].Height >= smallest : IsClose(before[i], after[i]);
            }

            var low = after[divider].Top + layout.MinimumHeight;
            var high = after[divider + 1].Bottom - layout.MinimumHeight;
            var isReached = target < low || target > high || Math.Abs(after[divider].Bottom - target) < Tolerance;
            return found == divider && isKept && isReached && IsStacked(after, figure);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the plot under the cursor is the one drawn there, and that a removed plot is not found.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetPlotAtPixel_FindsTheDrawnPlot()
    {
        const int Side = 100;
        const int Quarter = Side / 4;
        const int Bottom = Side - Quarter;
        const float Middle = Side / 2F;
        var multiplot = new Multiplot();
        multiplot.AddPlots(Pair);
        var upper = multiplot.GetPlot(0);
        var lower = multiplot.GetPlot(1);
        lower.FigureBackground.Color = Colors.Red;
        using (var image = multiplot.Render(Side, Side))
        {
            await Assert.That(image.GetArrayRGB()[Side - 1, 0]).IsEqualTo(Colors.Red);
        }

        await Assert.That(multiplot.GetPlotAtPixel(new(Quarter, Quarter))).IsSameReferenceAs(upper);
        await Assert.That(multiplot.GetPlotAtPixel(new(Quarter, Bottom))).IsSameReferenceAs(lower);
        await Assert.That(multiplot.LastRender.GetLastRenderRectangle(lower)?.Top).IsEqualTo(Middle);
        await Assert.That(multiplot.GetPlotAtPixel(new(MaximumOffset, 0))).IsNull();

        multiplot.RemovePlot(lower);
        await Assert.That(multiplot.GetPlotAtPixel(new(Quarter, Bottom))).IsNull();
        multiplot.Subplots.Remove(upper);
        var replacement = multiplot.AddPlot();
        using var again = multiplot.Render(Side, Side);
        await Assert.That(multiplot.GetPlotAtPixel(new(Quarter, Quarter))).IsSameReferenceAs(replacement);
        await Assert.That(multiplot.LastRender.GetLastRenderRectangle(upper)).IsNull();

        multiplot.Reset(upper);
        await Assert.That(multiplot.GetPlots()).IsEquivalentTo([upper]);
        multiplot.AddPlots(Pair);
        multiplot.Reset();
        await Assert.That(multiplot.Count()).IsEqualTo(1);
    }

    /// <summary>Checks plots with shared axes follow the one that changed, along the shared direction only.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SharedAxes_FollowTheChangedPlot()
    {
        const int MaximumValue = 50;
        var limits = Gen.Select(Gen.Int[-MaximumValue, MaximumValue], Gen.Int[1, MaximumValue], static (start, length) => new CoordinateRange(start, start + length));
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(limits, limits, Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (x, y, sharesX, changesSecond) = input;
            var multiplot = new Multiplot();
            multiplot.AddPlots(Pair);
            var plots = multiplot.GetPlots();
            foreach (var plot in plots)
            {
                plot.Axes.SetLimits(0, 1, 0, 1);
            }

            if (sharesX)
            {
                multiplot.SharedAxes.ShareX(plots);
            }
            else
            {
                multiplot.SharedAxes.ShareY(plots);
            }

            using var canvas = new SKNoDrawCanvas(MaximumOffset, MaximumOffset);
            var area = new PixelRect(0, MaximumOffset, MaximumOffset, 0);
            multiplot.Render(canvas, area);
            var (changed, other) = changesSecond ? Drawn.Of(plots[1], plots[0]) : Drawn.Of(plots[0], plots[1]);
            changed.Axes.SetLimits(new AxisLimits(x, y));
            multiplot.Render(canvas, area);
            var unchanged = new CoordinateRange(0, 1);
            return changed.Axes.GetLimits() == new AxisLimits(x, y) && other.Axes.GetLimits() == new AxisLimits(sharesX ? x : unchanged, sharesX ? unchanged : y);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks collapsing hides only the axes between plots.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CollapseVertically_KeepsTheOuterAxes()
    {
        const int Count = 3;
        var multiplot = new Multiplot();
        multiplot.AddPlots(Count);
        multiplot.CollapseVertically();

        for (var i = 0; i < Count; i++)
        {
            var axes = multiplot.GetPlot(i).Axes;
            await Assert.That(axes.Top.MaximumSize > 0).IsEqualTo(i == 0);
            await Assert.That(axes.Bottom.MaximumSize > 0).IsEqualTo(i == Count - 1);
        }
    }

    /// <summary>Checks an arrangement of plots adds, finds, draws, saves and removes them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Multiplots_ManageTheirPlots()
    {
        var folder = Directory.CreateTempSubdirectory();
        var path = Path.Combine(folder.FullName, "multiplot.png");
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, Plots], count =>
        {
            using var source = new Plot();
            var ok = true;
            foreach (var multiplot in new IMultiplot[] { new Multiplot(), new Multiplot(source) })
            {
                multiplot.Reset();
                multiplot.AddPlots(count);
                var added = multiplot.AddPlot();
                using var extra = new Plot();
                multiplot.AddPlot(extra);
                ok &= multiplot.Count() == count + 1 + 1 && ReferenceEquals(multiplot.GetPlot(count), added) && multiplot.GetPlots().Length == multiplot.Subplots.Count;
                multiplot.RemovePlot(extra);
                multiplot.RemovePlot(added);
                multiplot.Layout = new Rows();
                multiplot.CollapseVertically();
                using var surface = Drawing.CreateSurface(HostCases.Side, HostCases.Side);
                multiplot.Render(surface);
                multiplot.Render(surface.Canvas, new(0, HostCases.Side, HostCases.Side, 0));
                var first = multiplot.GetPlot(0);
                var area = multiplot.LastRender.GetLastRenderRectangle(first);
                ok &= area is { } rectangle && ReferenceEquals(multiplot.GetPlotAtPixel(rectangle.Center), first)
                    && multiplot.SharedAxes is not null && multiplot.PreRenderActions is not null && multiplot.SavePng(path, HostCases.Side, HostCases.Side).Path == path;
                using var image = multiplot.Render(HostCases.Side, HostCases.Side);
                multiplot.Reset(source);
                ok &= image.Width == HostCases.Side && multiplot.Count() == 1 && ReferenceEquals(multiplot.GetPlot(0), source);
            }

            return ok;
        });
        folder.Delete(true);

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Creates plots.</summary>
    /// <param name="count">The number of plots.</param>
    /// <returns>The plots.</returns>
    private static SubplotCollection CreatePlots(int count)
    {
        var plots = new SubplotCollection();
        for (var i = 0; i < count; i++)
        {
            plots.Add(new());
        }

        return plots;
    }

    /// <summary>Checks rows fill a figure from top to bottom.</summary>
    /// <param name="rows">The rows.</param>
    /// <param name="figure">The figure.</param>
    /// <returns>Whether they do.</returns>
    private static bool IsStacked(PixelRect[] rows, PixelRect figure)
    {
        var next = figure.Top;
        var isStacked = true;
        foreach (var row in rows)
        {
            isStacked &= IsClose(row, new(figure.Left, figure.Right, row.Bottom, next)) && row.Bottom >= row.Top;
            next = row.Bottom;
        }

        return isStacked && Math.Abs(next - figure.Bottom) < Tolerance;
    }

    /// <summary>Compares two rectangles, allowing for rounding.</summary>
    /// <param name="actual">The rectangle found.</param>
    /// <param name="expected">The rectangle wanted.</param>
    /// <returns>Whether they match.</returns>
    private static bool IsClose(PixelRect actual, PixelRect expected) =>
        Math.Abs(actual.Left - expected.Left) < Tolerance
        && Math.Abs(actual.Right - expected.Right) < Tolerance
        && Math.Abs(actual.Bottom - expected.Bottom) < Tolerance
        && Math.Abs(actual.Top - expected.Top) < Tolerance;
}
