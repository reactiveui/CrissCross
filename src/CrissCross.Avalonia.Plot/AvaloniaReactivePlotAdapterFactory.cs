// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#else
namespace CrissCross.Avalonia.Plot;
#endif

/// <summary>Creates Avalonia reactive plot adapters with rotating series colors.</summary>
/// <param name="chart">The owning live chart view model.</param>
internal sealed partial class AvaloniaReactivePlotAdapterFactory(LiveChartViewModel chart) : IReactivePlotAdapterFactory
{
    /// <summary>Creates an adapter for one series and gives it the next color in the palette. The palette repeats after eight series.</summary>
    /// <param name="key">The key that identifies the series.</param>
    /// <param name="plotType">The kind of plot used to draw the series.</param>
    /// <returns>A new adapter that is already attached to the chart.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="plotType"/> is not a supported plot type.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public IReactivePlotAdapter Create(PlotSeriesKey key, PlotType plotType) =>
        new AvaloniaReactivePlotAdapter(chart, key, plotType, TakeColor());
}
