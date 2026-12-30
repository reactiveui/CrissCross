// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif
using ReactiveUI.SourceGenerators;

#if REACTIVE_SHIM
using static ReactiveUI.Binding.Reactive.ReactiveUIBindingExtensions;
#else
using static ReactiveUI.Binding.ReactiveUIBindingExtensions;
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

/// <summary>Creates the plot lines, axes and control menu of the chart.</summary>
public partial class LiveChartViewModel
{
    /// <summary>The maximum number of generic plot lines.</summary>
    private const int MaximumGenericPlotLineCount = 16;

    /// <summary>The line width used for scatter points.</summary>
    private const float ScatterPointLineWidth = 0.3F;

    /// <summary>Whether the X axis shows date and time values.</summary>
    [Reactive]
    private bool _isXAxisDateTime;

    /// <summary>The number of points to show when the point count is fixed. Changes are passed to the plot lines.</summary>
    [Reactive]
    private int _numberPointsPlotted;

    /// <summary>Whether plot lines show only a fixed number of points. Changes are passed to the plot lines.</summary>
    [Reactive]
    private bool _useFixedNumberOfPoints;

    /// <summary>Initializes and configures up to 16 plot lines in the chart using the provided data and UI creation
    /// logic, assigning each plot line to the appropriate Y-axis and setting up the X-axis as either date/time or
    /// numeric points.</summary>
    /// <typeparam name="T">The type of each data item.</typeparam>
    /// <param name="data">The data items, one for each plot line. Items after the sixteenth are ignored.</param>
    /// <param name="getYAxis">Returns the Y axis of an item as an <see cref="int"/> index or a stream of indexes. Any other result selects axis 0.</param>
    /// <param name="createPlotUI">Creates the signal, scatter, data logger, signal XY or streamer UI element for an item.</param>
    /// <param name="isXAxisDateTime">Whether the X-axis values are date/time values; <see langword="false"/> uses
    /// numeric points.</param>
    /// <exception cref="ArgumentNullException"><paramref name="data"/>, <paramref name="getYAxis"/> or <paramref name="createPlotUI"/> is
    /// <see langword="null"/>, or <paramref name="createPlotUI"/> returns an unsupported or missing UI element.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The Y axis index from <paramref name="getYAxis"/> is
    /// less than 0, or is not less than the number of Y axes.</exception>
    public void InitializeGenericPlotLines<T>(
        IEnumerable<T> data,
        Func<T, object>? getYAxis,
        Func<T, object> createPlotUI,
        bool isXAxisDateTime)
    {
        ValidateGenericPlotLineArguments(data, getYAxis, createPlotUI);
        ClearContent();
        ConfigureXAxis(isXAxisDateTime);
        HideAllYAxis();

        var plotLineCount = 0;
        foreach (var plotLine in data)
        {
            if (plotLineCount >= MaximumGenericPlotLineCount)
            {
                break;
            }

            AddGenericPlotLine(plotLine, getYAxis!, createPlotUI);
            plotLineCount++;
        }

        UpdateChartObjectsCollection();
    }

    /// <summary>Replaces the chart content with scatter plot lines on a date and time X axis. At most 16 lines are created.</summary>
    /// <param name="observables">One stream for each line, giving the series name, the values, the Y axis index and two lists whose
    /// names do not match their use: <c>Value</c> holds the X positions (the dates, as OLE Automation dates) and <c>DateTime</c> holds the Y values.</param>
    /// <exception cref="ArgumentNullException"><paramref name="observables"/> is <see langword="null"/>.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void InitializeScatterPlotLines(
        IEnumerable<IObservable<PlotSeriesPoints>> observables) =>
        InitializeGenericPlotLines(
            data: observables,
            getYAxis: static input => input.Select(static x => x.Axis),
            createPlotUI: obs => new ScatterUI(PlotView!, obs, SeriesSamples.SeriesColor(PlotLinesCollectionUI.Count)),
            isXAxisDateTime: true);

    /// <summary>Replaces the chart content with scatter plot lines on a numeric X axis. At most 16 lines are created.</summary>
    /// <param name="observables">One stream for each line, giving the series name, X values, Y values and Y axis index.</param>
    /// <exception cref="ArgumentNullException"><paramref name="observables"/> is <see langword="null"/>.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void InitializeLinesForScatterObservablesPoints(
        IEnumerable<IObservable<PlotSeriesPoints>> observables) =>
        InitializeGenericPlotLines(
            data: observables,
            getYAxis: static input => input.Select(static x => x.Axis),
            createPlotUI: obs => new ScatterUI(PlotView!, obs, SeriesSamples.SeriesColor(PlotLinesCollectionUI.Count)),
            isXAxisDateTime: false);

    /// <summary>Replaces the chart content with live signal plot lines on a date and time X axis. At most 16 lines are created.</summary>
    /// <param name="observables">One stream for each line, giving the series name, Y values (<c>Value</c>), X values (<c>DateTime</c>) and Y axis index.</param>
    /// <exception cref="ArgumentNullException"><paramref name="observables"/> is <see langword="null"/>.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void InitializeSignalPlotLines(
        IEnumerable<IObservable<PlotSeriesPoints>> observables) =>
        InitializeGenericPlotLines(
            data: observables,
            getYAxis: static input => input.Select(static x => x.Axis),
            createPlotUI: CreateSignalUI,
            isXAxisDateTime: true);

    /// <summary>Replaces the chart content with one fixed signal XY line on a date and time X axis.</summary>
    /// <param name="data">The series name, Y values (<c>Value</c>), X values (<c>DateTime</c>) and Y axis index.</param>
    /// <exception cref="ArgumentNullException">The Y values or X values in <paramref name="data"/> are <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The Y axis index is not a valid position in <see cref="YAxisList"/>.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void InitializeSignalPlotLines(
        PlotSeriesPoints data) =>
        InitializeGenericPlotLines(
            data: new[] { data },
            getYAxis: static input => input.Axis,
            createPlotUI: d => new SignalXY_UI(
                PlotView!,
                data,
                SeriesSamples.SeriesColor(PlotLinesCollectionUI.Count)),
            isXAxisDateTime: true);

    /// <summary>Replaces the chart content with data logger plot lines on a numeric X axis. At most 16 lines are created.</summary>
    /// <param name="observables">One stream for each line, giving the series name, values, Y axis index and the maximum number of points to keep.</param>
    /// <exception cref="ArgumentNullException"><paramref name="observables"/> is <see langword="null"/>.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void InitializeDataLoggerPlotLinesWithPoints(
        IEnumerable<IObservable<CappedSeriesValues>> observables) =>
        InitializeGenericPlotLines(
            data: observables,
            getYAxis: static input => input.Select(static x => x.Axis),
            createPlotUI: obs => new DataLoggerUI(
                plot: PlotView!,
                observable: obs,
                color: SeriesSamples.SeriesColor(PlotLinesCollectionUI.Count)),
            isXAxisDateTime: false);

    /// <summary>Replaces the chart content with one fixed signal XY line on a numeric X axis. The crosshair can follow the pointer.</summary>
    /// <param name="data">The series name, Y values (<c>Value</c>), X values (<c>DateTime</c>) and Y axis index.</param>
    /// <exception cref="ArgumentNullException">The Y values or X values in <paramref name="data"/> are <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The Y axis index is not a valid position in <see cref="YAxisList"/>.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void InitializeLinesForSignalPoints(
        PlotSeriesPoints data) =>
        InitializeGenericPlotLines(
            data: new[] { data },
            getYAxis: static input => input.Axis,
            createPlotUI: d => new SignalXY_UI(
                plot: PlotView!,
                data: d,
                color: SeriesSamples.SeriesColor(PlotLinesCollectionUI.Count),
                coordinatesObs: MouseCoordinatesObservable),
            isXAxisDateTime: false);

    /// <summary>Replaces the chart content with fixed signal XY lines on a numeric X axis. At most 16 lines are created.</summary>
    /// <param name="data">One item for each line, giving the series name, Y values (<c>Value</c>), X values (<c>DateTime</c>) and Y axis index.</param>
    /// <exception cref="ArgumentNullException"><paramref name="data"/>, or the Y or X values of an item, is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">A Y axis index is not a valid position in <see cref="YAxisList"/>.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void InitializeLinesForSignalPoints(
        IEnumerable<PlotSeriesPoints> data) =>
        InitializeGenericPlotLines(
            data: data,
            getYAxis: static input => input.Axis,
            createPlotUI: d => new SignalXY_UI(
                plot: PlotView!,
                data: d,
                color: SeriesSamples.SeriesColor(PlotLinesCollectionUI.Count),
                coordinatesObs: MouseCoordinatesObservable),
            isXAxisDateTime: false);

    /// <summary>Replaces the chart content with streamer plot lines on a numeric X axis. Each line holds <see cref="NumberPointsPlotted"/> points.</summary>
    /// <param name="observables">One stream for each line, giving the series name, Y values, X values and Y axis index. At most 16 lines are created.</param>
    /// <param name="fs">The sampling frequency. The streamer period is this value divided by <paramref name="sampleCount"/>.</param>
    /// <param name="sampleCount">The sample count. It must be greater than 0.</param>
    /// <exception cref="ArgumentNullException"><paramref name="observables"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="sampleCount"/> is 0.</exception>
    /// <exception cref="OverflowException"><see cref="NumberPointsPlotted"/> is negative.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void InitializeLinesForSignalObservablesPoints(
        IEnumerable<IObservable<PlotSeriesPoints>> observables,
        int fs,
        uint sampleCount) =>
        InitializeGenericPlotLines(
            data: observables,
            getYAxis: static input => input.Select(static x => x.Axis),
            createPlotUI: obs => new StreamerUI(
                plot: PlotView!,
                observable: obs,
                fs: fs,
                sampleCount: sampleCount,
                plottedPointCount: NumberPointsPlotted,
                color: SeriesSamples.SeriesColor(PlotLinesCollectionUI.Count)),
            isXAxisDateTime: false);

    /// <summary>Adds one fixed scatter line to the chart and shows its Y axis. Existing lines are kept.</summary>
    /// <param name="data">The series name, X values, Y values and Y axis index.</param>
    /// <exception cref="ArgumentNullException">The X or Y values in <paramref name="data"/> are <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The Y axis index is invalid, or the Y list is shorter than the X list.</exception>
    public void InitializeLinesForScatterPoints(PlotSeriesPoints data)
    {
        // The axis is checked first, so that a bad index leaves nothing on the plot.
        var verticalAxis = ChartAxes.ShowAxis(YAxisList, data.Axis);
        var newMyItem = new ScatterUI(
            PlotView!,
            data,
            SeriesSamples.SeriesColor(PlotLinesCollectionUI.Count));
        newMyItem.PlotLine!.Axes.YAxis = verticalAxis;
        newMyItem.PlotLine!.MarkerSize = 1F;
        newMyItem.PlotLine!.LineWidth = ScatterPointLineWidth;

        AddSeries(newMyItem);

        // UPDATE ChartObjects COLLECTION for external access
        UpdateChartObjectsCollection();
    }

    /// <summary>Replaces the control menu items. Items that are not given again are disposed.</summary>
    /// <param name="settings">The new menu items. If <see langword="null"/>, the menu is left unchanged.</param>
    public void InitializeControlMenu(IList<ChartObjects>? settings)
    {
        if (settings is null)
        {
            return;
        }

        ChartObjects[] next = [.. settings];
        ListChanges.Run(() => ReplaceControlMenu(next));
    }

    /// <summary>Validates generic plot line initialization arguments.</summary>
    /// <typeparam name="T">The data item type.</typeparam>
    /// <param name="data">The plot data.</param>
    /// <param name="getYAxis">The axis selector.</param>
    /// <param name="createPlotUI">The plot UI factory.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    private static void ValidateGenericPlotLineArguments<T>(
        IEnumerable<T> data,
        Func<T, object>? getYAxis,
        Func<T, object> createPlotUI)
    {
        ArgumentExceptionHelper.ThrowIfNull(data);
        ArgumentExceptionHelper.ThrowIfNull(getYAxis);
        ArgumentExceptionHelper.ThrowIfNull(createPlotUI);
    }

    /// <summary>Adds a series that starts with the chart's point window, so that setting the same window again is not needed.</summary>
    /// <param name="series">The series to add.</param>
    private void AddSeries(IPlottableUI series)
    {
        series.NumberPointsPlotted = NumberPointsPlotted;
        series.UseFixedNumberOfPoints = UseFixedNumberOfPoints;
        ListChanges.Run(() => PlotLinesCollectionUI.Add(series));
    }

    /// <summary>Creates a signal plot UI with the current point-window settings.</summary>
    /// <param name="observable">The signal data source.</param>
    /// <returns>The configured signal plot UI.</returns>
    private SignalUI CreateSignalUI(
        IObservable<PlotSeriesPoints> observable)
    {
        var fixedPoints = this.WhenAnyValue(static x => x.UseFixedNumberOfPoints);
        var numberPointsPlotted = this.WhenAnyValue(static x => x.NumberPointsPlotted);
        SignalUIOptions options = new() { FixedPoints = fixedPoints, NumberPointsPlotted = numberPointsPlotted };

        return new(
            PlotView!,
            observable: observable,
            coordinatesObs: MouseCoordinatesObservable,
            SeriesSamples.SeriesColor(PlotLinesCollectionUI.Count),
            options);
    }

    /// <summary>Sends the plot coordinates of the pointer to <see cref="MouseCoordinatesObservable"/>.</summary>
    /// <param name="pixel">The position of the pointer on the plot.</param>
    private void SendPointerPosition(Pixel pixel)
    {
        if (PointerPositions.Publish(PlotView!.Plot, pixel, XAxis1, FirstYAxis, MouseCoordinatesObservable) is { } failure)
        {
            LogMouseLocationError(failure);
        }
    }

    /// <summary>Performs initialization tasks related to mouse observables and refreshes the plot view model.</summary>
    private void Initializations2()
    {
        InitializeMouseObservable();
        PlotView!.Refresh();
    }
}
