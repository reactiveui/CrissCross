// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks contour levels and the lines over triangles and grids against plain models.</summary>
internal static class ContourCases
{
    /// <summary>The corners of a triangle.</summary>
    internal const int Corners = 3;

    /// <summary>The largest generated height or count.</summary>
    internal const int Most = 6;

    /// <summary>The error allowed where rounding builds up.</summary>
    internal const double Close = 1e-9;

    /// <summary>Generates a height near zero.</summary>
    internal static readonly Gen<int> Height = Gen.Int[-Corners, Corners];

    /// <summary>Backs <see cref="Ground"/>.</summary>
    private static readonly Coordinates[] _ground = [new(0, 0), new(4, 0), new(0, 2)];

    /// <summary>Gets the corners of the triangle, seen from above.</summary>
    internal static Coordinates[] Ground => [.. _ground];

    /// <summary>Gives the triangle its heights.</summary>
    /// <param name="heights">The height of each corner.</param>
    /// <returns>The corners.</returns>
    internal static Coordinates3d[] Lift(double[] heights) =>
        [new(Ground[0].X, Ground[0].Y, heights[0]), new(Ground[1].X, Ground[1].Y, heights[1]), new(Ground[2].X, Ground[2].Y, heights[2])];

    /// <summary>Gets the point a share of the way from one point to another.</summary>
    /// <param name="from">The start.</param>
    /// <param name="to">The end.</param>
    /// <param name="share">The share of the way.</param>
    /// <returns>The point.</returns>
    internal static Coordinates Between(Coordinates from, Coordinates to, double share) =>
        new(from.X + (share * (to.X - from.X)), from.Y + (share * (to.Y - from.Y)));

    /// <summary>Gets whether a point is among some points.</summary>
    /// <param name="points">The points.</param>
    /// <param name="wanted">The point.</param>
    /// <returns><see langword="true"/> when one is as close as rounding allows.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static bool Has(IReadOnlyList<Coordinates> points, Coordinates wanted) =>
        Array.Exists([.. points], point => Math.Abs(point.X - wanted.X) < Close && Math.Abs(point.Y - wanted.Y) < Close);

    /// <summary>Gets whether an action threw exactly one kind of error.</summary>
    /// <typeparam name="T">The kind of error.</typeparam>
    /// <param name="act">The action.</param>
    /// <returns><see langword="true"/> when it threw that kind.</returns>
    internal static bool Refused<T>(Action act)
        where T : Exception
    {
        try
        {
            act();
            return false;
        }
        catch (Exception error)
        {
            return error.GetType() == typeof(T);
        }
    }
}
