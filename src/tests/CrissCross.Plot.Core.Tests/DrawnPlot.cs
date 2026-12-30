// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>A plot that has been drawn once, with the same view on both axes.</summary>
internal static class DrawnPlot
{
    /// <summary>The side of the plot drawn.</summary>
    internal const int Side = 400;

    /// <summary>The end of the view on both axes.</summary>
    internal const double End = 10;

    /// <summary>Makes a plot with the same view on both axes that has been drawn once.</summary>
    /// <returns>The plot.</returns>
    internal static Plot Draw()
    {
        var plot = new Plot();
        using var surface = Drawing.CreateSurface(Side, Side);
        plot.Axes.SetLimits(0, End, 0, End);
        plot.Render(surface.Canvas, Side, Side);
        return plot;
    }
}
