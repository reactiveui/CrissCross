// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks triangulations of scattered points and the contour edges built on grids.</summary>
internal static class TriangulationCases
{
    /// <summary>The distance between grid points.</summary>
    internal const int Step = 10;

    /// <summary>The number of points along each side of the grid.</summary>
    internal const int Side = 4;

    /// <summary>The number of points in the grid.</summary>
    internal const int Count = Side * Side;

    /// <summary>The furthest a point is moved from its place.</summary>
    internal const int Jitter = 3;

    /// <summary>The number of corners of a triangle.</summary>
    internal const int Corners = 3;

    /// <summary>The largest height.</summary>
    internal const int Highest = 50;

    /// <summary>The largest rounding error allowed.</summary>
    internal const double Tolerance = 1e-6;

    /// <summary>Makes points near the places of a grid, so that no three lie on a line.</summary>
    internal static readonly Gen<Coordinates3d[]> Points = Gen.Select(Gen.Int[0, Jitter * Highest], Gen.Int[0, Jitter * Highest], Gen.Int[0, Highest], Drawn.Of).Array[Count]
        .Select(static moves =>
        {
            var points = new Coordinates3d[Count];
            for (var index = 0; index < Count; index++)
            {
                var (across, up, height) = moves[index];
                points[index] = new(((index % Side) * Step) + (across / (double)Highest), ((index / Side) * Step) + (up / (double)Highest), height);
            }

            return points;
        });

    /// <summary>Counts items.</summary>
    /// <typeparam name="T">The kind of item.</typeparam>
    /// <param name="items">The items.</param>
    /// <returns>The number.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int CountOf<T>(IEnumerable<T> items) => new List<T>(items).Count;

    /// <summary>Gets the flat distance between two points.</summary>
    /// <param name="first">One point.</param>
    /// <param name="second">The other.</param>
    /// <returns>The distance.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static double Distance(Coordinates3d first, Coordinates3d second) =>
        Math.Sqrt(((first.X - second.X) * (first.X - second.X)) + ((first.Y - second.Y) * (first.Y - second.Y)));

    /// <summary>Checks two numbers are the same.</summary>
    /// <param name="actual">The number found.</param>
    /// <param name="expected">The number wanted.</param>
    /// <returns>Whether they are.</returns>
    internal static bool Near(double actual, double expected) => Math.Abs(actual - expected) < Tolerance;

    /// <summary>Checks two lengths are the same for their size. Three points almost on one line have a circle far too large for a fixed error.</summary>
    /// <param name="actual">The length found.</param>
    /// <param name="expected">The length wanted.</param>
    /// <returns>Whether they are.</returns>
    internal static bool NearForItsSize(double actual, double expected) => Math.Abs(actual - expected) < Tolerance * Math.Max(1, Math.Abs(expected));
}
