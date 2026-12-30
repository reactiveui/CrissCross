// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
namespace CrissCross.Plot.Core.Tests;

/// <summary>Draws everything that can be added to a plot.</summary>
public static class PlottableDrawingCases
{
    /// <summary>The width of each drawing.</summary>
    internal const int Width = 300;

    /// <summary>The height of each drawing.</summary>
    internal const int Height = 200;

    /// <summary>The start of both axes.</summary>
    internal const double Start = -1;

    /// <summary>The end of both axes.</summary>
    internal const double End = 7;

    /// <summary>Gets the name of each item in the catalogue.</summary>
    /// <returns>The names.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<string> GetNames() => PlottableCatalogue.GetNames();

    /// <summary>Removes an item. A hidden line takes its place, because a plot with no items at all chooses its ticks differently.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="item">The item.</param>
    internal static void ReplaceWithHiddenLine(Plot plot, IPlottable item)
    {
        plot.Remove(item);
        plot.Add.Line(0, 0, 1, 1).IsVisible = false;
    }

    /// <summary>Draws an item on fixed axes.</summary>
    /// <param name="add">Adds the item.</param>
    /// <param name="change">Changes the plot before it is drawn.</param>
    /// <returns>The pixels of the picture.</returns>
    internal static byte[] Draw(Func<Plot, IPlottable> add, Action<Plot, IPlottable> change)
    {
        using var plot = new Plot();
        var item = add(plot);
        if (item is IManagesAxisLimits manager)
        {
            manager.ManageAxisLimits = false;
        }

        change(plot, item);
        plot.Axes.SetLimits(Start, End, Start, End);
        using var picture = plot.GetImage(Width, Height);
        return picture.GetImageBytes(ImageFormat.Bmp);
    }
}
