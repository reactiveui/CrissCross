// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif

#if REACTIVE_SHIM
using static ReactiveUI.Binding.Reactive.ReactiveUIBindingExtensions;
#else
using static ReactiveUI.Binding.ReactiveUIBindingExtensions;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#else
namespace CrissCross.Maui.Plot;
#endif

/// <summary>A MAUI view that plots live data from reactive sources and lets the user edit the plot settings.</summary>
public partial class LiveChart
{
    /// <summary>Copies reactive plot sources into a fixed array so that they can be read more than once.</summary>
    /// <param name="sources">The sources to copy.</param>
    /// <returns>A snapshot of the supplied sources.</returns>
    private static IReactivePlotSource[] CopyReactivePlotSources(IEnumerable<IReactivePlotSource> sources) => [.. sources];

    /// <summary>Disconnects the earlier sources, clears the chart and binds the new reactive plot sources.</summary>
    /// <param name="sources">The new sources.</param>
    private void ChangeReactivePlotSources(IEnumerable<IReactivePlotSource> sources)
    {
        DisposeReactivePlotConnection();
        ViewModel.ClearContent();
        ResetChartControls();
        var sourceArray = sources as IReactivePlotSource[] ?? CopyReactivePlotSources(sources);
        ConfigureReactivePlotXAxis(sourceArray);
        ViewModel.HideAllYAxis();
        var options = ReactivePlotBindingOptions.Default with
        {
            UiScheduler = new MauiDispatcherSequencer(Dispatcher),
            MaxAxisCount = Math.Max(1, ViewModel.YAxisList.Count),
            BatchWindow = _state.Batching.BatchWindowMilliseconds > 0 ? _state.Batching.BatchWindow : null,
            MaxBatchSize = _state.Batching.MaxBatchSize,
            OverflowStrategy = _state.Batching.OverflowStrategy,
            ErrorMode = _state.Batching.ErrorMode,
        };
        var nextReactivePlotConnection = new ReactivePlotBinder().Bind(
            ViewModel,
            sourceArray,
            options);
        _state = _state with { ReactivePlotConnection = nextReactivePlotConnection };
        ViewModel.InitializeAxisLines();
    }

    /// <summary>Disposes the reactive plot connection and the crosshair subscription.</summary>
    private void DisposeReactivePlotConnection()
    {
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

    /// <summary>Unlocks the chart, scales it automatically and hides the pointer values, ready for new data.</summary>
    private void ResetChartControls()
    {
        _state = _state with { NeedLock = true };
        ExecuteLockUnlock();
        _state = _state with { NeedAutoScale = true };
        ExecuteManAutoScale();
        SetPointerValues(false);
    }

    /// <summary>Puts the axis lines back after the data changed, and stops watching the crosshair setting.</summary>
    private void CompleteDataChange()
    {
        ViewModel.InitializeAxisLines();
        DisposeCrosshairSubscription();
    }

    /// <summary>Resets the chart controls and shows the supplied observable scatter streams.</summary>
    /// <param name="input">The scatter streams to show.</param>
    private void ChangeScatterObserver(ScatterEnumObsPoints input)
    {
        ResetChartControls();
        ViewModel.InitializeScatterPlotLines(input.Data);
        CompleteDataChange();
    }

    /// <summary>Shows the streams in <see cref="ScatterObservablesWithTimeStamp"/>, if there are any.</summary>
    private void ChangeScatterObserver()
    {
        if (ScatterObservablesWithTimeStamp is not { } data)
        {
            return;
        }

        ChangeScatterObserver(new(data));
    }

    /// <summary>Resets the chart controls, shows the supplied observable signal streams and watches the crosshair setting.</summary>
    /// <param name="input">The signal streams to show.</param>
    private void ChangeSignalObserver(SignalEnumObsTicks input)
    {
        ResetChartControls();
        ViewModel.InitializeSignalPlotLines(input.Data);
        CompleteDataChange();
        var crossHairEnabled = this.WhenAnyValue(static x => x.ViewModel.CrossHairEnabled);
        var nextCrosshairDisposable = crossHairEnabled.Subscribe(ApplyCrosshairVisibility);
        _state = _state with { CrosshairDisposable = nextCrosshairDisposable };
    }

    /// <summary>Shows the streams in <see cref="SignalObservablesWithTimeStamp"/>, if there are any.</summary>
    private void ChangeSignalObserver()
    {
        if (SignalObservablesWithTimeStamp is not { } data)
        {
            return;
        }

        ChangeSignalObserver(new(data));
    }

    /// <summary>Resets the chart controls and shows the supplied data logger streams.</summary>
    /// <param name="input">The data logger streams to show.</param>
    private void ChangeDataLoggerObserver(DataLoggerEnumObsPoints input)
    {
        ResetChartControls();
        ViewModel.InitializeDataLoggerPlotLinesWithPoints(input.Data);
        CompleteDataChange();
    }

    /// <summary>Shows the streams in <see cref="DataLoggerObservablesWithPoints"/>, if there are any.</summary>
    private void ChangeDataLoggerObserver()
    {
        if (DataLoggerObservablesWithPoints is not { } data)
        {
            return;
        }

        ChangeDataLoggerObserver(new(data));
    }

    /// <summary>Resets the chart controls and shows the supplied time-stamped signal data.</summary>
    /// <param name="input">The signal data to show.</param>
    private void ChangeSignalData(SignalXYTimestamp input)
    {
        ResetChartControls();
        ViewModel.InitializeSignalPlotLines(input.Data);
        CompleteDataChange();
    }

    /// <summary>Shows the data in <see cref="DataWithTimeStamp"/>, if both of its lists are set.</summary>
    private void ChangeSignalData()
    {
        var data = DataWithTimeStamp;
        if (data.Y is null || data.X is null)
        {
            return;
        }

        ChangeSignalData(new(data));
    }

    /// <summary>Shows one set of XY signal points.</summary>
    /// <param name="input">The signal points to show.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ChangeSignalDataWithPoints(SignalXYPoints input) => ChangeSignalDataWithPoints((PlotSeriesPoints[])[input.Data]);

    /// <summary>Resets the chart controls, shows the sets of signal points and rebuilds the control menu.</summary>
    /// <param name="data">The sets of signal points.</param>
    private void ChangeSignalDataWithPoints(
        IEnumerable<PlotSeriesPoints> data)
    {
        ResetChartControls();
        ViewModel.InitializeLinesForSignalPoints(data);
        InitializeControlMenu();
        CompleteDataChange();
    }

    /// <summary>Shows the set of points in <see cref="SignalWithPoints"/>, if both of its lists are set.</summary>
    private void ChangeSignalDataWithPoints()
    {
        var data = SignalWithPoints;
        if (data.Y is null || data.X is null)
        {
            return;
        }

        ChangeSignalDataWithPoints(new SignalXYPoints(data));
    }

    /// <summary>Shows several sets of XY signal points.</summary>
    /// <param name="input">The sets of points to show.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ChangeSignalsDataWithPoints(SignalXYEnumPoints input) => ChangeSignalDataWithPoints(input.Data);

    /// <summary>Shows the sets of points in <see cref="SignalsWithPoints"/>, if there are any.</summary>
    private void ChangeSignalsDataWithPoints()
    {
        if (SignalsWithPoints is not { } data)
        {
            return;
        }

        ChangeSignalsDataWithPoints(new(data));
    }

    /// <summary>Resets the chart controls and shows the supplied streams as streamer plot lines.</summary>
    /// <param name="input">The point streams to show.</param>
    private void ChangeSignalDataObserverWithPoints(StreamerEnumObsPoints input)
    {
        ResetChartControls();
        ViewModel.InitializeLinesForSignalObservablesPoints(
            input.Data,
            fs: Frequency,
            sampleCount: Convert.ToUInt32(NSamples));
        CompleteDataChange();
    }

    /// <summary>Shows the streams in <see cref="SignalObservablesWithPoints"/> as streamer plot lines, if there are any.</summary>
    private void ChangeSignalDataObserverWithPoints()
    {
        if (SignalObservablesWithPoints is not { } data)
        {
            return;
        }

        ChangeSignalDataObserverWithPoints(new(data));
    }

    /// <summary>Resets the chart controls, adds the supplied scatter points and rebuilds the control menu.</summary>
    /// <param name="input">The scatter points to show.</param>
    private void ChangeScatterDataWithPoints(ScatterPoints input)
    {
        ResetChartControls();
        ViewModel.InitializeLinesForScatterPoints(input.Data);
        InitializeControlMenu();
        CompleteDataChange();
    }

    /// <summary>Adds the points in <see cref="ScatterWithPoints"/>, if both of its lists are set.</summary>
    private void ChangeScatterDataWithPoints()
    {
        var data = ScatterWithPoints;
        if (data.X is null || data.Y is null)
        {
            return;
        }

        ChangeScatterDataWithPoints(new(data));
    }

    /// <summary>Updates crosshair visibility for every active plot line.</summary>
    /// <param name="isVisible">A value indicating whether crosshairs are visible.</param>
    private void ApplyCrosshairVisibility(bool isVisible)
    {
        foreach (var plotLine in ViewModel.PlotLinesCollectionUI)
        {
            plotLine.ChartSettings.IsCrossHairVisible = isVisible;
        }
    }

    /// <summary>Fills the control menu with the settings of the active plot lines.</summary>
    private void InitializeControlMenu()
    {
        List<ChartObjects> settings = [];
        foreach (var plotLine in ViewModel.PlotLinesCollectionUI)
        {
            settings.Add(plotLine.ChartSettings);
        }

        ViewModel.InitializeControlMenu(settings);
    }
}
