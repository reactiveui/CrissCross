// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace CrissCross.Plot.Core.Tests;

/// <summary>A signal source with no search of its own.</summary>
internal sealed class SourceStandIn : ISignalSource
{
    /// <inheritdoc/>
    public double Period { get; set; }

    /// <inheritdoc/>
    public double XOffset { get; set; }

    /// <inheritdoc/>
    public double YOffset { get; set; }

    /// <inheritdoc/>
    public double YScale { get; set; }

    /// <inheritdoc/>
    public int MaximumIndex { get; set; }

    /// <inheritdoc/>
    public int MinimumIndex { get; set; }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public PixelColumn GetPixelColumn(IAxes axes, int pixelIndex) => default;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int GetIndex(double x, bool visibleDataOnly) => 0;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public double GetX(int index) => 0;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public double GetY(int index) => 0;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IReadOnlyList<double> GetYs() => [];

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerable<double> GetYs(int index1, int index2) => [];

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public CoordinateRange GetLimitsX() => CoordinateRange.NotSet;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public CoordinateRange GetLimitsY() => CoordinateRange.NotSet;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public AxisLimits GetLimits() => AxisLimits.NoLimits;
}
