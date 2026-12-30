// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.DataSources;

/// <summary>A base for an OHLC data source of your own: supply the values and it reads their limits.</summary>
[System.Diagnostics.DebuggerDisplay("OHLCSourceBase: {Count}")]
public abstract class OHLCSourceBase : IOHLCSource
{
    /// <inheritdoc/>
    public abstract int Count { get; }

    /// <inheritdoc/>
    public abstract IReadOnlyList<OHLC> GetOHLCs();

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public AxisLimits GetLimits() => OHLCSources.GetLimits(GetOHLCs());

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public CoordinateRange GetLimitsX() => OHLCSources.GetLimitsX(GetOHLCs());

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public CoordinateRange GetLimitsY() => OHLCSources.GetLimitsY(GetOHLCs());

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public CoordinateRange GetPriceRange(int index1, int index2) => OHLCSources.GetPriceRange(GetOHLCs(), index1, index2);
}
