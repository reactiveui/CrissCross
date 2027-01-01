// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using CrissCross.Plot.Shared.Tests;
using CsCheck;

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Properties of the chart control.</summary>
public sealed partial class LiveChartPropertyTests
{
    /// <summary>The number of random runs, each of which builds a chart.</summary>
    private const int Iterations = 30;

    /// <summary>The largest generated number.</summary>
    private const int Largest = 500;

    /// <summary>The most points in a generated series.</summary>
    private const int MostPoints = 20;

    /// <summary>The first generated date, as an OLE Automation day.</summary>
    private const double FirstDay = 40_000;

    /// <summary>The last generated date, as an OLE Automation day.</summary>
    private const double LastDay = 50_000;

    /// <summary>The longest wait for the legend, in seconds.</summary>
    private const int TimeoutSeconds = 5;

    /// <summary>The width of the test window.</summary>
    private const int WindowWidth = 1000;

    /// <summary>The label of the pointer values button.</summary>
    private const string PointerValues = "Pointer values";

    /// <summary>The name of a series.</summary>
    private const string SeriesName = "Series";

    /// <summary>Some values.</summary>
    private static readonly double[] Values = [1, 2];

    /// <summary>The names of an axis.</summary>
    private static readonly string[] AxisNames = ["Axis"];

    /// <summary>The colors of an axis.</summary>
    private static readonly string[] AxisColors = ["Red"];

    /// <summary>Verifies every setting of the control keeps the value given to it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task Properties_KeepTheirValues() =>
        await Assert.That(static () => Gen.Select(Gen.Int[1, Largest], Gen.Bool, Gen.String, Gen.Enum<LegendPosition>(), Drawn.Of).Sample(
            static (number, flag, text, legend) =>
            {
                var chart = new LiveChart();
                using var model = chart.ViewModel!;
                var observables = new[] { Observable.Return(new PlotNamedValue("Name", (double)number)) };
                chart.Observables = observables;
                chart.RightWidth = new(number);
                chart.LegendWidth = number;
                chart.NSamples = number;
                chart.Frequency = number;
                chart.TitleContent = text;
                chart.LegendPosition = legend;
                chart.NumberPointsPlotted = number;
                chart.UseFixedNumberOfPoints = flag;
                chart.First = flag;
                return QueuedWork.Run(ReferenceEquals(chart.Observables, observables)
                    && chart.RightWidth == new GridLength(number)
                    && chart.LegendWidth.CompareTo(number) == 0
                    && chart.NSamples == number
                    && chart.Frequency == number
                    && string.Equals(chart.TitleContent, text, StringComparison.Ordinal)
                    && chart.LegendPosition == legend
                    && chart.NumberPointsPlotted == number
                    && chart.UseFixedNumberOfPoints == flag
                    && chart.First == flag
                    && chart.RightPropertiesPanel is not null
                    && chart.ChartTitleTextBlock is not null
                    && chart.RightLegendViewer.Width.CompareTo(number) == 0
                    && chart.TopLegendViewer is not null);
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies each styled property and its setting hold the same value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task StyledProperties_BackTheSettings() =>
        await Assert.That(static () => Gen.Select(Gen.Int[1, Largest], Gen.Bool, Gen.String, Gen.Enum<LegendPosition>(), Drawn.Of).Sample(
            static (number, flag, text, legend) =>
            {
                var chart = new LiveChart();
                using var model = chart.ViewModel!;
                chart.ViewModel = null;
                _ = chart.SetValue(LiveChart.UseFixedNumberOfPointsProperty, flag);
                _ = chart.SetValue(LiveChart.NumberPointsPlottedProperty, number);
                _ = chart.SetValue(LiveChart.TitleProperty, text);
                _ = chart.SetValue(LiveChart.LegendPositionProperty, legend);
                _ = chart.SetValue(LiveChart.RightWidthProperty, new(number));
                _ = chart.SetValue(LiveChart.LegendWidthProperty, number);
                _ = chart.SetValue(LiveChart.NSamplesProperty, number);
                _ = chart.SetValue(LiveChart.FrequencyProperty, number);
                return QueuedWork.Run(chart.UseFixedNumberOfPoints == flag
                    && chart.NumberPointsPlotted == number
                    && string.Equals(chart.TitleContent, text, StringComparison.Ordinal)
                    && chart.LegendPosition == legend
                    && chart.RightWidth == new GridLength(number)
                    && chart.LegendWidth.CompareTo(number) == 0
                    && chart.NSamples == number
                    && chart.Frequency == number
                    && DataPropertiesBackTheSettings(chart));
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies each kind of assigned data adds its series, and a mismatched source adds none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task AssignLiveChartData_AddsTheSeries() =>
        await Assert.That(static () => Gen.Enum<UserPlotType>().Sample(
            static type =>
            {
                var chart = new LiveChart();
                using var model = chart.ViewModel!;
                chart.NumberPointsPlotted = 1;
                var source = SourceFor(type);
                foreach (var other in Enum.GetValues<UserPlotType>())
                {
                    if (other != type)
                    {
                        chart.AssignLiveChartData(SourceFor(other), type);
                    }
                }

                chart.AssignLiveChartData(new(), type);
                chart.AssignLiveChartData(source, (UserPlotType)(-1));
                var before = model.PlotLinesCollectionUI.Count;
                chart.AssignLiveChartData(source, type);
                return QueuedWork.Run(before == 0 && model.PlotLinesCollectionUI.Count == 1);
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies data given to a chart with no model is ignored.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task DataWithoutAModel_IsIgnored()
    {
        var chart = new LiveChart();
        using var model = chart.ViewModel!;
        chart.ViewModel = null;
        foreach (var type in Enum.GetValues<UserPlotType>())
        {
            chart.AssignLiveChartData(SourceFor(type), type);
        }

        chart.DataWithTimeStamp = new("Series", Values, Values, 0);
        chart.YAxisName = new(["Axis"], ["Red"]);
        chart.ScatterObservablesWithTimeStamp = [new Signal<PlotSeriesPoints>()];
        chart.SignalObservablesWithTimeStamp = [new Signal<PlotSeriesPoints>()];
        chart.DataLoggerObservablesWithPoints = [new Signal<CappedSeriesValues>()];

        await Assert.That(model.PlotLinesCollectionUI.Count).IsEqualTo(0);
    }

    /// <summary>Verifies an axis setup with no names or colors leaves the axes alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task YAxisName_NeedsNamesAndColors()
    {
        var chart = new LiveChart();
        using var model = chart.ViewModel!;
        var axes = model.YAxisList.Count;
        chart.YAxisName = new(null!, ["Red"]);
        chart.YAxisName = new(["Axis"], null!);
        chart.YAxisName = new([], ["Red"]);
        chart.YAxisName = new(["Axis"], []);
        var kept = model.YAxisList.Count == axes;
        chart.YAxisName = new(["Axis"], ["Red"]);
        var observed = new KeptAndCount(kept, model.YAxisList.Count);

        await Assert.That(observed).IsEqualTo(new(true, 1));
    }

    /// <summary>Verifies dates given as X are drawn along the bottom date axis, and the Y values up the side.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task TimeStampedScatter_DrawsDatesAlongTheBottom() =>
        await Assert.That(static () => Gen.Select(Gen.Double[FirstDay, LastDay], Gen.Double[-Largest, Largest], static (date, value) => new DatedValue(date, value)).Array[1, MostPoints].Sample(
            static points =>
            {
                var chart = new LiveChart();
                using var model = chart.ViewModel!;
                var dates = new double[points.Length];
                var values = new double[points.Length];
                for (var i = 0; i < points.Length; i++)
                {
                    dates[i] = points[i].Date;
                    values[i] = points[i].Value;
                }

                using var source = new Signal<PlotSeriesPoints>();
                chart.ScatterObservablesWithTimeStamp = [source];
                source.OnNext(new(SeriesName, dates, values, 0));
                var line = ((ScatterUI)model.PlotLinesCollectionUI[0]).PlotLine!;
                var drawn = line.Data.GetScatterPoints();

                // A series takes the plot's bottom axis when it is first drawn.
                _ = model.AvaPlot1vm!.Plot.GetImage(WindowWidth, Largest);
                var same = model.IsXAxisDateTime && ReferenceEquals(line.Axes.XAxis, model.XAxis1) && drawn.Count == points.Length;

                for (var i = 0; same && i < points.Length; i++)
                {
                    same = drawn[i].X.CompareTo(dates[i]) == 0 && drawn[i].Y.CompareTo(values[i]) == 0;
                }

                return QueuedWork.Run(same);
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies the pointer values button reaches signal lines and feeds, and leaves other series alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task PointerValues_AreSwitchedForSignals()
    {
        var chart = new LiveChart();
        using var model = chart.ViewModel!;
        var window = Show(chart);
        var signal = new LiveChart.SignalEnumObsTicks([new Signal<PlotSeriesPoints>()]);
        chart.AssignLiveChartData(signal, UserPlotType.SignalEnumObsTicks);
        chart.AssignLiveChartData(signal, UserPlotType.SignalEnumObsTicks);
        SettingsPanel.Press(chart, PointerValues);
        var line = model.PlotLinesCollectionUI[0].ChartSettings.IsCrossHairVisible;
        chart.AssignLiveChartData(SourceFor(UserPlotType.SignalXYPoints), UserPlotType.SignalXYPoints);
        chart.AssignLiveChartData(SourceFor(UserPlotType.ScatterPoints), UserPlotType.ScatterPoints);
        SettingsPanel.Press(chart, PointerValues);
        chart.ReactivePlotSources =
        [
            ReactivePlotSource.FromStatic(PlotSeriesData.Numeric(SeriesName, 0, Values, Values), PlotType.Signal),
            ReactivePlotSource.FromStatic(PlotSeriesData.Numeric("Other", 0, Values, Values), PlotType.Line),
        ];
        SettingsPanel.Press(chart, PointerValues);
        var signalShown = false;
        var lineShown = false;
        foreach (var settings in model.SeriesSettings)
        {
            signalShown |= settings.PlotType == PlotType.Signal && settings.IsCrossHairVisible;
            lineShown |= settings.PlotType == PlotType.Line && settings.IsCrossHairVisible;
        }

        var feeds = new LineAndFeedsSignalShownAndLineShown(signalShown, lineShown);
        window.Close();
        var observed = new LineAndFeeds(line, feeds);

        await Assert.That(observed).IsEqualTo(new(
            true,
            new LineAndFeedsSignalShownAndLineShown(true, false)));
    }

    /// <summary>Verifies the legend selects a series for editing and clears it on a second click.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    [TUnit.Core.Executors.TestExecutor<ChartDispatcherTestExecutor>]
    public async Task LegendClick_TogglesTheSelectedSeries()
    {
        var chart = new LiveChart();
        using var model = chart.ViewModel!;
        var window = Show(chart);
        chart.DataWithTimeStamp = new(SeriesName, Values, Values, 0);
        model.LegendPosition = LegendPosition.Right;
        chart.RightLegendViewer.IsVisible = true;
        var at = await WaitForLegendText(chart, window);
        window.MouseDown(at, MouseButton.Left);
        window.MouseUp(at, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
        var selected = model.SelectedSetting is not null;
        at = await WaitForLegendText(chart, window);
        window.MouseDown(at, MouseButton.Left);
        window.MouseUp(at, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
        var cleared = model.SelectedSetting is null;
        window.Close();
        var observed = new SelectedAndCleared(selected, cleared);

        await Assert.That(observed).IsEqualTo(new(true, true));
    }

    /// <summary>Gives each data property a value through its styled property and reads it back.</summary>
    /// <param name="chart">The chart, with no view model.</param>
    /// <returns>Whether every value was kept.</returns>
    private static bool DataPropertiesBackTheSettings(LiveChart chart) =>
        Keeps(chart, LiveChart.ObservablesProperty, [], static c => c.Observables)
        && Keeps(chart, LiveChart.ReactivePlotSourcesProperty, [], static c => c.ReactivePlotSources)
        && Keeps(chart, LiveChart.SignalObservablesWithTimeStampProperty, [], static c => c.SignalObservablesWithTimeStamp)
        && Keeps(chart, LiveChart.DataLoggerObservablesWithPointsProperty, [], static c => c.DataLoggerObservablesWithPoints)
        && Keeps(chart, LiveChart.DataWithTimeStampProperty, new(SeriesName, Values, Values, 0), static c => c.DataWithTimeStamp)
        && Keeps(chart, LiveChart.SignalWithPointsProperty, new(SeriesName, Values, Values, 0), static c => c.SignalWithPoints)
        && Keeps(chart, LiveChart.SignalsWithPointsProperty, [], static c => c.SignalsWithPoints)
        && OtherPropertiesBackTheSettings(chart);

    /// <summary>Gives the rest of the data properties a value through their styled properties and reads it back.</summary>
    /// <param name="chart">The chart, with no view model.</param>
    /// <returns>Whether every value was kept.</returns>
    private static bool OtherPropertiesBackTheSettings(LiveChart chart) =>
        Keeps(chart, LiveChart.SignalObservablesWithPointsProperty, [], static c => c.SignalObservablesWithPoints)
        && Keeps(chart, LiveChart.ScatterObservablesWithTimeStampProperty, [], static c => c.ScatterObservablesWithTimeStamp)
        && Keeps(chart, LiveChart.ScatterWithPointsProperty, new(SeriesName, Values, Values, 0), static c => c.ScatterWithPoints)
        && Keeps(chart, LiveChart.YAxisNameProperty, new(AxisNames, AxisColors), static c => c.YAxisName)
        && Keeps(chart, LiveChart.ControlMenuProperty, [], static c => c.ControlMenu);

    /// <summary>Sets a styled property and reads the matching setting.</summary>
    /// <typeparam name="T">The type of the styled property.</typeparam>
    /// <typeparam name="TRead">The type of the setting.</typeparam>
    /// <param name="chart">The chart.</param>
    /// <param name="property">The styled property.</param>
    /// <param name="value">The value.</param>
    /// <param name="read">Reads the setting.</param>
    /// <returns>Whether the setting is the value.</returns>
    private static bool Keeps<T, TRead>(LiveChart chart, StyledProperty<T> property, T value, Func<LiveChart, TRead> read)
    {
        _ = chart.SetValue(property, value);
        return Equals(read(chart), value);
    }

    /// <summary>Makes the data source that a kind of assignment takes.</summary>
    /// <param name="type">The kind.</param>
    /// <returns>The source holding one series.</returns>
    private static object SourceFor(UserPlotType type)
    {
        var signal = new Signal<PlotSeriesPoints>();
        return type switch
        {
            UserPlotType.SignalEnumObsTicks => new LiveChart.SignalEnumObsTicks([signal]),
            UserPlotType.DataLoggerEnumObsPoints => new LiveChart.DataLoggerEnumObsPoints([new Signal<CappedSeriesValues>()]),
            UserPlotType.SignalXYTimestamp => new LiveChart.SignalXYTimestamp(new PlotSeriesPoints(SeriesName, Values, Values, 0)),
            UserPlotType.SignalXYPoints => new LiveChart.SignalXYPoints(new PlotSeriesPoints(SeriesName, Values, Values, 0)),
            UserPlotType.SignalXYEnumPoints => new LiveChart.SignalXYEnumPoints([new PlotSeriesPoints(SeriesName, Values, Values, 0)]),
            UserPlotType.StreamerEnumObsPoints => new LiveChart.StreamerEnumObsPoints([signal]),
            UserPlotType.ScatterEnumObsPoints => new LiveChart.ScatterEnumObsPoints([signal]),
            _ => new LiveChart.ScatterPoints(new PlotSeriesPoints(SeriesName, Values, Values, 0)),
        };
    }

    /// <summary>Shows a chart in a window.</summary>
    /// <param name="chart">The chart.</param>
    /// <returns>The window.</returns>
    private static Window Show(LiveChart chart)
    {
        var window = new Window { Content = chart, Width = WindowWidth, Height = Largest };
        window.Show();
        Settle(window);
        return window;
    }

    /// <summary>Runs queued work and lays the window out.</summary>
    /// <param name="window">The window.</param>
    private static void Settle(Window window)
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
    }

    /// <summary>Waits for the right legend to list a series, which it hears of from another thread.</summary>
    /// <param name="chart">The chart.</param>
    /// <param name="window">The window.</param>
    /// <returns>The middle of the first series name, in the window.</returns>
    /// <exception cref="InvalidOperationException">The legend shows no series within five seconds.</exception>
    private static async Task<Point> WaitForLegendText(LiveChart chart, Window window)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(TimeoutSeconds));
        using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(1));
        while (!timeout.IsCancellationRequested)
        {
            Settle(window);
            foreach (var visual in chart.RightLegendViewer.GetVisualDescendants())
            {
                if (visual is TextBlock { DataContext: IPlottableUI, Bounds.Width: > 0 } text)
                {
                    return text.TranslatePoint(new Rect(text.Bounds.Size).Center, window)!.Value;
                }
            }

            _ = await timer.WaitForNextTickAsync(CancellationToken.None);
        }

        throw new InvalidOperationException("The legend shows no series.");
    }
}
