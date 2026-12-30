// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>
/// Checks what plottables draw, report and list against plain geometry: a <see cref="Picture"/> has ten pixels to
/// the unit, so a length in units or pixels can be measured on it.
/// </summary>
internal static class PlottableMeasureCases
{
    /// <summary>The pixels an edge may be out by.</summary>
    internal const int Rounding = 2;

    /// <summary>The width of measured lines; a thinner one is smeared too pale to be found.</summary>
    internal const int Thick = 4;

    /// <summary>The size of a label large enough to be found.</summary>
    internal const int LargeText = 40;

    /// <summary>The pixels a round marker may reach past its point.</summary>
    internal const int MarkerReach = 8;

    /// <summary>The furthest a point is placed from the middle, in units.</summary>
    internal const int Span = 7;

    /// <summary>A quarter turn in degrees.</summary>
    internal const double QuarterTurn = 90;

    /// <summary>The number of tenths in one.</summary>
    internal const double Tenth = 10;

    /// <summary>Half the side of the area a pointer covers, in units.</summary>
    internal const double Near = 0.5;

    /// <summary>The color looked for.</summary>
    internal static readonly Color Ink = new(255, 0, 255);

    /// <summary>A second color.</summary>
    internal static readonly Color Other = new(0, 255, 0);

    /// <summary>A whole place inside the view.</summary>
    internal static readonly Gen<int> Place = Gen.Int[-Span, Span];

    /// <summary>A whole length from one to the span.</summary>
    internal static readonly Gen<int> Length = Gen.Int[1, Span];

    /// <summary>Gets the legend entries of an item.</summary>
    /// <param name="item">The item.</param>
    /// <returns>The entries.</returns>
    internal static LegendItem[] Listed(IPlottable item) => [.. item.LegendItems];

    /// <summary>Gets whether the ink spans a box given in units.</summary>
    /// <param name="ink">The box of the ink.</param>
    /// <param name="left">The left edge.</param>
    /// <param name="right">The right edge.</param>
    /// <param name="bottom">The bottom edge.</param>
    /// <param name="top">The top edge.</param>
    /// <param name="slack">The pixels each edge may be out by.</param>
    /// <returns>Whether every edge is where it should be.</returns>
    internal static bool Covers(Drawn<int, int, int, int, int> ink, double left, double right, double bottom, double top, int slack) =>
        ink.First > 0
        && Math.Abs(ink.Second - Column(left)) <= slack
        && Math.Abs(ink.Third - Column(right)) <= slack
        && Math.Abs(ink.Fourth - Row(top)) <= slack
        && Math.Abs(ink.Fifth - Row(bottom)) <= slack;

    /// <summary>Gets the pixel column of a place across.</summary>
    /// <param name="x">The place in units.</param>
    /// <returns>The column.</returns>
    internal static double Column(double x) => Picture.Margin + ((x + Picture.Reach) * Picture.Unit);

    /// <summary>Gets the pixel row of a place up.</summary>
    /// <param name="y">The place in units.</param>
    /// <returns>The row.</returns>
    internal static double Row(double y) => Picture.Margin + ((Picture.Reach - y) * Picture.Unit);
}
