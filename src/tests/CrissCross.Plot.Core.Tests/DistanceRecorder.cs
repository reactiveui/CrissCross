// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.Core.Tests;

/// <summary>A source that records the distance it was searched with.</summary>
internal sealed class DistanceRecorder : IScatterSource, ISignalXYSource, IVectorFieldSource
{
    /// <summary>Gets the distance of the last search.</summary>
    public float Distance { get; private set; }

    /// <inheritdoc/>
    public int MinRenderIndex { get; set; }

    /// <inheritdoc/>
    public int MaxRenderIndex { get; set; }

    /// <inheritdoc/>
    public int Count => 0;

    /// <inheritdoc/>
    public double XOffset { get; set; }

    /// <inheritdoc/>
    public double YOffset { get; set; }

    /// <inheritdoc/>
    public double YScale { get; set; }

    /// <inheritdoc/>
    public double XScale { get; set; }

    /// <inheritdoc/>
    public int MinimumIndex { get; set; }

    /// <inheritdoc/>
    public int MaximumIndex { get; set; }

    /// <inheritdoc/>
    public bool Rotated { get; set; }

    /// <inheritdoc/>
    public DataPoint GetNearest(Coordinates location, RenderDetails renderInfo, float maxDistance)
    {
        Distance = maxDistance;
        return DataPoint.None;
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public DataPoint GetNearestX(Coordinates location, RenderDetails renderInfo, float maxDistance) => GetNearest(location, renderInfo, maxDistance);

    /// <inheritdoc/>
    public IReadOnlyList<Coordinates> GetScatterPoints() => [];

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IReadOnlyList<RootedCoordinateVector> GetRootedVectors() => new List<RootedCoordinateVector>(MaxRenderIndex);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public CoordinateRange GetLimitsX() => CoordinateRange.NotSet;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public CoordinateRange GetLimitsY() => CoordinateRange.NotSet;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public AxisLimits GetLimits() => AxisLimits.NoLimits;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public AxisLimits GetAxisLimits() => AxisLimits.NoLimits;

    /// <inheritdoc/>
    public IReadOnlyList<Pixel> GetPixelsToDraw(RenderPack rp, IAxes axes, ConnectStyle connectStyle) => [];
}
