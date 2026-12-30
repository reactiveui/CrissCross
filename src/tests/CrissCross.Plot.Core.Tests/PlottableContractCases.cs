// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the promises that everything on a plot keeps, for every item in the catalogue and every way of adding it.</summary>
internal static class PlottableContractCases
{
    /// <summary>The smallest width and height of a picture.</summary>
    internal const int SmallestSize = 200;

    /// <summary>The longest legend text.</summary>
    internal const int MaximumText = 12;

    /// <summary>The largest rounding error allowed.</summary>
    internal const double Tolerance = 1e-6;

    /// <summary>Backs <see cref="Names"/>.</summary>
    private static readonly string[] _names = [.. PlottableCatalogue.GetNames()];

    /// <summary>Gets the items that draw nothing until more is set on them.</summary>
    internal static HashSet<string> Blank { get; } = [with(StringComparer.Ordinal), "IsoLines"];

    /// <summary>Gets the names in the catalogue, in order.</summary>
    internal static string[] Names => [.. _names];

    /// <summary>Adds the first way of the item at a position in the catalogue.</summary>
    /// <param name="which">The position.</param>
    /// <param name="plot">The plot.</param>
    /// <returns>The item.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static IPlottable Add(int which, Plot plot) => PlottableCatalogue.Items[Names[which]][0](plot);

    /// <summary>Checks a scale takes in a range. A side with no number asks for nothing.</summary>
    /// <param name="minimum">The low end of the scale.</param>
    /// <param name="maximum">The high end of the scale.</param>
    /// <param name="low">The low end of the range.</param>
    /// <param name="high">The high end of the range.</param>
    /// <returns>Whether it does.</returns>
    internal static bool Covers(double minimum, double maximum, double low, double high)
    {
        var from = Math.Min(minimum, maximum) - Tolerance;
        var to = Math.Max(minimum, maximum) + Tolerance;
        return (!double.IsFinite(low) || (low >= from && low <= to)) && (!double.IsFinite(high) || (high >= from && high <= to));
    }

    /// <summary>Draws a plot holding one item.</summary>
    /// <param name="add">How to add the item.</param>
    /// <param name="size">The width and height.</param>
    /// <param name="visible">Whether the item is shown.</param>
    /// <returns>The picture.</returns>
    internal static byte[] Picture(Func<Plot, IPlottable> add, int size, bool visible)
    {
        using var plot = new Plot();
        add(plot).IsVisible = visible;
        return plot.GetImage(size, size).GetImageBytes();
    }
}
