// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks each shape is drawn at the size and place its numbers give, on a plot of ten pixels to the unit.</summary>
internal static class DrawnPlacementCases
{
    /// <summary>The pixels an edge may be out by.</summary>
    internal const int Rounding = 2;

    /// <summary>Two units.</summary>
    internal const int Two = 2;

    /// <summary>Three units.</summary>
    internal const int Three = 3;

    /// <summary>Four units.</summary>
    internal const int Four = 4;

    /// <summary>Six units.</summary>
    internal const int Six = 6;

    /// <summary>Eight units.</summary>
    internal const int Eight = 8;

    /// <summary>A quarter turn in degrees.</summary>
    internal const double QuarterTurn = 90;

    /// <summary>The color looked for.</summary>
    internal static readonly Color Ink = new(255, 0, 255);

    /// <summary>A second color.</summary>
    internal static readonly Color Other = new(0, 255, 0);

    /// <summary>Gets the pixel column of a place.</summary>
    /// <param name="x">The place, in units.</param>
    /// <returns>The column.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int Column(double x) => Picture.Margin + (int)Math.Round((x + Picture.Reach) * Picture.Unit);

    /// <summary>Gets the pixel row of a place.</summary>
    /// <param name="y">The place, in units.</param>
    /// <returns>The row.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int Row(double y) => Picture.Margin + (int)Math.Round((Picture.Reach - y) * Picture.Unit);

    /// <summary>Fills an ellipse with the color looked for, without an edge.</summary>
    /// <param name="ellipse">The ellipse.</param>
    internal static void Filled(Plottables.Ellipse ellipse)
    {
        ellipse.FillColor = Ink;
        ellipse.LineWidth = 0;
    }

    /// <summary>Checks the box round a color runs between two places across and two up.</summary>
    /// <param name="found">The box.</param>
    /// <param name="left">The left place.</param>
    /// <param name="right">The right place.</param>
    /// <param name="bottom">The bottom place.</param>
    /// <param name="top">The top place.</param>
    /// <returns>A task representing the asynchronous check.</returns>
    internal static async Task Covers(Drawn<int, int, int, int, int> found, int left, int right, int bottom, int top)
    {
        await Assert.That(found.First).IsGreaterThan(0);
        await Assert.That(Math.Abs(found.Second - Column(left))).IsLessThanOrEqualTo(Rounding);
        await Assert.That(Math.Abs(found.Third - Column(right))).IsLessThanOrEqualTo(Rounding);
        await Assert.That(Math.Abs(found.Fourth - Row(top))).IsLessThanOrEqualTo(Rounding);
        await Assert.That(Math.Abs(found.Fifth - Row(bottom))).IsLessThanOrEqualTo(Rounding);
    }

    /// <summary>A color map with one color for the upper half of values and another for the lower.</summary>
    /// <param name="upper">The color of the upper half.</param>
    /// <param name="lower">The color of the lower half.</param>
    internal sealed class Split(Color upper, Color lower) : IColormap
    {
        /// <inheritdoc/>
        public string Name => "split";

        /// <inheritdoc/>
        public Color GetColor(double position) => position > 1D / Two ? upper : lower;
    }
}
