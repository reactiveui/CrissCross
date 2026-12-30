// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using ReactiveList.Reactive.Collections;
#else
using ReactiveList.Collections;
#endif

#if PLOT_MAUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#elif PLOT_MAUI
namespace CrissCross.Maui.Plot;
#elif PLOT_AVALONIA && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#elif PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot;
#elif PLOT_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.Plot;
#elif PLOT_WINUI
namespace CrissCross.WinUI.Plot;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>The data that can be assigned to a live chart, and how each kind is shown.</summary>
public partial class LiveChart
{
    /// <summary>The number of points that a chart, and a data logger series it makes itself, shows unless it is told otherwise.</summary>
    private const int DefaultPointsPlotted = 600;

    /// <summary>Finds the action that gives live data to the chart for the chosen plot type.</summary>
    /// <param name="source">The data record to give to the chart.</param>
    /// <param name="type">The plot type that the data is for.</param>
    /// <returns>The action that applies the data, or <see langword="null"/> when the source does not match the plot type.</returns>
    private Action? ResolveLiveChartDataAssignment(object source, UserPlotType type) =>
        source switch
        {
            SignalEnumObsTicks data when type == UserPlotType.SignalEnumObsTicks => () => ChangeSignalObserver(data),
            DataLoggerEnumObsPoints data when type == UserPlotType.DataLoggerEnumObsPoints => () => ChangeDataLoggerObserver(data),
            SignalXYTimestamp data when type == UserPlotType.SignalXYTimestamp => () => ChangeSignalData(data),
            SignalXYPoints data when type == UserPlotType.SignalXYPoints => () => ChangeSignalDataWithPoints(data),
            SignalXYEnumPoints data when type == UserPlotType.SignalXYEnumPoints => () => ChangeSignalsDataWithPoints(data),
            StreamerEnumObsPoints data when type == UserPlotType.StreamerEnumObsPoints => () => ChangeSignalDataObserverWithPoints(data),
            ScatterEnumObsPoints data when type == UserPlotType.ScatterEnumObsPoints => () => ChangeScatterObserver(data),
            ScatterPoints data when type == UserPlotType.ScatterPoints => () => ChangeScatterDataWithPoints(data),
            _ => null,
        };

    /// <summary>Wraps observable XY signal series, each with a name and a Y-axis index, for the <see cref="UserPlotType.SignalEnumObsTicks"/> plot type.</summary>
    /// <param name="Data">The streams to plot. Each update holds an optional name, optional Y values, X values and an axis index.</param>
    [System.Diagnostics.DebuggerDisplay("SignalEnumObsTicks: {ToString(),nq}")]
    public sealed record SignalEnumObsTicks(
        IEnumerable<IObservable<PlotSeriesPoints>> Data);

    /// <summary>Wraps named observable data streams, with axes and limits on the points kept, for the <see cref="UserPlotType.DataLoggerEnumObsPoints"/> plot type.</summary>
    /// <param name="Data">The streams to plot. Each update holds an optional name, optional values, an axis index and the maximum number of points to keep.</param>
    [System.Diagnostics.DebuggerDisplay("DataLoggerEnumObsPoints: {ToString(),nq}")]
    public sealed record DataLoggerEnumObsPoints(
        IEnumerable<IObservable<CappedSeriesValues>> Data);

    /// <summary>Wraps one signal with its values, timestamps and Y-axis index, for the <see cref="UserPlotType.SignalXYTimestamp"/> plot type.</summary>
    /// <param name="Data">The optional name, optional signal values, timestamps and the axis index.</param>
    [System.Diagnostics.DebuggerDisplay("SignalXYTimestamp: {ToString(),nq}")]
    public sealed record SignalXYTimestamp(PlotSeriesPoints Data);

    /// <summary>Wraps one XY signal with an optional name and a Y-axis index, for the <see cref="UserPlotType.SignalXYPoints"/> plot type.</summary>
    /// <param name="Data">The optional name, optional Y values, X values and the axis index.</param>
    [System.Diagnostics.DebuggerDisplay("SignalXYPoints: {ToString(),nq}")]
    public sealed record SignalXYPoints(PlotSeriesPoints Data);

    /// <summary>Wraps several named XY point series, each with a Y-axis index, for the <see cref="UserPlotType.SignalXYEnumPoints"/> plot type.</summary>
    /// <param name="Data">The series to plot. Each holds an optional name, optional Y values, X values and an axis index.</param>
    [System.Diagnostics.DebuggerDisplay("SignalXYEnumPoints: {ToString(),nq}")]
    public sealed record SignalXYEnumPoints(
        IEnumerable<PlotSeriesPoints> Data);

    /// <summary>Wraps named observable point streams for the <see cref="UserPlotType.StreamerEnumObsPoints"/> plot type.</summary>
    /// <param name="Data">The streams to plot. Each update holds an optional name, optional Y values, X values and an axis index.</param>
    [System.Diagnostics.DebuggerDisplay("StreamerEnumObsPoints: {ToString(),nq}")]
    public sealed record StreamerEnumObsPoints(
        IEnumerable<IObservable<PlotSeriesPoints>> Data);

    /// <summary>Wraps named observable scatter point streams, each with a Y-axis index, for the <see cref="UserPlotType.ScatterEnumObsPoints"/> plot type.</summary>
    /// <param name="Data">The streams to plot. Each update holds an optional name, optional X values, Y values and an axis index.</param>
    [System.Diagnostics.DebuggerDisplay("ScatterEnumObsPoints: {ToString(),nq}")]
    public sealed record ScatterEnumObsPoints(
        IEnumerable<IObservable<PlotSeriesPoints>> Data);

    /// <summary>Wraps one named set of scatter points with its Y-axis index, for the <see cref="UserPlotType.ScatterPoints"/> plot type.</summary>
    /// <param name="Data">The optional name, X coordinates, Y coordinates and the axis index.</param>
    [System.Diagnostics.DebuggerDisplay("ScatterPoints: {ToString(),nq}")]
    public sealed record ScatterPoints(PlotSeriesPoints Data);
}
