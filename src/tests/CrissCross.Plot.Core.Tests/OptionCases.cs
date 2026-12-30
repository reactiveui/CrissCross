// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks that optional settings are followed both when given and when left out.</summary>
internal static class OptionCases
{
    /// <summary>The side of a drawing.</summary>
    internal const int Side = 200;

    /// <summary>The largest generated number.</summary>
    internal const int Most = 30;

    /// <summary>The contours drawn when no number is given.</summary>
    internal const int UsualContours = 10;

    /// <summary>The largest rounding error allowed.</summary>
    internal const double Tolerance = 1e-4;

    /// <summary>A scatter source that offers its points and nothing more.</summary>
    /// <param name="points">The points.</param>
    internal sealed class PointsOnly(Coordinates[] points) : IScatterSource
    {
        /// <summary>Gets or sets the first index drawn.</summary>
        public int MinRenderIndex { get; set; }

        /// <summary>Gets or sets the last index drawn.</summary>
        public int MaxRenderIndex { get; set; } = int.MaxValue;

        /// <summary>Gets the points.</summary>
        /// <returns>The points.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IReadOnlyList<Coordinates> GetScatterPoints() => points;

        /// <summary>Gets the limits of the points.</summary>
        /// <returns>The limits.</returns>
        public AxisLimits GetLimits() => new(points[0].X, points[^1].X, points[0].Y, points[^1].Y);

        /// <summary>Gets the horizontal limits.</summary>
        /// <returns>The limits.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public CoordinateRange GetLimitsX() => GetLimits().XRange;

        /// <summary>Gets the vertical limits.</summary>
        /// <returns>The limits.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public CoordinateRange GetLimitsY() => GetLimits().YRange;

        /// <summary>Gets the first point, whatever is asked.</summary>
        /// <param name="location">The place.</param>
        /// <param name="renderInfo">The drawing.</param>
        /// <param name="maxDistance">The reach.</param>
        /// <returns>The point.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public DataPoint GetNearest(Coordinates location, RenderDetails renderInfo, float maxDistance) => new(points[0], 0);

        /// <summary>Gets the first point across, whatever is asked.</summary>
        /// <param name="location">The place.</param>
        /// <param name="renderInfo">The drawing.</param>
        /// <param name="maxDistance">The reach.</param>
        /// <returns>The point.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public DataPoint GetNearestX(Coordinates location, RenderDetails renderInfo, float maxDistance) => GetNearest(location, renderInfo, maxDistance);
    }
}
