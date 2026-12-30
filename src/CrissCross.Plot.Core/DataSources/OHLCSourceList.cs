// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.DataSources;

/// <summary>Provides OHLC data from a list.</summary>
/// <param name="prices">The list of OHLC values.</param>
[System.Diagnostics.DebuggerDisplay("OHLCSourceList: {Count}")]
public class OHLCSourceList(List<OHLC> prices) : IOHLCSource
{
    /// <summary>The list of OHLC values used by this data source.</summary>
    private readonly List<OHLC> _prices = prices;

    /// <inheritdoc/>
    public virtual int Count => _prices.Count;

    /// <summary>Gets the OHLC values in this source.</summary>
    /// <returns>The underlying list of OHLC values.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public virtual IReadOnlyList<OHLC> GetOHLCs() => _prices;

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
