// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks where boxes, histograms, heat maps, pictures and other parts land, on ten pixels to the unit.</summary>
internal static class PlottablePlacementCases
{
    /// <summary>The pixels an edge may be out by.</summary>
    internal const int Rounding = 2;

    /// <summary>The width of measured lines.</summary>
    internal const int Thick = 4;

    /// <summary>The furthest a part is placed from the middle, in units.</summary>
    internal const int Span = 7;

    /// <summary>The number of values in a histogram.</summary>
    internal const int Samples = 12;

    /// <summary>Halves a length.</summary>
    internal const double Half = 2;

    /// <summary>The number of tenths in one.</summary>
    internal const double Tenth = 10;

    /// <summary>The place of a heat map cell from the middle, in units; the map reaches twice as far.</summary>
    internal const int Cell = 4;

    /// <summary>A quarter turn in degrees.</summary>
    internal const double QuarterTurn = 90;

    /// <summary>The largest error of a calculated limit.</summary>
    internal const double Tolerance = 1e-9;

    /// <summary>The color looked for.</summary>
    internal static readonly Color Ink = new(255, 0, 255);

    /// <summary>A whole length from one to the span.</summary>
    internal static readonly Gen<int> Length = Gen.Int[1, Span];

    /// <summary>Counts the legend entries of an item.</summary>
    /// <param name="item">The item.</param>
    /// <returns>The count.</returns>
    internal static int Count(IPlottable item)
    {
        LegendItem[] entries = [.. item.LegendItems];
        return entries.Length;
    }
}
