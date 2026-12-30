// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Plot.Plottables.Interactive;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the fixed and draggable straight lines: where they sit, when they are drawn and what the pointer finds.</summary>
public sealed partial class AxisLinePropertyTests
{
    /// <summary>Half the width and height of the view.</summary>
    private const int View = 10;

    /// <summary>The width of each drawing.</summary>
    private const int Width = 320;

    /// <summary>The height of each drawing.</summary>
    private const int Height = 240;

    /// <summary>Moves a whole number off the edge of the view.</summary>
    private const double Nudge = 0.5;

    /// <summary>Makes a position in or out of view, which never sits on the edge of it.</summary>
    private static readonly Gen<double> _positions = Gen.Int[-View - View, View + View - 1].Select(static value => value + Nudge);

    /// <summary>Checks a fixed line reports its own position, and the pointer finds it only when it can be dragged.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FixedLines_ReportTheirPosition()
    {
        var checks = PropertyCheck.Holds(Gen.Select(_positions, _positions, Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (position, pointer, upright, draggable) = input;
            using var plot = new Plot();
            var line = Add(plot, position, upright);
            line.IsDraggable = draggable;
            CoordinateRect around = new(pointer - 1, pointer + 1, pointer - 1, pointer + 1);
            var limits = line.GetAxisLimits();
            line.EnableAutoscale = false;
            var expected = upright ? AxisLimits.HorizontalOnly(position, position) : AxisLimits.VerticalOnly(position, position);
            return line.IsUnderMouse(around) == (draggable && Math.Abs(pointer - position) <= 1)
                && limits.Equals(expected) && line.GetAxisLimits().Equals(AxisLimits.NoLimits);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a draggable upright line follows the pointer, and is drawn with its label.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InteractiveVerticalLine_FollowsThePointer()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(_positions, _positions, Gen.Bool, Drawn.Of), static input =>
        {
            var (from, to, opposite) = input;
            using var plot = new Plot();
            var line = plot.Add.InteractiveVerticalLine(from);
            var handle = line.GetHandle(new(from - 1, from + 1, -1, 1));
            var missed = line.GetHandle(new(from + 1, from + View, -1, 1));
            if (handle is not { } grabbed || missed is not null)
            {
                return false;
            }

            line.PressHandle(grabbed);
            line.MoveHandle(grabbed, new(to, 0));
            line.ReleaseHandle(grabbed);
            var moved = Exactly.Same(line.X, to) && grabbed.Cursor == line.Cursor;
            var bare = Render(target => _ = target.Add.InteractiveVerticalLine(to));
            var labelled = Render(target =>
            {
                var drawn = target.Add.InteractiveVerticalLine(to);
                drawn.Text = "line";
                drawn.LabelOppositeAxis = opposite;
            });
            line.IsVisible = false;
            return moved && line.GetHandle(new(to - 1, to + 1, -1, 1)) is null && !Same(labelled, bare) == Math.Abs(to) < View;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the color of an axis line goes to its line and to the background of its label.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AxisLine_ColorReachesTheLineAndTheLabel()
    {
        var checks = PropertyCheck.Holds(PlottableAliasCases.SampleValues, static v =>
        {
            var line = new VerticalLine { Color = v.Colors.First };
            return line.LineStyle.Color == v.Colors.First && line.LabelStyle.BackgroundColor == v.Colors.First && line.Color == v.Colors.First;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks an axis line is drawn at its position and listed unless left out of the legend.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AxisLine_SitsAtItsPositionAndListsItsText()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[-PlottablePlacementCases.Span, PlottablePlacementCases.Span], Gen.Bool, Gen.String, Drawn.Of), static input =>
        {
            var (position, excluded, name) = input;
            using var plot = Picture.Blank();
            var line = plot.Add.VerticalLine(0);
            line.Position = position;
            line.LineColor = PlottablePlacementCases.Ink;
            line.LineWidth = PlottablePlacementCases.Thick;
            line.LabelText = string.Empty;
            line.LegendText = name;
            line.ExcludeFromLegend = excluded;
            _ = plot.HideLegend();
            var ink = Picture.Of(plot).Find(PlottablePlacementCases.Ink);
            LegendItem[] legend = [.. line.LegendItems];

            var column = Picture.Margin + ((position + Picture.Reach) * Picture.Unit);
            return Math.Abs(((double)(ink.Second + ink.Third) / PlottablePlacementCases.Rounding) - column) <= PlottablePlacementCases.Rounding
                && legend.Length == 1 && legend[0].LabelText == (excluded ? string.Empty : name);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Adds a fixed line.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="position">Where it sits.</param>
    /// <param name="upright">Whether it runs up the plot.</param>
    /// <returns>The line.</returns>
    private static IAxisLine Add(Plot plot, double position, bool upright) =>
        upright ? plot.Add.VerticalLine(position) : plot.Add.HorizontalLine(position);

    /// <summary>Draws a plot of a fixed view.</summary>
    /// <param name="fill">Adds what to draw.</param>
    /// <returns>The drawing.</returns>
    private static byte[] Render(Action<Plot> fill)
    {
        using var plot = new Plot();
        fill(plot);
        plot.Axes.SetLimits(-View, View, -View, View);
        return plot.GetImage(Width, Height).GetImageBytes();
    }

    /// <summary>Checks two drawings are the same.</summary>
    /// <param name="first">One drawing.</param>
    /// <param name="second">The other drawing.</param>
    /// <returns>Whether every byte matches.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static bool Same(byte[] first, byte[] second) => first.AsSpan().SequenceEqual(second);
}
