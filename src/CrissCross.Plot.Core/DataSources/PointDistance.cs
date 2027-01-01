// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.DataSources;

/// <summary>Measures how far held points are from a place, in pixels.</summary>
/// <param name="At">The place, in plot positions.</param>
/// <param name="PixelsX">The pixels in one unit across.</param>
/// <param name="PixelsY">The pixels in one unit up.</param>
/// <param name="Scale">How held values are turned into plot positions.</param>
internal readonly record struct PointDistance(Coordinates At, double PixelsX, double PixelsY, PointScale Scale)
{
    /// <summary>Gets the square of the distance to a point.</summary>
    /// <param name="x">The held X value.</param>
    /// <param name="y">The held Y value.</param>
    /// <returns>The squared distance, or NaN when a value is.</returns>
    internal double SquaredTo(double x, double y)
    {
        var across = (((x * Scale.ScaleX) + Scale.OffsetX) - At.X) * PixelsX;
        var up = (((y * Scale.ScaleY) + Scale.OffsetY) - At.Y) * PixelsY;
        return (across * across) + (up * up);
    }
}
