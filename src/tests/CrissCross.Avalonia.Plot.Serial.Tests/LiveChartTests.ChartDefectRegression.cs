// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.Shared.Tests;

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Keeps defects of the Avalonia chart from coming back.</summary>
public sealed partial class LiveChartTests
{
    /// <summary>The name of a line.</summary>
    private const string LineName = "Speed";

    /// <summary>A line color.</summary>
    private const string Red = "#FF0000";

    /// <summary>Another line color.</summary>
    private const string Lime = "#00FF00";

    /// <summary>The number of series in the menu after a second one is given.</summary>
    private const int Second = 2;

    /// <summary>An X value between points already plotted.</summary>
    private const double Late = 2.5;

    /// <summary>An X value after every plotted point.</summary>
    private const double Next = 4;

    /// <summary>The horizontal positions.</summary>
    private static readonly double[] Xs = [1, 2, 3];

    /// <summary>The vertical positions.</summary>
    private static readonly double[] Ys = [10, 20, 30];

    /// <summary>The alpha of each kind of series when it can be seen.</summary>
    private static readonly byte[] Opaque = [byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue];

    /// <summary>Checks every kind of series given a color by name can be seen.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task NamedSeriesColor_IsVisible()
    {
        const string SeriesColorName = "Green";
        using var scatterData = new Signal<PlotSeriesPoints>();
        using var signalData = new Signal<PlotSeriesPoints>();
        using var loggerData = new Signal<CappedSeriesValues>();
        using var streamerData = new Signal<PlotSeriesPoints>();
        using var pointer = new Signal<Coordinates>();
        using var scatter = new ScatterUI(new(), scatterData, SeriesColorName);
        using var signal = new SignalUI(new(), signalData, pointer, SeriesColorName);
        using var logger = new DataLoggerUI(new(), loggerData, SeriesColorName);
        using var streamer = new StreamerUI(new(), streamerData, 1, 1, Ys.Length, SeriesColorName);
        using var signalXy = new SignalXY_UI(new(), new PlotSeriesPoints(LineName, Xs, Ys, 0), SeriesColorName);
        byte[] found =
        [
            scatter.PlotLine!.MarkerStyle.FillColor.A,
            signal.PlotLine!.Color.A,
            logger.PlotLine!.Color.A,
            streamer.PlotLine!.Color.A,
            signalXy.PlotLine!.MarkerStyle.FillColor.A,
        ];

        await Assert.That(found).IsEquivalentTo(Opaque);
    }

    /// <summary>Checks the settings of a scatter series still change it after new data replaces its plot item.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task ScatterSettings_ApplyAfterNewData()
    {
        using var data = new Signal<PlotSeriesPoints>();
        using var line = new ScatterUI(new(), data, Red);
        data.OnNext(new(LineName, Xs, Ys, 0));
        line.ChartSettings.Color = Lime;
        line.ChartSettings.IsChecked = false;
        var hidden = new HiddenReplacedAndShownIsVisibleAndFillColor(line.PlotLine!.IsVisible, line.PlotLine.MarkerStyle.FillColor);
        data.OnNext(new(LineName, Xs, Ys, 0));
        var replaced = new HiddenReplacedAndShownIsVisibleAndFillColor(line.PlotLine.IsVisible, line.PlotLine.MarkerStyle.FillColor);
        line.ChartSettings.IsChecked = true;
        var observed = new HiddenReplacedAndShown(hidden, replaced, line.PlotLine.IsVisible);

        var expected = new HiddenReplacedAndShownIsVisibleAndFillColor(false, CrissCross.Plot.Color.FromHex(Lime));
        await Assert.That(observed.Hidden).IsEqualTo(expected);
        await Assert.That(observed.Replaced).IsEqualTo(expected);
        await Assert.That(observed.Shown).IsTrue();
    }

    /// <summary>Checks an axis number sent after the data still moves the line that is drawn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task AxisChangeAfterData_MovesTheDrawnLine()
    {
        using var host = new ChartHost();
        using var data = new Signal<PlotSeriesPoints>();
        host.Model.InitializeLinesForScatterObservablesPoints([data]);
        data.OnNext(new(LineName, Xs, Ys, 0));
        data.OnNext(new(LineName, Xs, Ys, 1));
        data.OnNext(new(LineName, Xs, Ys, 1));
        var line = (ScatterUI)host.Model.PlotLinesCollectionUI[0];
        var isOnSecondAxis = ReferenceEquals(line.PlotLine!.Axes.YAxis, host.Model.YAxisList[1]);

        await Assert.That(isOnSecondAxis).IsTrue();
    }

    /// <summary>Checks too few Y values are refused and leave the series as it was.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task ScatterWithTooFewValues_KeepsItsPoints()
    {
        using var line = new ScatterUI(new(), new PlotSeriesPoints(LineName, Xs, Ys, 0), Red);
        var before = line.PlotLine;
        var refused = false;
        try
        {
            line.InsertData(Xs, [1]);
        }
        catch (ArgumentOutOfRangeException)
        {
            refused = true;
        }

        var observed = new RefusedAndIsKept(refused, line.Plot.Plot.PlottableList.Contains(before!));

        await Assert.That(observed).IsEqualTo(new(true, true));
    }

    /// <summary>Checks a second series does not close the settings of the first one in the menu.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task ControlMenu_KeepsSettingsThatAreGivenAgain()
    {
        using var host = new ChartHost();
        using var first = new ChartObjects(LineName);
        using var second = new ChartObjects(LineName);
        host.Model.InitializeControlMenu([first]);
        host.Model.InitializeControlMenu([first, second]);
        var observed = new IsDisposedAndCount(first.IsDisposed, host.Model.ControlMenu.Count);

        await Assert.That(observed).IsEqualTo(new(false, Second));
    }

    /// <summary>Checks the chart shows the control menu of its view model.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    [Cultures]
    public async Task ControlMenu_IsTheViewModelMenu()
    {
        using var host = new ChartHost();
        var same = ReferenceEquals(host.Chart.ControlMenu, host.Model.ControlMenu);

        await Assert.That(same).IsTrue();
    }

    /// <summary>Checks a cleared chart no longer lists the settings of its old series.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task ClearContent_EmptiesTheChartObjects()
    {
        using var host = new ChartHost();
        host.Model.InitializeLinesForSignalPoints(new PlotSeriesPoints(LineName, Xs, Ys, 0));
        var before = host.Model.ChartObjectsCollection.Count;
        host.Model.ClearContent();
        var counts = new BeforeAndCount(before, host.Model.ChartObjectsCollection.Count);

        await Assert.That(counts).IsEqualTo(new(1, 0));
    }

    /// <summary>Checks a fixed scatter series on an axis that does not exist adds nothing to the plot.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task ScatterOnUnknownAxis_AddsNothing()
    {
        using var host = new ChartHost();
        var before = host.Model.Control.Plot.PlottableList.Count;
        var refused = false;
        try
        {
            host.Model.InitializeLinesForScatterPoints(new(LineName, Xs, Ys, -1));
        }
        catch (ArgumentOutOfRangeException)
        {
            refused = true;
        }

        var observed = new RefusedAndAdded(refused, host.Model.Control.Plot.PlottableList.Count - before);

        await Assert.That(observed).IsEqualTo(new(true, 0));
    }

    /// <summary>Checks a generic series on an axis that does not exist adds nothing to the plot.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task SeriesOnUnknownAxis_AddsNothing()
    {
        using var host = new ChartHost();
        host.Model.ClearContent();
        var before = host.Model.Control.Plot.PlottableList.Count;
        var refused = false;
        try
        {
            host.Model.InitializeLinesForSignalPoints(new PlotSeriesPoints(LineName, Xs, Ys, -1));
        }
        catch (ArgumentOutOfRangeException)
        {
            refused = true;
        }

        var observed = new RefusedAndAdded(refused, host.Model.Control.Plot.PlottableList.Count - before);

        await Assert.That(observed).IsEqualTo(new(true, 0));
    }

    /// <summary>Checks looking for a line under the pointer works on a chart without vertical axes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task LineUnderMouse_WithoutVerticalAxes_IsNull()
    {
        using var host = new ChartHost();
        host.Model.YAxesSetup(new([], []));
        var found = host.Model.GetLineUnderMouse(1, 1) is not null;

        await Assert.That(found).IsFalse();
    }

    /// <summary>Checks a negative number of points empties a limited signal instead of failing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    [Cultures]
    public async Task SignalWithNegativeLimit_KeepsNoPoints()
    {
        using var data = new Signal<PlotSeriesPoints>();
        using var pointer = new Signal<Coordinates>();
        var options = new SignalUIOptions { Ticks = false, FixedPoints = Observable.Return(true), NumberPointsPlotted = Observable.Return(-1) };
        using var line = new SignalUI(new(), data, pointer, Red, options);
        data.OnNext(new(LineName, Xs, Ys, 0));
        var count = line.PlotLine!.Data.Coordinates.Count;

        await Assert.That(count).IsEqualTo(0);
    }

    /// <summary>Checks a point older than the newest plotted one is dropped and the rest of its batch is kept.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    [Cultures]
    public async Task SignalWithALatePoint_KeepsTheRestOfTheBatch()
    {
        using var data = new Signal<PlotSeriesPoints>();
        using var pointer = new Signal<Coordinates>();
        var options = new SignalUIOptions { Ticks = false };
        using var line = new SignalUI(new(), data, pointer, Red, options);
        data.OnNext(new(LineName, Xs, Ys, 0));
        data.OnNext(new(LineName, [Late, Next], [Late, Next], 0));
        var coordinates = line.PlotLine!.Data.Coordinates;
        var result = new double[coordinates.Count];
        for (var i = 0; i < result.Length; i++)
        {
            result[i] = coordinates[i].X;
        }

        await Assert.That(result).IsEquivalentTo(new[] { Xs[0], Xs[1], Xs[2], Next });
    }
}
