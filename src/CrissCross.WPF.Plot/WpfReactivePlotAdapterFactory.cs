// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>Creates WPF reactive plot adapters with rotating series colors.</summary>
/// <param name="chart">The owning live chart view model.</param>
internal sealed partial class WpfReactivePlotAdapterFactory(LiveChartViewModel chart) : IReactivePlotAdapterFactory
{
    /// <summary>Creates an adapter for one series and gives it the next color in the palette.</summary>
    /// <param name="key">The identity of the series.</param>
    /// <param name="plotType">The kind of plot to draw.</param>
    /// <returns>The new adapter. The caller disposes it to remove the series.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="plotType"/> is not a supported plot type.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public IReactivePlotAdapter Create(PlotSeriesKey key, PlotType plotType) =>
        new WpfReactivePlotAdapter(chart, key, plotType, TakeColor());
}
