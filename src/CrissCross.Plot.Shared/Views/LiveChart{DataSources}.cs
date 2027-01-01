// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !PLOT_MAUI
#if !REACTIVE_SHIM
using ReactiveUI;
#endif

#if REACTIVE_SHIM
using static ReactiveUI.Binding.Reactive.ReactiveUIBindingExtensions;
#else
using static ReactiveUI.Binding.ReactiveUIBindingExtensions;
#endif

#if PLOT_AVALONIA && REACTIVELIST_REACTIVE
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

/// <summary>Replaces the chart data when the data source properties change.</summary>
public partial class LiveChart
{
    /// <summary>Updates crosshair visibility for every given plot line.</summary>
    /// <param name="lines">The plot lines.</param>
    /// <param name="isVisible">A value indicating whether crosshairs are visible.</param>
    internal static void ApplyCrosshairVisibility(IEnumerable<IPlottableUI> lines, bool isVisible)
    {
        foreach (var plotLine in lines)
        {
            plotLine.ChartSettings.IsCrossHairVisible = isVisible;
        }
    }

    /// <summary>Copies reactive plot sources to a stable array for rebinding.</summary>
    /// <param name="sources">The sources to copy.</param>
    /// <returns>A snapshot of the supplied sources.</returns>
    private static IReactivePlotSource[] CopyReactivePlotSources(IEnumerable<IReactivePlotSource> sources) => [.. sources];

    /// <summary>Makes a list of one series. An array has a concrete type, which the WinUI build needs to stay trim and AOT clean.</summary>
    /// <param name="series">The series.</param>
    /// <returns>The list.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static PlotSeriesPoints[] OneSeries(in PlotSeriesPoints series) => [series];

    /// <summary>Disconnects the current reactive plot sources, clears the chart and connects the new sources.</summary>
    /// <param name="sources">The new sources. If <see langword="null"/>, or if there is no view model, the old connection is only removed.</param>
    private void ChangeReactivePlotSources(IEnumerable<IReactivePlotSource>? sources)
    {
        DisposeReactivePlotConnection();
        if (ViewModel is null || sources is null)
        {
            return;
        }

        PrepareForSeries();
        ViewModel.ClearContent();
        var sourceArray = sources as IReactivePlotSource[] ?? CopyReactivePlotSources(sources);
        ChartPointerRules.ConfigureXAxis(ViewModel, sourceArray);
        ViewModel.HideAllYAxis();
        var options = ReactivePlotBindingOptions.Default with
        {
            UiScheduler = RxSchedulers.MainThreadScheduler,
            MaxAxisCount = Math.Max(1, ViewModel.YAxisList.Count),
            BatchWindow = _state.BatchWindowMilliseconds > 0 ? TimeSpan.FromMilliseconds(_state.BatchWindowMilliseconds) : null,
            MaxBatchSize = _state.MaximumBatchSize,
            OverflowStrategy = _state.OverflowStrategy,
            ErrorMode = _state.ErrorMode,
        };
        var nextReactivePlotConnection = new ReactivePlotBinder().Bind(
            ViewModel,
            sourceArray,
            options);
        _state = _state with { ReactivePlotConnection = nextReactivePlotConnection };
        ViewModel.InitializeAxisLines();
    }

    /// <summary>Closes the settings popup, disposes the reactive plot connection and removes the crosshair subscription.</summary>
    private void DisposeReactivePlotConnection()
    {
        if (_state.SettingsPopup is not null)
        {
            _state.SettingsPopup.IsOpen = false;
        }

        _state.ReactivePlotConnection?.Dispose();
        _state = _state with { ReactivePlotConnection = null };
        DisposeCrosshairSubscription();
    }

    /// <summary>Disposes the crosshair visibility subscription.</summary>
    private void DisposeCrosshairSubscription()
    {
        _state.CrosshairDisposable?.Dispose();
        _state = _state with { CrosshairDisposable = null };
    }

    /// <summary>Locks the plot, so it follows the data, and hides the pointer values ahead of new series.</summary>
    private void PrepareForSeries()
    {
        SetFollowing(true);
        SetPointerValues(false);
    }

    /// <summary>Adds series to the chart, then places the axis lines and drops the old crosshair subscription.</summary>
    /// <param name="addSeries">Adds the series to the view model.</param>
    private void ShowSeries(Action<LiveChartViewModel> addSeries)
    {
        PrepareForSeries();
        addSeries(ViewModel!);
        ViewModel!.InitializeAxisLines();
        DisposeCrosshairSubscription();
    }

    /// <summary>Adds series like <see cref="ShowSeries"/> and lists their settings in the control menu.</summary>
    /// <param name="addSeries">Adds the series to the view model.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void ShowSeriesWithMenu(Action<LiveChartViewModel> addSeries) =>
        ShowSeries(model =>
        {
            addSeries(model);
            InitializeControlMenu();
        });

    /// <summary>Keeps the crosshairs of the current series in step with the view model.</summary>
    private void FollowCrosshair()
    {
        // The subscription is made first, because it shows the crosshairs at once and the next line copies the state.
        var following = this.WhenAnyValue(static x => x.ViewModel!.CrossHairEnabled).Subscribe(ShowCrosshairs);
        _state = _state with { CrosshairDisposable = following };
    }

    /// <summary>Shows the supplied live scatter streams on a date and time X axis.</summary>
    /// <param name="input">The wrapper that holds the scatter streams.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void ChangeScatterObserver(ScatterEnumObsPoints input) =>
        ShowSeries(model => model.InitializeScatterPlotLines(input.Data));

    /// <summary>Shows the streams in <c>ScatterObservablesWithTimeStamp</c> as live scatter lines.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void ChangeScatterObserver() =>
        ShowSeries(model => model.InitializeScatterPlotLines(ScatterObservablesWithTimeStamp));

    /// <summary>Shows the supplied live signal streams on a date and time X axis and links crosshair visibility to them.</summary>
    /// <param name="input">The wrapper that holds the signal streams.</param>
    private void ChangeSignalObserver(SignalEnumObsTicks input)
    {
        ShowSeries(model => model.InitializeSignalPlotLines(input.Data));
        FollowCrosshair();
    }

    /// <summary>Shows the streams in <c>SignalObservablesWithTimeStamp</c> as live signal lines and links crosshair visibility to them.</summary>
    private void ChangeSignalObserver()
    {
        ShowSeries(model => model.InitializeSignalPlotLines(SignalObservablesWithTimeStamp));
        FollowCrosshair();
    }

    /// <summary>Shows the supplied live data logger streams on a numeric X axis.</summary>
    /// <param name="input">The wrapper that holds the data logger streams.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void ChangeDataLoggerObserver(DataLoggerEnumObsPoints input) =>
        ShowSeries(model => model.InitializeDataLoggerPlotLinesWithPoints(input.Data));

    /// <summary>Shows the streams in <c>DataLoggerObservablesWithPoints</c> as live data logger lines.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void ChangeDataLoggerObserver() =>
        ShowSeries(model => model.InitializeDataLoggerPlotLinesWithPoints(DataLoggerObservablesWithPoints));

    /// <summary>Shows the supplied fixed signal data on a date and time X axis.</summary>
    /// <param name="input">The wrapper that holds the time-stamped signal data.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void ChangeSignalData(SignalXYTimestamp input) =>
        ShowSeries(model => model.InitializeSignalPlotLines(input.Data));

    /// <summary>Shows the data in <c>DataWithTimeStamp</c> as a fixed signal line on a date and time X axis.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void ChangeSignalData() =>
        ShowSeries(model => model.InitializeSignalPlotLines(DataWithTimeStamp));

    /// <summary>Shows one fixed signal series on a numeric X axis.</summary>
    /// <param name="input">The wrapper that holds the signal series.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void ChangeSignalDataWithPoints(SignalXYPoints input) => ChangeSignalDataWithPoints(OneSeries(input.Data));

    /// <summary>Shows fixed signal series on a numeric X axis and fills the control menu with their settings.</summary>
    /// <param name="data">The signal data points.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void ChangeSignalDataWithPoints(
        IEnumerable<PlotSeriesPoints> data) =>
        ShowSeriesWithMenu(model => model.InitializeLinesForSignalPoints(data));

    /// <summary>Shows the series in <c>SignalWithPoints</c> on a numeric X axis.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void ChangeSignalDataWithPoints() => ChangeSignalDataWithPoints(OneSeries(SignalWithPoints));

    /// <summary>Shows several fixed signal series on a numeric X axis.</summary>
    /// <param name="input">The wrapper that holds the signal series.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void ChangeSignalsDataWithPoints(SignalXYEnumPoints input) => ChangeSignalDataWithPoints(input.Data);

    /// <summary>Shows the series in <c>SignalsWithPoints</c> on a numeric X axis.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void ChangeSignalsDataWithPoints() => ChangeSignalsDataWithPoints(new(SignalsWithPoints));

    /// <summary>Shows the supplied live streams as streamer lines, using the chart frequency and sample count.</summary>
    /// <param name="input">The wrapper that holds the streams.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void ChangeSignalDataObserverWithPoints(StreamerEnumObsPoints input) =>
        ShowSeries(model => model.InitializeLinesForSignalObservablesPoints(
            input.Data,
            fs: Frequency,
            sampleCount: Convert.ToUInt32(NSamples)));

    /// <summary>Shows the streams in <c>SignalObservablesWithPoints</c> as streamer lines, using the chart frequency and sample count.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void ChangeSignalDataObserverWithPoints() =>
        ShowSeries(model => model.InitializeLinesForSignalObservablesPoints(
            SignalObservablesWithPoints,
            fs: Frequency,
            sampleCount: Convert.ToUInt32(NSamples)));

    /// <summary>Adds one fixed scatter series to the chart and fills the control menu.</summary>
    /// <param name="input">The wrapper that holds the scatter series.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void ChangeScatterDataWithPoints(ScatterPoints input) =>
        ShowSeriesWithMenu(model => model.InitializeLinesForScatterPoints(input.Data));

    /// <summary>Adds the series in <c>ScatterWithPoints</c> to the chart and fills the control menu.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void ChangeScatterDataWithPoints() =>
        ShowSeriesWithMenu(model => model.InitializeLinesForScatterPoints(ScatterWithPoints));

    /// <summary>Shows or hides the crosshairs of the lines on the chart.</summary>
    /// <param name="isVisible">A value indicating whether crosshairs are visible.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void ShowCrosshairs(bool isVisible) => ApplyCrosshairVisibility(ViewModel!.PlotLinesCollectionUI, isVisible);

    /// <summary>Initializes the control menu from the active plot-line settings.</summary>
    private void InitializeControlMenu()
    {
        List<ChartObjects> settings = [];
        foreach (var plotLine in ViewModel!.PlotLinesCollectionUI)
        {
            settings.Add(plotLine.ChartSettings);
        }

        ViewModel!.InitializeControlMenu(settings);
    }
}
#endif
