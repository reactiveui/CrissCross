// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.Plot;
#else
namespace CrissCross.WinUI.Plot;
#endif

/// <summary>Makes the adapters that draw reactive plot sources on a WinUI chart.</summary>
/// <param name="chart">The chart the adapters draw on.</param>
internal sealed partial class WinUiReactivePlotAdapterFactory(LiveChartViewModel chart) : IReactivePlotAdapterFactory
{
    /// <summary>Makes the adapter for one series.</summary>
    /// <param name="key">The identity and axis of the series.</param>
    /// <param name="plotType">The kind of plot item to draw it with.</param>
    /// <returns>The adapter.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public IReactivePlotAdapter Create(PlotSeriesKey key, PlotType plotType) =>
        new WinUiReactivePlotAdapter(chart, key, plotType, TakeColor());
}
