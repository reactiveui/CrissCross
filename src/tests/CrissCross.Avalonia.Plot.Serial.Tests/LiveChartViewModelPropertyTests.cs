// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using CrissCross.Plot;
using CrissCross.Plot.Shared.Tests;
using CsCheck;
#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Properties of the chart model.</summary>
[TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
public sealed class LiveChartViewModelPropertyTests
{
    /// <summary>The number of random runs, each of which builds a chart.</summary>
    private const int Iterations = 40;

    /// <summary>The number of vertical axes of a new chart, or more.</summary>
    private const int MostAxes = 3;

    /// <summary>The size of the rendered image.</summary>
    private const int ImageSize = 200;

    /// <summary>The position of the middle of the image.</summary>
    private const float Middle = 100;

    /// <summary>Halfway from an edge to the middle.</summary>
    private const float Quarter = 50;

    /// <summary>The name of a series.</summary>
    private const string SeriesName = "Series";

    /// <summary>A way of adding series.</summary>
    private enum Way
    {
        /// <summary>Observable scatter lines with dates.</summary>
        DatedScatter = 0,

        /// <summary>Observable scatter lines.</summary>
        Scatter = 1,

        /// <summary>Observable signal lines.</summary>
        Signal = 2,

        /// <summary>Observable data logger lines.</summary>
        Logger = 3,

        /// <summary>One fixed dated signal.</summary>
        OneDatedSignal = 4,

        /// <summary>Fixed signals.</summary>
        Signals = 5,

        /// <summary>Observable streamer lines.</summary>
        Streamer = 6,

        /// <summary>Fixed scatter lines added one at a time.</summary>
        FixedScatter = 7,

        /// <summary>One fixed signal.</summary>
        OneSignal = 8,

        /// <summary>The generic method.</summary>
        Generic = 9,
    }

    /// <summary>Checks a series added after the point window was set takes it, though the same window is set again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SeriesAddedLater_TakesThePointWindow()
    {
        const int Window = 2;
        double[] point = [1];
        using var view = new LiveChartViewModel(new Grid());
        view.NumberPointsPlotted = Window;
        view.UseFixedNumberOfPoints = true;
        view.InitializeLinesForScatterPoints(new("series", point, point, 0));
        view.NumberPointsPlotted = Window;
        var line = view.PlotLinesCollectionUI[0];
        var taken = new NumberPointsPlottedAndUseFixedNumberOfPoints(line.NumberPointsPlotted, line.UseFixedNumberOfPoints);

        await Assert.That(taken).IsEqualTo(new(Window, true));
    }

    /// <summary>Verifies each way of adding series makes one per source, on the requested axis.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InitializeMethods_AddOneSeriesEach() =>
        await Assert.That(static () => Gen.Select(Gen.Enum<Way>(), Gen.Int[1, MostAxes], Drawn.Of).Sample(
            static (way, count) =>
            {
                using var host = new ChartHost();
                var model = host.Model;
                model.NumberPointsPlotted = count;
                if (way is Way.DatedScatter or Way.Scatter or Way.Signal or Way.Logger or Way.Streamer)
                {
                    InitializeObservables(model, way, count);
                }
                else
                {
                    InitializeValues(model, way, count);
                }

                var expected = way is Way.OneDatedSignal or Way.OneSignal ? 1 : count;
                return QueuedWork.Run(model.PlotLinesCollectionUI.Count == expected && model.ChartObjectsCollection.Count == expected);
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies a generic series falls back to the first axis, and an unsupported element is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InitializeGenericPlotLines_ChecksItsElements()
    {
        using var host = new ChartHost();
        var model = host.Model;
        double[] values = [1, 2];
        model.InitializeGenericPlotLines(
            new[] { values },
            static _ => "no axis",
            data => new SignalXY_UI(model.AvaPlot1vm!, new PlotSeriesPoints(SeriesName, data, data, 0), "Red"),
            false);
        var onFirst = ReferenceEquals(((SignalXY_UI)model.PlotLinesCollectionUI[0]).PlotLine!.Axes.YAxis, model.YAxisList[0]);
        var refused = false;
        try
        {
            model.InitializeGenericPlotLines(new[] { values }, static _ => 0, static _ => "not a series", false);
        }
        catch (ArgumentNullException)
        {
            refused = true;
        }

        var observed = new OnFirstAndRefused(onFirst, refused);

        await Assert.That(observed).IsEqualTo(new(true, true));
    }

    /// <summary>Verifies every clear method empties what it names, whether or not it holds anything.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClearMethods_EmptyTheirCollections()
    {
        using var host = new ChartHost();
        var model = host.Model;
        var plot = model.AvaPlot1vm!;
        model.ClearAxisCrosshairs();
        model.ClearAxisLines();
        model.ClearLabels();
        model.InitializeAxisLines();
        model.InitializeControlMenu(null);
        model.AddCrosshair();
        var line = new AxisLinesUI(plot, 1, LinePattern.Solid);
        model.AxisLinesUI.Add(line);
        plot.Plot.Clear();
        model.InitializeAxisLines();
        var restored = plot.Plot.PlottableList.Contains(line.AxisLine!);
        model.LabelCollection.Add(new(plot.Plot.Add.Marker(1, 1), plot.Plot.Add.Text("label", 1, 1)));
        var menu = new ChartObjects { IsCheckedCmd = ReactiveCommand.Create(static () => { }) };
        model.InitializeControlMenu([menu]);
        model.ClearAxisCrosshairs();
        model.ClearAxisLines();
        model.ClearContent();
        var emptied = model.CrosshairCollection.Count + model.AxisLinesUI.Count + model.LabelCollection.Count + model.ControlMenu.Count;
        var observed = new RestoredEmptiedAndIsDisposed(restored, emptied, menu.IsDisposed);

        await Assert.That(observed).IsEqualTo(new(true, 0, true));
    }

    /// <summary>Verifies a line under the pointer is found in either direction, and none away from them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetLineUnderMouse_FindsTheCrosshairLines()
    {
        using var host = new ChartHost();
        var model = host.Model;
        model.AddCrosshair();
        model.AddCrosshair();
        var plot = model.AvaPlot1vm!.Plot;
        plot.Axes.ContinuouslyAutoscale = false;
        _ = plot.GetImage(ImageSize, ImageSize);
        var at = plot.GetCoordinates(new(Middle, Middle), model.XAxis1, model.YAxisList[0]);
        foreach (var crosshair in model.CrosshairCollection)
        {
            crosshair.PlotLine!.Position = at;
        }

        var vertical = model.GetLineUnderMouse(Middle, Quarter);
        var horizontal = model.GetLineUnderMouse(Quarter, Middle);
        var none = model.GetLineUnderMouse(Quarter, Quarter);
        var observed = new GetLineUnderMouseFindsTheCrosshairLinesObservation(
            vertical is CrissCross.Plot.Plottables.VerticalLine,
            horizontal is CrissCross.Plot.Plottables.HorizontalLine,
            none is null);

        await Assert.That(observed).IsEqualTo(new(true, true, true));
    }

    /// <summary>Verifies the autoscale actions fit the data when the plot is drawn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AutoScaleActions_FitTheData()
    {
        using var host = new ChartHost();
        var plot = new CrissCross.Plot.Plot();
        double[] values = [1, ImageSize];
        _ = plot.Add.Scatter(values, values);
        var fitted = new bool[3];
        var actions = new[] { LiveChartViewModel.AutoScaleX(plot.Axes.Bottom), LiveChartViewModel.AutoScaleY(), LiveChartViewModel.AutoScaleAll() };
        for (var i = 0; i < actions.Length; i++)
        {
            plot.Axes.SetLimits(0, 1, 0, 1);
            plot.Axes.ContinuousAutoscaleAction = actions[i];
            plot.Axes.ContinuouslyAutoscale = true;
            _ = plot.GetImage(ImageSize, ImageSize);
            var limits = plot.Axes.GetLimits();
            fitted[i] = limits.Right >= ImageSize || limits.Top >= ImageSize;
        }

        var observed = new AutoScaleActionsFitTheDataObservation(fitted[0], fitted[1], fitted[2]);

        await Assert.That(observed).IsEqualTo(new(true, true, true));
    }

    /// <summary>Verifies the axis, theme and title members work, including on a model with no plot host or no plot.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AxisAndThemeMembers_Apply() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.String, Gen.Enum<LegendPosition>(), Drawn.Of).Sample(
            static (dateTime, title, legend) =>
            {
                using var model = new LiveChartViewModel((Grid)null!);
                model.Title = title;
                model.LegendPosition = legend;
                model.IsXAxisDateTime = dateTime;
                model.ApplyTheme(ReactivePlotTheme.Light);
                model.YAxesSetup(new(["First", "Second"], ["Red", "#0000FF"]));
                model.CreateAxisWithTimeStamp();
                model.CreateAxisWithPoints();
                model.AxisStyle();
                model.HideAllYAxis();
                model.ManualScaleY();
                var scaled = model.AvaPlot1vm!.Plot.Axes.GetLimits(model.XAxis1, model.YAxisList[0]).Bottom.CompareTo(0) == 0;
                var hidden = !model.YAxisList[0].IsVisible;
                var themed = model.CurrentTheme == ReactivePlotTheme.Light;
                model.AvaPlot1vm = null;
                model.ManualScaleY();
                model.ClearContent();
                return QueuedWork.Run(scaled && hidden && themed && string.Equals(model.Title, title, StringComparison.Ordinal) && model.LegendPosition == legend);
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies panel settings, the pointer stream, the listed series and the axis color follow the model.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PanelAndSeriesMembers_FollowTheModel() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.Bool, Gen.Int[0, MostAxes], Drawn.Of).Sample(
            static (first, second, count) =>
            {
                using var host = new ChartHost();
                var model = host.Model;
                model.CrossHairEnabled = first;
                model.LeftPanelVisibility = second;
                model.RightPropertyVisibility = true;
                _ = model.LinePropCommand.Execute().Subscribe();
                var pointer = new Signal<Coordinates>();
                model.MouseCoordinatesObservable = pointer;
                double[] values = [1];
                for (var i = 0; i < count; i++)
                {
                    model.InitializeLinesForSignalPoints(new PlotSeriesPoints(SeriesName, values, values, 0));
                }

                model.UpdateChartObjectsCollection();
                model.SetXAxisColour();
                var same = model.PlotLineItems.Count == model.PlotLinesCollectionUI.Count
                    && model.ChartObjectsCollection.Count == model.PlotLinesCollectionUI.Count
                    && model.XAxis1.FrameLineStyle.Color == Color.FromHex(model.CurrentTheme.Axis);
                return QueuedWork.Run(same
                    && model.CrossHairEnabled == first
                    && model.LeftPanelVisibility == second
                    && !model.RightPropertyVisibility
                    && ReferenceEquals(model.MouseCoordinatesObservable, pointer));
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Adds series that are fed by streams.</summary>
    /// <param name="model">The chart.</param>
    /// <param name="way">The method to use.</param>
    /// <param name="count">The number of series.</param>
    private static void InitializeObservables(LiveChartViewModel model, Way way, int count)
    {
        var signals = new IObservable<PlotSeriesPoints>[count];
        var points = new IObservable<PlotSeriesPoints>[count];
        var loggers = new IObservable<CappedSeriesValues>[count];
        for (var i = 0; i < count; i++)
        {
            signals[i] = new Signal<PlotSeriesPoints>();
            points[i] = new Signal<PlotSeriesPoints>();
            loggers[i] = new Signal<CappedSeriesValues>();
        }

        if (way == Way.DatedScatter)
        {
            model.InitializeScatterPlotLines(signals);
        }
        else if (way == Way.Scatter)
        {
            model.InitializeLinesForScatterObservablesPoints(points);
        }
        else if (way == Way.Signal)
        {
            model.InitializeSignalPlotLines(signals);
        }
        else if (way == Way.Logger)
        {
            model.InitializeDataLoggerPlotLinesWithPoints(loggers);
        }
        else
        {
            model.InitializeLinesForSignalObservablesPoints(signals, 1, 1);
        }
    }

    /// <summary>Adds series from fixed values.</summary>
    /// <param name="model">The chart.</param>
    /// <param name="way">The method to use.</param>
    /// <param name="count">The number of series.</param>
    private static void InitializeValues(LiveChartViewModel model, Way way, int count)
    {
        double[] values = [1, 2];
        var data = new PlotSeriesPoints[count];
        Array.Fill(data, new(SeriesName, values, values, 0));
        if (way == Way.OneDatedSignal)
        {
            model.InitializeSignalPlotLines(data[0]);
        }
        else if (way == Way.OneSignal)
        {
            model.InitializeLinesForSignalPoints(data[0]);
        }
        else if (way == Way.Signals)
        {
            model.InitializeLinesForSignalPoints(data);
        }
        else if (way == Way.FixedScatter)
        {
            foreach (var item in data)
            {
                model.InitializeLinesForScatterPoints(new(item.Name, values, values, item.Axis));
            }
        }
        else
        {
            model.InitializeGenericPlotLines(data, static item => item.Axis, item => new SignalXY_UI(model.AvaPlot1vm!, item, "Red"), true);
        }
    }
}
