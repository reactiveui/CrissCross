// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.TickGenerators;

namespace CrissCross.Plot.Core.Tests;

/// <summary>A drawn plot whose two directions can be compared.</summary>
internal static class SquarePlot
{
    /// <summary>The side of the square plots, whose data area is the whole picture.</summary>
    internal const int Side = 200;

    /// <summary>The end of the view on both axes.</summary>
    internal const int End = 10;

    /// <summary>The furthest tick from zero.</summary>
    private const int TickReach = 60;

    /// <summary>The rounding allowed between the two directions.</summary>
    private const double Allowed = 1e-9;

    /// <summary>Makes a drawn plot with a square data area, the same view and the same whole-number ticks on both axes.</summary>
    /// <returns>The plot.</returns>
    internal static Plot DrawSquare()
    {
        var positions = new double[TickReach + TickReach + 1];
        for (var i = 0; i < positions.Length; i++)
        {
            positions[i] = i - TickReach;
        }

        var plot = new Plot();
        plot.Layout.Frameless();
        plot.Axes.Bottom.TickGenerator = new NumericManual(positions, new string[positions.Length]);
        plot.Axes.Left.TickGenerator = new NumericManual(positions, new string[positions.Length]);
        plot.Axes.SetLimits(0, End, 0, End);
        using var surface = Drawing.CreateSurface(Side, Side);
        plot.Render(surface.Canvas, Side, Side);
        return plot;
    }

    /// <summary>Gets whether the two axes of a plot show the same range.</summary>
    /// <param name="plot">The plot.</param>
    /// <returns><see langword="true"/> when they do.</returns>
    internal static bool Agree(Plot plot) =>
        Math.Abs(plot.Axes.Bottom.Min - plot.Axes.Left.Min) <= Allowed && Math.Abs(plot.Axes.Bottom.Max - plot.Axes.Left.Max) <= Allowed;
}
