// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Generates the data plottables are made from, and compares limits with the box round it.</summary>
internal static class PlottableData
{
    /// <summary>The furthest a number is from nought.</summary>
    private const int Reach = 50;

    /// <summary>Half of a width.</summary>
    private const double Half = 0.5;

    /// <summary>Gets two corners in either order.</summary>
    internal static Gen<Corners> TwoPoints => Gen.Select(Number, Number, Number, Number, static (x1, y1, x2, y2) => new Corners(x1, y1, x2, y2));

    /// <summary>Gets up to eight points.</summary>
    internal static Gen<Coordinates[]> Points => Gen.Select(Number, Number, static (x, y) => new Coordinates(x, y)).Array[1, 8];

    /// <summary>Gets a whole number.</summary>
    private static Gen<double> Number => Gen.Int[-Reach, Reach].Select(static value => (double)value);

    /// <summary>Checks limits have the sides given, where no number marks a side that asks for nothing.</summary>
    /// <param name="limits">The limits.</param>
    /// <param name="left">The left side.</param>
    /// <param name="right">The right side.</param>
    /// <param name="bottom">The bottom side.</param>
    /// <param name="top">The top side.</param>
    /// <returns>Whether they do.</returns>
    internal static bool Are(in AxisLimits limits, double left, double right, double bottom, double top) =>
        limits.Left.CompareTo(left) == 0 && limits.Right.CompareTo(right) == 0
        && limits.Bottom.CompareTo(bottom) == 0 && limits.Top.CompareTo(top) == 0;

    /// <summary>Checks limits are the smallest box round some points.</summary>
    /// <param name="limits">The limits.</param>
    /// <param name="points">The points.</param>
    /// <returns>Whether they are.</returns>
    internal static bool Bound(in AxisLimits limits, Coordinates[] points)
    {
        var left = double.PositiveInfinity;
        var right = double.NegativeInfinity;
        var bottom = double.PositiveInfinity;
        var top = double.NegativeInfinity;
        foreach (var point in points)
        {
            left = Math.Min(left, point.X);
            right = Math.Max(right, point.X);
            bottom = Math.Min(bottom, point.Y);
            top = Math.Max(top, point.Y);
        }

        return Are(limits, left, right, bottom, top);
    }

    /// <summary>Places each point's height at its position in the list.</summary>
    /// <param name="points">The points.</param>
    /// <returns>The heights against their positions.</returns>
    internal static Coordinates[] ByPosition(Coordinates[] points)
    {
        var placed = new Coordinates[points.Length];
        for (var index = 0; index < points.Length; index++)
        {
            placed[index] = new(index, points[index].Y);
        }

        return placed;
    }

    /// <summary>Gets the corners of the bars that stand on nought, one at each point.</summary>
    /// <param name="points">The middle of the top of each bar.</param>
    /// <param name="width">The width of every bar.</param>
    /// <returns>The lower left and upper right corner of each bar.</returns>
    internal static Coordinates[] BarCorners(Coordinates[] points, double width)
    {
        var half = width * Half;
        var corners = new Coordinates[points.Length + points.Length];
        for (var index = 0; index < points.Length; index++)
        {
            corners[index] = new(points[index].X - half, 0);
            corners[points.Length + index] = new(points[index].X + half, points[index].Y);
        }

        return corners;
    }

    /// <summary>Stretches each point to twice its distance from nought and then moves it by one.</summary>
    /// <param name="points">The points.</param>
    /// <returns>The moved points.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Coordinates[] DoubledAndMoved(Coordinates[] points) =>
        Array.ConvertAll(points, static point => new Coordinates(point.X + point.X + 1, point.Y + point.Y + 1));

    /// <summary>Two corners in either order.</summary>
    /// <param name="X1">The first position across.</param>
    /// <param name="Y1">The first position up.</param>
    /// <param name="X2">The second position across.</param>
    /// <param name="Y2">The second position up.</param>
    internal readonly record struct Corners(double X1, double Y1, double X2, double Y2)
    {
        /// <summary>Gets the lesser position across.</summary>
        internal double Left => Math.Min(X1, X2);

        /// <summary>Gets the greater position across.</summary>
        internal double Right => Math.Max(X1, X2);

        /// <summary>Gets the lesser position up.</summary>
        internal double Bottom => Math.Min(Y1, Y2);

        /// <summary>Gets the greater position up.</summary>
        internal double Top => Math.Max(Y1, Y2);
    }
}
