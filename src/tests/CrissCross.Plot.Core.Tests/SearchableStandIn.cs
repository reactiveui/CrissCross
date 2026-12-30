// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace CrissCross.Plot.Core.Tests;

/// <summary>A signal source with its own search, which answers with the length of the searching method's name.</summary>
internal sealed class SearchableStandIn : ISearchableSource
{
    /// <summary>The source every other member is passed to.</summary>
    private readonly SourceStandIn _source = new();

    /// <inheritdoc/>
    public double Period { get => _source.Period; set => _source.Period = value; }

    /// <inheritdoc/>
    public double XOffset { get => _source.XOffset; set => _source.XOffset = value; }

    /// <inheritdoc/>
    public double YOffset { get => _source.YOffset; set => _source.YOffset = value; }

    /// <inheritdoc/>
    public double YScale { get => _source.YScale; set => _source.YScale = value; }

    /// <inheritdoc/>
    public int MaximumIndex { get => _source.MaximumIndex; set => _source.MaximumIndex = value; }

    /// <inheritdoc/>
    public int MinimumIndex { get => _source.MinimumIndex; set => _source.MinimumIndex = value; }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public PixelColumn GetPixelColumn(IAxes axes, int pixelIndex) => _source.GetPixelColumn(axes, pixelIndex);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int GetIndex(double x, bool visibleDataOnly) => _source.GetIndex(x, visibleDataOnly);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public double GetX(int index) => _source.GetX(index);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public double GetY(int index) => _source.GetY(index);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IReadOnlyList<double> GetYs() => _source.GetYs();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerable<double> GetYs(int index1, int index2) => _source.GetYs(index1, index2);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public CoordinateRange GetLimitsX() => _source.GetLimitsX();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public CoordinateRange GetLimitsY() => _source.GetLimitsY();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public AxisLimits GetLimits() => _source.GetLimits();

    /// <inheritdoc/>
    public DataPoint GetNearest(Coordinates mouseLocation, RenderDetails renderInfo, float maxDistance) =>
        new(0, 0, nameof(GetNearest).Length);

    /// <inheritdoc/>
    public DataPoint GetNearestX(Coordinates mouseLocation, RenderDetails renderInfo, float maxDistance) =>
        new(0, 0, nameof(GetNearestX).Length);
}
