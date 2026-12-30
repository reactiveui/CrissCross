// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks scatter plots over sources that only list points, and joining points in steps.</summary>
internal static class ScatterSourceCases
{
    /// <summary>The largest number tried.</summary>
    internal const int Maximum = 10;

    /// <summary>The width and height of each drawing.</summary>
    internal const int Size = 300;

    /// <summary>A source that only lists its points.</summary>
    /// <param name="points">The points.</param>
    internal sealed class PointList(Coordinates[] points) : IScatterSource
    {
        /// <inheritdoc/>
        public int MinRenderIndex { get; set; }

        /// <inheritdoc/>
        public int MaxRenderIndex { get; set; } = int.MaxValue;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IReadOnlyList<Coordinates> GetScatterPoints() => points;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public DataPoint GetNearest(Coordinates location, RenderDetails renderInfo, float maxDistance = 15) => DataPoint.None;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public DataPoint GetNearestX(Coordinates location, RenderDetails renderInfo, float maxDistance = 15) => DataPoint.None;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public CoordinateRange GetLimitsX() => GetLimits().HorizontalRange;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public CoordinateRange GetLimitsY() => GetLimits().VerticalRange;

        /// <inheritdoc/>
        public AxisLimits GetLimits() => points.Length == 0 ? AxisLimits.NoLimits : new(points);
    }
}
