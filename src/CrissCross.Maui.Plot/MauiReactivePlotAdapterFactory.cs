// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#else
namespace CrissCross.Maui.Plot;
#endif

/// <summary>Creates MAUI reactive plot adapters and gives each new series the next color from a fixed list.</summary>
/// <param name="chart">The live chart view model that shows the series.</param>
internal sealed partial class MauiReactivePlotAdapterFactory(LiveChartViewModel chart) : IReactivePlotAdapterFactory
{
    /// <summary>Creates an adapter that draws one series on the chart, using the next default color.</summary>
    /// <param name="key">The key that identifies the series.</param>
    /// <param name="plotType">The way the series is drawn.</param>
    /// <returns>The new adapter. Dispose it to remove the series from the chart.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="plotType"/> is not a supported plot type.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public IReactivePlotAdapter Create(PlotSeriesKey key, PlotType plotType) =>
        new MauiReactivePlotAdapter(chart, key, plotType, TakeColor());
}
