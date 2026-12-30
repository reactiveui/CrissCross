// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Data;
using System.Windows.Threading;
using CrissCross.Plot;
using CrissCross.Plot.Shared.Tests;
#if REACTIVELIST_REACTIVE
using ReactiveUI.Reactive;
using ReactiveUI.Reactive.Builder;
#else
using ReactiveUI;
using ReactiveUI.Builder;
#endif

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks the live chart control.</summary>
public sealed partial class LiveChartTests
{
    /// <summary>The second value that a binding takes.</summary>
    private const int Second = 2;

    /// <summary>The horizontal positions.</summary>
    private static readonly double[] Xs = [1, 2, 3];

    /// <summary>The vertical positions.</summary>
    private static readonly double[] Ys = [10, 20, 30];

    /// <summary>Checks each plot type draws the data record made for it, and ignores any other record.</summary>
    /// <param name="type">The plot type.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(UserPlotType.SignalEnumObsTicks)]
    [Arguments(UserPlotType.DataLoggerEnumObsPoints)]
    [Arguments(UserPlotType.SignalXYTimestamp)]
    [Arguments(UserPlotType.SignalXYPoints)]
    [Arguments(UserPlotType.SignalXYEnumPoints)]
    [Arguments(UserPlotType.StreamerEnumObsPoints)]
    [Arguments(UserPlotType.ScatterEnumObsPoints)]
    [Arguments(UserPlotType.ScatterPoints)]
    public async Task AssignLiveChartData_TakesOnlyTheRecordOfThePlotType(UserPlotType type)
    {
        using var host = new ChartHost();
        using var signal = new Signal<PlotSeriesPoints>();
        using var logged = new Signal<CappedSeriesValues>();

        // Neither another object nor an unknown plot type draws anything.
        host.Chart.AssignLiveChartData(LineName, type);
        host.Chart.AssignLiveChartData(new LiveChart.ScatterPoints(new PlotSeriesPoints(LineName, Xs, Ys, 0)), (UserPlotType)int.MaxValue);
        var ignored = host.Model.PlotLinesCollectionUI.Count;

        object source = type switch
        {
            UserPlotType.SignalEnumObsTicks => new LiveChart.SignalEnumObsTicks([signal]),
            UserPlotType.DataLoggerEnumObsPoints => new LiveChart.DataLoggerEnumObsPoints([logged]),
            UserPlotType.SignalXYTimestamp => new LiveChart.SignalXYTimestamp(new PlotSeriesPoints(LineName, Xs, Ys, 0)),
            UserPlotType.SignalXYPoints => new LiveChart.SignalXYPoints(new PlotSeriesPoints(LineName, Xs, Ys, 0)),
            UserPlotType.SignalXYEnumPoints => new LiveChart.SignalXYEnumPoints([new PlotSeriesPoints(LineName, Xs, Ys, 0)]),
            UserPlotType.StreamerEnumObsPoints => new LiveChart.StreamerEnumObsPoints([signal]),
            UserPlotType.ScatterEnumObsPoints => new LiveChart.ScatterEnumObsPoints([signal]),
            _ => new LiveChart.ScatterPoints(new PlotSeriesPoints(LineName, Xs, Ys, 0)),
        };
        host.Chart.AssignLiveChartData(source, type);

        var observed = new AssignLiveChartDataTakesOnlyTheRecordOfThePlotTypeIgnoredDrawnAndCount(ignored, host.Model.PlotLinesCollectionUI[0].GetType().Name, host.Model.PlotLinesCollectionUI.Count);

        var expected = type switch
        {
            UserPlotType.SignalEnumObsTicks => nameof(SignalUI),
            UserPlotType.DataLoggerEnumObsPoints => nameof(DataLoggerUI),
            UserPlotType.StreamerEnumObsPoints => nameof(StreamerUI),
            UserPlotType.ScatterEnumObsPoints or UserPlotType.ScatterPoints => nameof(ScatterUI),
            _ => nameof(SignalXY_UI),
        };
        await Assert.That(observed).IsEqualTo(new(0, expected, 1));
    }

    /// <summary>Verifies LiveChart disposes the reactive plot connection on activation teardown and unload.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task LiveChart_DisposesReactivePlotConnectionOnActivationTeardownAndUnload()
    {
        var snapshot = ExerciseLiveChartCrosshairLifecycle();

        await Assert.That(snapshot.SignalCrosshairVisibleAfterEnable).IsTrue();
        await Assert.That(snapshot.SignalCrosshairChangedAfterDisposedToggle).IsFalse();
        await Assert.That(snapshot.ScatterCrosshairChangedAfterDisposedToggle).IsFalse();
        await Assert.That(snapshot.ConnectionActiveBeforeUnload).IsTrue();
        await Assert.That(snapshot.ConnectionClearedAfterUnload).IsTrue();
    }

    /// <summary>Checks a second series does not close the settings of the first one in the menu.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ControlMenu_KeepsSettingsThatAreGivenAgain()
    {
        using var host = new ChartHost();
        host.Chart.ScatterWithPoints = new(LineName, Xs, Ys, 0);
        var first = host.Model.PlotLinesCollectionUI[0].ChartSettings;
        host.Chart.ScatterWithPoints = new(LineName, Xs, Ys, 1);

        var observed = new ControlMenuKeepsSettingsThatAreGivenAgainIsDisposedAndCount(first.IsDisposed, host.Model.ControlMenu.Count);

        await Assert.That(observed).IsEqualTo(new(false, Second));
    }

    /// <summary>Checks a chart gives out the collection behind its control menu.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ControlMenu_IsTheViewModelsCollection()
    {
        using var host = new ChartHost();
        host.Chart.SignalWithPoints = new(LineName, Xs, Ys, 0);

        var observed = new ControlMenuIsTheViewModelsCollectionObservation(ReferenceEquals(host.Chart.ControlMenu, host.Model.ControlMenu), host.Chart.ControlMenu?.Count);

        await Assert.That(observed).IsEqualTo(new(true, (int?)1));
    }

    /// <summary>Checks reactive sources switch the date flag along with the axis.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReactiveSources_SetIsXAxisDateTime()
    {
        using var host = new ChartHost();
        host.Chart.ReactivePlotSources = [Source(PlotXAxisKind.OADate)];
        var dates = host.Model.IsXAxisDateTime;
        host.Chart.ReactivePlotSources = [Source(PlotXAxisKind.Numeric)];

        var observed = new DatesAndIsXAxisDateTime(dates, host.Model.IsXAxisDateTime);

        await Assert.That(observed).IsEqualTo(new(true, false));
    }

    /// <summary>Checks a chart keeps a one way binding after its source changes twice.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OneWayBindings_SurviveChanges()
    {
        using var host = new ChartHost();
        var chart = host.Chart;
        DependencyProperty[] properties =
        [
            LiveChart.NSamplesProperty,
            LiveChart.FrequencyProperty,
            LiveChart.NumberPointsPlottedProperty,
        ];
        var source = new BindingSource();
        foreach (var property in properties)
        {
            _ = BindingOperations.SetBinding(chart, property, new Binding(nameof(BindingSource.Number)) { Source = source, Mode = BindingMode.OneWay });
        }

        source.Number = 1;
        source.Number = Second;

        var values = new OneWayBindingsSurviveChangesObservation(chart.NSamples, chart.Frequency, chart.NumberPointsPlotted, host.Model.NumberPointsPlotted);

        await Assert.That(values).IsEqualTo(new(Second, Second, Second, Second));
    }

    /// <summary>Creates a silent reactive source that declares its axis kind.</summary>
    /// <param name="kind">The axis kind.</param>
    /// <returns>The source.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static IReactivePlotSource Source(PlotXAxisKind kind) =>
        ReactivePlotSource.FromUpdates(new(LineName, 0), PlotType.Line, Observable.Empty<ReactivePlotUpdate>(), kind);

    /// <summary>Exercises LiveChart crosshair and unload lifecycle behavior on a Windows STA thread.</summary>
    /// <returns>The observed lifecycle state.</returns>
    private static LiveChartLifecycleSnapshot ExerciseLiveChartCrosshairLifecycle()
    {
        var previousContext = SynchronizationContext.Current;
        var previousMainThreadScheduler = RxSchedulers.MainThreadScheduler;
        try
        {
            SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext(Dispatcher.CurrentDispatcher));
            _ = RxAppBuilder.CreateReactiveUIBuilder().WithWpf().BuildApp();
            RxSchedulers.MainThreadScheduler = ImmediateScheduler.Instance;
            return ExerciseLiveChartCrosshairLifecycleSynchronously();
        }
        finally
        {
            RxSchedulers.MainThreadScheduler = previousMainThreadScheduler;
            SynchronizationContext.SetSynchronizationContext(previousContext);
        }
    }

    /// <summary>Exercises LiveChart lifecycle behavior with actual source rebinding.</summary>
    /// <returns>The observed lifecycle state.</returns>
    private static LiveChartLifecycleSnapshot ExerciseLiveChartCrosshairLifecycleSynchronously()
    {
        using var reactiveSignalTicks = new Signal<PlotSeriesPoints>();
        using var signalTicks = new Signal<PlotSeriesPoints>();
        using var scatterPoints = new Signal<PlotSeriesPoints>();
        var chart = new LiveChart();
        var window = new Window { Content = chart };
        var windowClosed = false;

        try
        {
            window.Show();
            DrainDispatcher();

            chart.ReactivePlotSources = [ReactivePlotSource.FromSignalTicks(reactiveSignalTicks)];
            reactiveSignalTicks.OnNext(new("ReactiveSignal", [1D], [1D], 0));
            DrainDispatcher();

            chart.AssignLiveChartData(
                new LiveChart.SignalEnumObsTicks([signalTicks]),
                UserPlotType.SignalEnumObsTicks);
            signalTicks.OnNext(new("Trace", [1D], [1D], 0));
            DrainDispatcher();
            var signalSetting = chart.ViewModel!.PlotLinesCollectionUI[
                chart.ViewModel.PlotLinesCollectionUI.Count - 1].ChartSettings;
            chart.ViewModel.CrossHairEnabled = true;
            DrainDispatcher();
            var signalCrosshairVisibleAfterEnable = signalSetting.IsCrossHairVisible;

            chart.AssignLiveChartData(
                new LiveChart.ScatterEnumObsPoints([scatterPoints]),
                UserPlotType.ScatterEnumObsPoints);
            scatterPoints.OnNext(new("Scatter", [1D], [1D], 0));
            DrainDispatcher();

            var scatterSetting = chart.ViewModel.PlotLinesCollectionUI[
                chart.ViewModel.PlotLinesCollectionUI.Count - 1].ChartSettings;
            var signalCrosshairAfterRebind = signalSetting.IsCrossHairVisible;
            var scatterCrosshairAfterRebind = scatterSetting.IsCrossHairVisible;
            chart.ViewModel.CrossHairEnabled = true;
            DrainDispatcher();

            var connectionActiveBeforeUnload = reactiveSignalTicks.HasObservers;
            window.Content = null;
            window.Close();
            windowClosed = true;
            DrainDispatcher();

            return new(
                signalCrosshairVisibleAfterEnable,
                signalSetting.IsCrossHairVisible != signalCrosshairAfterRebind,
                scatterSetting.IsCrossHairVisible != scatterCrosshairAfterRebind,
                connectionActiveBeforeUnload,
                !reactiveSignalTicks.HasObservers);
        }
        finally
        {
            if (!windowClosed)
            {
                window.Content = null;
                window.Close();
            }

            chart.ViewModel?.Dispose();
        }
    }

    /// <summary>Runs queued reactive notifications on the current Windows dispatcher.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static void DrainDispatcher() =>
        Dispatcher.CurrentDispatcher.Invoke(static () => { }, DispatcherPriority.ApplicationIdle);

    /// <summary>A binding source with one number.</summary>
    private sealed class BindingSource : System.ComponentModel.INotifyPropertyChanged
    {
        /// <inheritdoc/>
        public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;

        /// <summary>Gets or sets the number.</summary>
        public int Number
        {
            get;
            set
            {
                field = value;
                PropertyChanged?.Invoke(this, new(nameof(Number)));
            }
        }
    }

    /// <summary>Captures LiveChart lifecycle observations.</summary>
    /// <param name="SignalCrosshairVisibleAfterEnable">Whether the signal setting responded to crosshair
    /// enable.</param>
    /// <param name="SignalCrosshairChangedAfterDisposedToggle">Whether the old signal setting changed after rebind
    /// disposal.</param>
    /// <param name="ScatterCrosshairChangedAfterDisposedToggle">Whether the scatter setting changed without a
    /// subscription.</param>
    /// <param name="ConnectionActiveBeforeUnload">Whether the source had an active subscription before unload.</param>
    /// <param name="ConnectionClearedAfterUnload">Whether the reactive plot connection was cleared by unload.</param>
    private sealed record LiveChartLifecycleSnapshot(
        bool SignalCrosshairVisibleAfterEnable,
        bool SignalCrosshairChangedAfterDisposedToggle,
        bool ScatterCrosshairChangedAfterDisposedToggle,
        bool ConnectionActiveBeforeUnload,
        bool ConnectionClearedAfterUnload);
}
