// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Checks how the lines of a live chart take new data, and how a chart is cleared.</summary>
public sealed partial class LiveChartTests
{
    /// <summary>The number of points kept by a line with a limit.</summary>
    private const int Limit = 2;

    /// <summary>The vertical positions.</summary>
    private static readonly double[] YsForLiveChartLine = [10, 20, 30];

    /// <summary>Checks a signal puts late points in order, and keeps the first of two points at one position.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task Signal_SortsPointsAndSkipsRepeats()
    {
        using var data = new Signal<PlotSeriesPoints>();
        using var pointer = new Signal<Coordinates>();
        using var line = new SignalUI(new(), data, pointer, LineColor, new SignalUIOptions { Ticks = false });
        data.OnNext(new(LineName, [Xs[^1], Xs[0], Xs[0]], [YsForLiveChartLine[^1], YsForLiveChartLine[0], YsForLiveChartLine[1]], 0));
        data.OnNext(new(LineName, [Xs[^1]], [YsForLiveChartLine[1]], 0));
        var points = line.PlotLine!.Data.Coordinates.ToArray();

        await Assert.That(points.SequenceEqual([new Coordinates(Xs[0], YsForLiveChartLine[0]), new Coordinates(Xs[^1], YsForLiveChartLine[^1])])).IsTrue();
    }

    /// <summary>Checks a signal with a limit keeps its newest points, and an emptied signal takes old positions again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task Signal_KeepsTheNewestPoints()
    {
        using var data = new Signal<PlotSeriesPoints>();
        using var pointer = new Signal<Coordinates>();
        var options = new SignalUIOptions { Ticks = false, FixedPoints = Observable.Return(true), NumberPointsPlotted = Observable.Return(Limit) };
        using var line = new SignalUI(new(), data, pointer, LineColor, options);
        data.OnNext(new(LineName, Xs, YsForLiveChartLine, 0));
        var first = line.PlotLine!.Data.Coordinates.ToArray();
        line.ClearData();
        data.OnNext(new(LineName, Xs, YsForLiveChartLine, 0));
        var (kept, afterClear) = new FirstAndCount(first, line.PlotLine.Data.Coordinates.Count);

        await Assert.That(kept.SequenceEqual([new Coordinates(Xs[1], YsForLiveChartLine[1]), new Coordinates(Xs[^1], YsForLiveChartLine[^1])])).IsTrue();
        await Assert.That(afterClear).IsEqualTo(Limit);
    }

    /// <summary>Checks the pointer marks the nearest point, and does nothing while there are no points.</summary>
    /// <param name="pointerX">The horizontal position of the pointer.</param>
    /// <param name="nearest">The index of the nearest point.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    [Arguments(-5, 0)]
    [Arguments(2.2, 1)]
    [Arguments(99, 2)]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task Pointer_MarksTheNearestPointOfAGrowingSignal(double pointerX, int nearest)
    {
        using var data = new Signal<PlotSeriesPoints>();
        using var pointer = new Signal<Coordinates>();
        using var line = new SignalUI(new(), data, pointer, LineColor, new SignalUIOptions { Ticks = false });
        pointer.OnNext(new(pointerX, 0));
        var before = line.ChartSettings.Marker!.Position;
        data.OnNext(new(LineName, Xs, YsForLiveChartLine, 0));
        pointer.OnNext(new(pointerX, 0));
        var observed = new PointerMarksTheNearestPointBeforeObservation(before, line.ChartSettings.Marker.Position, line.ChartSettings.Crosshair!.Position, line.ChartSettings.MarkerText!.LabelText);

        Coordinates expected = new(Xs[nearest], YsForLiveChartLine[nearest]);
        await Assert.That(observed.Before).IsNotEqualTo(expected);
        await Assert.That(observed.Position).IsEqualTo(expected);
        await Assert.That(observed.Cross).IsEqualTo(expected);
        await Assert.That(observed.Text).IsEqualTo($"{YsForLiveChartLine[nearest]:0.##}\n{Xs[nearest]:0.##}");
    }

    /// <summary>Checks a data logger takes only its name from data that has positions.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task Logger_TakesOnlyTheNameFromDataWithPositions()
    {
        using var data = new Signal<PlotSeriesPoints>();
        using var line = new DataLoggerUI(new(), data, LineColor);
        data.OnNext(new(LineName, Xs, YsForLiveChartLine, 0));
        var (count, name) = new CountAndItemName(line.PlotLine!.Data.Coordinates.Count, line.ChartSettings.ItemName);

        await Assert.That(name).IsEqualTo(LineName);
        await Assert.That(count).IsEqualTo(0);
    }

    /// <summary>Checks a paused data logger drops new values, and takes values again once it is resumed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task PausedLogger_DropsNewValues()
    {
        using var data = new Signal<CappedSeriesValues>();
        using var line = new DataLoggerUI(new(), data, LineColor);
        data.OnNext(new(LineName, [YsForLiveChartLine[0]], 0, YsForLiveChartLine.Length));
        line.ChartSettings.IsPaused = true;
        data.OnNext(new(LineName, [YsForLiveChartLine[1]], 0, YsForLiveChartLine.Length));
        var before = Array.ConvertAll(line.PlotLine!.Data.Coordinates.ToArray(), static point => point.Y);
        line.ChartSettings.IsPaused = false;
        data.OnNext(new(LineName, [YsForLiveChartLine[^1]], 0, YsForLiveChartLine.Length));
        var (paused, resumed) = new PausedLoggerDropsNewValuesObservation(before, Array.ConvertAll(line.PlotLine.Data.Coordinates.ToArray(), static point => point.Y));

        await Assert.That(paused.SequenceEqual([YsForLiveChartLine[0]])).IsTrue();
        await Assert.That(resumed.SequenceEqual([YsForLiveChartLine[0], YsForLiveChartLine[^1]])).IsTrue();
    }

    /// <summary>Checks a paused scatter line keeps its points and axis limits, and takes points again once it is resumed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task PausedScatter_KeepsItsPointsAndLimits()
    {
        using var data = new Signal<PlotSeriesPoints>();
        using var line = new ScatterUI(new(), data, LineColor);
        data.OnNext(new(LineName, [Xs[0]], [YsForLiveChartLine[0]], 0));
        var limits = line.Plot.Plot.Axes.GetLimits();
        line.ChartSettings.IsPaused = true;
        data.OnNext(new(LineName, Xs, YsForLiveChartLine, 0));
        var paused = line.PlotLine!.Data.GetScatterPoints().Count;
        var isSameView = line.Plot.Plot.Axes.GetLimits().Equals(limits);
        line.ChartSettings.IsPaused = false;
        data.OnNext(new(LineName, Xs, YsForLiveChartLine, 0));
        var observed = new PausedIsSameViewAndResumed(paused, isSameView, line.PlotLine.Data.GetScatterPoints().Count);

        await Assert.That(observed.Paused).IsEqualTo(1);
        await Assert.That(observed.IsSameView).IsTrue();
        await Assert.That(observed.Resumed).IsEqualTo(Xs.Length);
    }

    /// <summary>Checks a data logger keeps its newest values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task Logger_KeepsTheNewestValues()
    {
        using var data = new Signal<CappedSeriesValues>();
        using var line = new DataLoggerUI(new(), data, LineColor);
        data.OnNext(new(LineName, YsForLiveChartLine, 0, Limit));
        data.OnNext(new(LineName, [YsForLiveChartLine[0]], 0, Limit));
        data.OnNext(new(LineName, YsForLiveChartLine, 0, 0));
        var values = Array.ConvertAll(line.PlotLine!.Data.Coordinates.ToArray(), static point => point.Y);

        await Assert.That(values.SequenceEqual([YsForLiveChartLine[^1], YsForLiveChartLine[0]])).IsTrue();
    }

    /// <summary>Checks axis lines are drawn once on the chart's axes, and clearing removes them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task AxisLines_AreDrawnOnceAndCleared()
    {
        using var host = new ChartHost();
        var model = host.Model;
        var plot = model.Control;
        var item = new AxisLinesUI(plot, 1, LinePattern.Dashed);
        var line = item.AxisLine!;
        model.AxisLinesUI.Add(item);
        model.InitializeAxisLines();
        var count = plot.Plot.PlottableList.FindAll(plottable => ReferenceEquals(plottable, line)).Count;
        var usesAxes = ReferenceEquals(line.Axes.XAxis, model.XAxis1) && ReferenceEquals(line.Axes.YAxis, model.YAxisList[0]);
        model.ClearAxisLines();
        var (drawn, isOnAxes, cleared, left) = new AxisLinesAreDrawnOnceAndClearedObservation(count, usesAxes, !plot.Plot.PlottableList.Contains(line), model.AxisLinesUI.Count);

        await Assert.That(drawn).IsEqualTo(1);
        await Assert.That(isOnAxes).IsTrue();
        await Assert.That(cleared).IsTrue();
        await Assert.That(left).IsEqualTo(0);
    }

    /// <summary>Checks clearing a chart removes its lines, menu and labels, and a manual range is shown on every vertical axis.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task Clear_EmptiesTheChart()
    {
        const double ManualMaximum = 100;
        using var host = new ChartHost();
        var chart = host.Chart;
        var model = host.Model;
        var plot = model.Control.Plot;
        chart.ScatterWithPoints = new(LineName, Xs, YsForLiveChartLine, 0);
        model.LabelCollection.Add(new(plot.Add.Marker(1, 1), plot.Add.Text("Note", 1, 1)));
        model.ManualScaleY();
        var isManual = model.YAxisList.TrueForAll(static axis => axis.Min <= 0 && axis.Max >= ManualMaximum);
        model.ClearContent();
        var observed = new ClearEmptiesTheChartObservation(isManual, plot.PlottableList.Count, model.PlotLinesCollectionUI.Count, model.ControlMenu.Count, model.LabelCollection.Count);

        await Assert.That(observed.IsManual).IsTrue();
        await Assert.That(observed.Count + observed.Lines + observed.Menu + observed.Labels).IsEqualTo(0);
    }
}
