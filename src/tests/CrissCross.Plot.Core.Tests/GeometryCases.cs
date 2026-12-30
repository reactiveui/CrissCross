// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks lines, rectangles and limits follow the rules of plane geometry.</summary>
internal static class GeometryCases
{
    /// <summary>The largest position.</summary>
    internal const int Maximum = 50;

    /// <summary>The largest rounding error allowed.</summary>
    internal const double Tolerance = 1e-2;

    /// <summary>Halves a length.</summary>
    internal const float Half = 0.5F;

    /// <summary>The slope of a steep line.</summary>
    internal const int Steep = 4;

    /// <summary>Makes positions.</summary>
    internal static readonly Gen<int> Positions = Gen.Int[-Maximum, Maximum];

    /// <summary>Makes four positions.</summary>
    internal static readonly Gen<Drawn<int, int, int, int>> Fours = Gen.Select(Positions, Positions, Positions, Positions, Drawn.Of);

    /// <summary>Finds the smallest and largest numbers that are not missing.</summary>
    /// <param name="values">The numbers.</param>
    /// <returns>The smallest and largest, or NaN when every number is missing.</returns>
    internal static Drawn<double, double> Extremes(double[] values)
    {
        var real = Array.FindAll(values, static value => !double.IsNaN(value));
        if (real.Length == 0)
        {
            return new(double.NaN, double.NaN);
        }

        Array.Sort(real);
        return new(real[0], real[^1]);
    }

    /// <summary>Checks a point is on the endless line through two points, using the area of the triangle they make.</summary>
    /// <param name="line">The line.</param>
    /// <param name="x">The horizontal position.</param>
    /// <param name="y">The vertical position.</param>
    /// <returns>Whether the point is on the line.</returns>
    internal static bool IsOnLine(in CoordinateLine line, double x, double y) =>
        Math.Abs((line.XSpan * (y - line.Y1)) - (line.YSpan * (x - line.X1))) <= Tolerance * (1 + Math.Abs(x) + Math.Abs(y));

    /// <summary>Checks two numbers are the same, allowing for rounding.</summary>
    /// <param name="actual">The first number.</param>
    /// <param name="expected">The second number.</param>
    /// <returns>Whether they are the same.</returns>
    internal static bool IsNear(double actual, double expected) => Math.Abs(actual - expected) <= Tolerance;

    /// <summary>Checks two pixels are the same, allowing for rounding.</summary>
    /// <param name="actual">The first pixel.</param>
    /// <param name="expected">The second pixel.</param>
    /// <returns>Whether they are the same.</returns>
    internal static bool IsSamePixel(Pixel actual, Pixel expected) => IsNear(actual.X, expected.X) && IsNear(actual.Y, expected.Y);
}
