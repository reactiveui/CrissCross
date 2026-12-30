// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot;
using CsCheck;
using Microsoft.Maui.Controls;
using SkiaSharp.Views.Maui;
#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="LiveChartViewModel"/>.</summary>
public sealed class LiveChartViewModelPropertyTests
{
    /// <summary>The largest number of plot lines of a generic chart.</summary>
    private const int MostLines = 16;

    /// <summary>The number of axes of a new chart.</summary>
    private const int AxisCount = 3;

    /// <summary>The top of a manually scaled axis.</summary>
    private const int ManualMaximum = 100;

    /// <summary>A number of samples of a streamer.</summary>
    private const int Samples = 8;

    /// <summary>Two values.</summary>
    private static readonly double[] Pair = [1, 2];

    /// <summary>The ways to fill a chart. The ways that take several sources come first.</summary>
    private enum FillKind
    {
        /// <summary>Scatter streams on a date axis.</summary>
        DatedScatter = 0,

        /// <summary>Scatter streams on a numeric axis.</summary>
        PointScatter = 1,

        /// <summary>Signal streams on a date axis.</summary>
        DatedSignal = 2,

        /// <summary>Data logger streams.</summary>
        DataLogger = 3,

        /// <summary>Streamer streams.</summary>
        Streamer = 4,

        /// <summary>Several sets of signal points.</summary>
        SignalSets = 5,

        /// <summary>One set of signal points.</summary>
        SignalSet = 6,

        /// <summary>One set of signal points on a date axis.</summary>
        DatedSignalSet = 7,

        /// <summary>One set of scatter points.</summary>
        ScatterSet = 8,
    }

    /// <summary>Gets a generator of axis names with a color for each.</summary>
    private static Gen<NameAndColor[]> AxisSettings { get; } =
        Gen.Select(PlotGenerators.Name, Gen.OneOf("#FF0000", "#00FF00", "#377eb8"), static (name, color) => new NameAndColor(name, color)).Array[0, AxisCount + 1];

    /// <summary>Checks a series added after the point window was set takes it, though the same window is set again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SeriesAddedLater_TakesThePointWindow()
    {
        const int Window = 2;
        double[] point = [1];
        using var view = new LiveChartViewModel(null);
        view.NumberPointsPlotted = Window;
        view.UseFixedNumberOfPoints = true;
        view.InitializeLinesForScatterPoints(new("series", point, point, 0));
        view.NumberPointsPlotted = Window;
        var line = view.PlotLinesCollectionUI[0];
        var taken = new SeriesAddedLaterTakesThePointWindowNumberPointsPlottedAndUseFixedNumberOfPoints(line.NumberPointsPlotted, line.UseFixedNumberOfPoints);

        await Assert.That(taken).IsEqualTo(new(Window, true));
    }

    /// <summary>Checks every way of filling a chart makes a line for each source, on the wanted axis type.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InitializeMethods_MakeALineForEachSource() =>
        await Assert.That(static () => Gen.Select(Gen.Enum<FillKind>(), Gen.Int[0, MostLines + AxisCount], Gen.Int[0, AxisCount - 1], Drawn.Of).Sample(
            static (kind, count, axis) =>
            {
                using var chart = new LiveChartViewModel(null);
                var isDate = Fill(chart, kind, count, axis);
                var expected = kind <= FillKind.SignalSets ? Math.Min(count, MostLines) : 1;
                return chart.PlotLinesCollectionUI.Count == expected
                    && chart.ChartObjectsCollection.Count == expected
                    && chart.IsXAxisDateTime == isDate
                    && (expected == 0 || chart.YAxisList[axis].IsVisible);
            },
            iter: PlotGenerators.ChartIterations * AxisCount * AxisCount,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks a line follows the axis that its source sends, and stops when the chart is cleared.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SourceAxis_MovesTheLine() =>
        await Assert.That(static () => Gen.Int[0, AxisCount - 1].Array[1, Samples].Sample(
            static axes =>
            {
                using var data = new Signal<PlotSeriesPoints>();
                using var chart = new LiveChartViewModel(null);
                chart.InitializeLinesForScatterObservablesPoints([data]);
                var series = (ScatterUI)chart.PlotLinesCollectionUI[0];
                foreach (var axis in axes)
                {
                    data.OnNext(new(PlotGenerators.Series, Pair, Pair, axis));

                    // The line that moves must be the one on the plot.
                    var drawn = Array.Find(PlotGenerators.ItemsOf(chart.MauiPlot1vm!), static item => item is CrissCross.Plot.Plottables.Scatter)!;
                    if (!ReferenceEquals(drawn, series.PlotLine) || !ReferenceEquals(drawn.Axes.YAxis, chart.YAxisList[axis]))
                    {
                        return false;
                    }
                }

                chart.ClearContent();
                return chart.PlotLinesCollectionUI.Count == 0 && chart.ChartObjectsCollection.Count == 0;
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks new axes replace the old ones, keep the lines and can be scaled and hidden.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task YAxesSetup_ReplacesTheAxes() =>
        await Assert.That(static () => AxisSettings.Sample(
            static settings =>
            {
                using var chart = new LiveChartViewModel(null);
                chart.InitializeLinesForScatterPoints(new(PlotGenerators.Series, Pair, Pair, AxisCount - 1));
                var line = ((ScatterUI)chart.PlotLinesCollectionUI[0]).PlotLine!;
                var names = Array.ConvertAll(settings, static item => item.Name);
                chart.YAxesSetup(new(names, Array.ConvertAll(settings, static item => item.Color)));
                chart.ManualScaleY();
                var isScaled = chart.YAxisList.TrueForAll(static axis => PlotGenerators.IsNear(axis.Min, 0) && PlotGenerators.IsNear(axis.Max, ManualMaximum));
                var isKept = chart.YAxisList.Count == 0 || chart.YAxisList.Contains(line.Axes.YAxis!);
                chart.HideAllYAxis();
                _ = chart.GetLineUnderMouse(0, 0);
                chart.AddCrosshair();
                var crosshair = chart.CrosshairCollection[0].PlotLine!;
                return chart.YAxisList.Count == names.Length
                    && PlotGenerators.Matches(chart.YAxisList.ConvertAll(static axis => axis.Label.Text), names)
                    && isScaled
                    && isKept
                    && chart.YAxisList.TrueForAll(static axis => !axis.IsVisible)
                    && crosshair.HorizontalLine.Axes.YAxis is not null;
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks the automatic scaling actions fit the data.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AutoScaleActions_FitTheData() =>
        await Assert.That(static () => PlotGenerators.Points.Sample(
            static points =>
            {
                using var chart = new LiveChartViewModel(null);
                var x = PlotGenerators.XsOf(points);
                var y = PlotGenerators.YsOf(points);
                chart.InitializeLinesForScatterPoints(new(PlotGenerators.Series, x, y, 0));
                var plot = chart.MauiPlot1vm!.Plot;
                var yaxis = chart.YAxisList[0];
                Action<RenderPack>[] actions = [LiveChartViewModel.AutoScaleX(chart.XAxis1), LiveChartViewModel.AutoScaleY(), LiveChartViewModel.AutoScaleAll()];
                foreach (var action in actions)
                {
                    plot.Axes.ContinuouslyAutoscale = true;
                    plot.Axes.ContinuousAutoscaleAction = action;
                    PlotGenerators.Draw(chart.MauiPlot1vm!);
                }

                return chart.XAxis1.Min <= PlotGenerators.Smallest(x) && chart.XAxis1.Max >= PlotGenerators.Largest(x)
                    && yaxis.Min <= PlotGenerators.Smallest(y) && yaxis.Max >= PlotGenerators.Largest(y);
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks automatic scaling gives every axis of an empty chart a usable range.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AutoScaleAll_GivesEveryAxisAUsableRange()
    {
        using var chart = new LiveChartViewModel(null);
        var plot = chart.MauiPlot1vm!.Plot;
        plot.Axes.ContinuouslyAutoscale = true;
        plot.Axes.ContinuousAutoscaleAction = LiveChartViewModel.AutoScaleAll();
        PlotGenerators.Draw(chart.MauiPlot1vm!);
        PlotGenerators.Draw(chart.MauiPlot1vm!);
        var usable = chart.YAxisList.TrueForAll(static axis => double.IsFinite(axis.Max - axis.Min));

        await Assert.That(usable).IsTrue();
    }

    /// <summary>Checks a theme colors the plot.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplyTheme_ColorsThePlot() =>
        await Assert.That(static () => Gen.OneOf(ReactivePlotTheme.Dark, ReactivePlotTheme.Light).Array[1, AxisCount].Sample(
            static themes =>
            {
                using var chart = new LiveChartViewModel(null);
                foreach (var theme in themes)
                {
                    chart.ApplyTheme(theme);
                }

                var last = themes[^1];
                var plot = chart.MauiPlot1vm!.Plot;
                chart.SetXAxisColour();
                return chart.CurrentTheme == last
                    && plot.FigureBackground.Color.Equals(CrissCross.Plot.Color.FromHex(last.FigureBackground))
                    && plot.DataBackground.Color.Equals(CrissCross.Plot.Color.FromHex(last.DataBackground))
                    && chart.XAxis1.TickLabelStyle.ForeColor.Equals(CrissCross.Plot.Color.FromHex(last.Axis));
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks switching the X axis moves the items to the new axis of the right type.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task XAxisSwitches_KeepTheItems() =>
        await Assert.That(static () => Gen.Bool.Array[1, Samples].Sample(
            static switches =>
            {
                using var chart = new LiveChartViewModel(null);
                chart.InitializeLinesForScatterPoints(new(PlotGenerators.Series, Pair, Pair, 0));
                var line = ((ScatterUI)chart.PlotLinesCollectionUI[0]).PlotLine!;
                line.Axes.XAxis = chart.XAxis1;
                foreach (var isDate in switches)
                {
                    if (isDate)
                    {
                        chart.CreateAxisWithTimeStamp();
                    }
                    else
                    {
                        chart.CreateAxisWithPoints();
                    }

                    if (chart.IsXAxisDateTime != isDate || !ReferenceEquals(line.Axes.XAxis, chart.XAxis1))
                    {
                        return false;
                    }
                }

                chart.AxisStyle();
                return !chart.XAxis1.TickLabelStyle.IsVisible && PlotGenerators.IsNear(chart.XAxis1.MajorTickStyle.Length, 0);
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks crosshairs can be found under the mouse, dragged axes and removed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Crosshairs_AreFoundAndCleared() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, AxisCount], Gen.Int[0, PlotGenerators.Size], Gen.Int[0, PlotGenerators.Size], Drawn.Of).Sample(
            static (count, x, y) =>
            {
                using var chart = new LiveChartViewModel(null);
                chart.CreateAxisWithPoints();
                for (var i = 0; i < count; i++)
                {
                    chart.AddCrosshair();
                }

                PlotGenerators.Draw(chart.MauiPlot1vm!);
                var plot = chart.MauiPlot1vm!.Plot;
                var isFound = true;
                if (count > 0)
                {
                    var crosshair = chart.CrosshairCollection[0].PlotLine!;
                    Coordinates crossing = new(crosshair.VerticalLine.Position, crosshair.HorizontalLine.Position);
                    var at = plot.GetPixel(crossing, chart.XAxis1, chart.FirstYAxis);
                    isFound = chart.GetLineUnderMouse(at.X, at.Y) is not null;
                }

                var other = chart.GetLineUnderMouse(x, y);
                var isRight = chart.CrosshairCollection.Count == count && isFound && (count > 0 || other is null);
                chart.ClearAxisCrosshairs();
                chart.ClearAxisCrosshairs();
                return isRight && chart.CrosshairCollection.Count == 0;
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks axis lines are added back after a clear, and lines with no orientation are skipped.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AxisLines_AreAddedOnceAndCleared() =>
        await Assert.That(static () => Gen.Select(Gen.OneOf("Horizontal", "Vertical", "Diagonal").Array[0, AxisCount], Gen.Bool, Drawn.Of).Sample(
            static (orientations, isCleared) =>
            {
                using var chart = new LiveChartViewModel(null);
                var plot = chart.MauiPlot1vm!.Plot;
                var lines = 0;
                foreach (var orientation in orientations)
                {
                    chart.AxisLinesUI.Add(new(chart.MauiPlot1vm!, 1, LinePattern.Solid, orientation));
                    lines += orientation == "Diagonal" ? 0 : 1;
                }

                if (isCleared)
                {
                    plot.Clear();
                }

                chart.InitializeAxisLines();
                chart.InitializeAxisLines();
                var isAdded = plot.PlottableList.Count == lines;
                chart.ClearAxisLines();
                chart.ClearAxisLines();
                return isAdded && plot.PlottableList.Count == 0 && chart.AxisLinesUI.Count == 0;
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks the control menu takes new items and disposes only the ones that left.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ControlMenu_TakesTheNewItems() =>
        await Assert.That(static () => Gen.Select(Gen.Bool.Array[0, AxisCount], Gen.Int[0, AxisCount], Drawn.Of).Sample(
            static (kept, added) =>
            {
                using var chart = new LiveChartViewModel(null);
                var first = Array.ConvertAll(kept, static _ => new ChartObjects());
                chart.InitializeControlMenu(first);
                List<ChartObjects> next = [];
                for (var i = 0; i < kept.Length; i++)
                {
                    if (kept[i])
                    {
                        next.Add(first[i]);
                    }
                }

                for (var i = 0; i < added; i++)
                {
                    next.Add(new());
                }

                chart.InitializeControlMenu(next);
                chart.InitializeControlMenu(null);
                var isRight = chart.ControlMenu.Count == next.Count;
                for (var i = 0; i < kept.Length; i++)
                {
                    isRight = isRight && first[i].IsDisposed != kept[i];
                }

                chart.ClearContent();
                return isRight && chart.ControlMenu.Count == 0;
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks bad arguments are rejected and leave nothing on the plot.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BadArguments_AreRejected()
    {
        Gen.OneOf(Gen.Int[int.MinValue, -1], Gen.Int[AxisCount, int.MaxValue]).Sample(
            static axis =>
            {
                using var chart = new LiveChartViewModel(null);
                var isRejected = Throws<ArgumentOutOfRangeException>(() => chart.InitializeLinesForScatterPoints(new(PlotGenerators.Series, Pair, Pair, axis)));
                return isRejected && chart.PlotLinesCollectionUI.Count == 0 && chart.MauiPlot1vm!.Plot.PlottableList.Count == 0;
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1);

        using var other = new LiveChartViewModel(null);
        var done = Throws<ArgumentNullException>(() => other.ApplyTheme(null!))
            && Throws<ArgumentNullException>(() => other.InitializeGenericPlotLines<int>(null!, static x => x, static x => x, false))
            && Throws<ArgumentNullException>(() => other.InitializeGenericPlotLines([1], null, static x => x, false))
            && Throws<ArgumentNullException>(() => other.InitializeGenericPlotLines([1], static x => x, null!, false))
            && Throws<ArgumentNullException>(() => other.InitializeGenericPlotLines([1], static x => x, static x => x, false));

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks a bad axis number in a set of points or an axis line leaves nothing new on the plot.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BadAxisNumbers_LeaveNoLineBehind() =>
        await Assert.That(() => Gen.OneOf(Gen.Int[int.MinValue, -1], Gen.Int[AxisCount, int.MaxValue]).Sample(
            static axis =>
            {
                var points = new PlotSeriesPoints((string?)PlotGenerators.Series, (IList<double>)Pair, (IList<double>?)Pair, axis);
                using var chart = new LiveChartViewModel(null);
                var plot = chart.MauiPlot1vm!.Plot;
                var isRejected = Throws<ArgumentOutOfRangeException>(() => chart.InitializeLinesForSignalPoints(points))
                    && plot.PlottableList.Count == 0
                    && Throws<ArgumentOutOfRangeException>(() => chart.InitializeSignalPlotLines(points))
                    && plot.PlottableList.Count == 0;

                using var line = new AxisLinesUI(chart.MauiPlot1vm!, 1, LinePattern.Solid) { Axis = axis };
                chart.AxisLinesUI.Add(line);
                plot.Clear();
                return isRejected
                    && Throws<ArgumentOutOfRangeException>(chart.InitializeAxisLines)
                    && plot.PlottableList.Count == 0;
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks a chart whose plot view was taken away can still be scaled, cleared and disposed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WithoutAPlotView_ScalingAndClearingDoNothing()
    {
        var chart = new LiveChartViewModel(null);
        ChartObjects item = new() { IsCheckedCmd = ReactiveCommand.Create(static () => { }) };
        chart.InitializeControlMenu([item]);
        chart.MauiPlot1vm = null;
        chart.ManualScaleY();
        chart.ClearContent();
        chart.Dispose();
        var isEmpty = chart.ControlMenu.Count == 0 && item.IsDisposed;

        await Assert.That(isEmpty).IsTrue();
    }

    /// <summary>Checks an axis source that is neither a number nor a stream uses the first axis.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnknownAxisSource_UsesTheFirstAxis()
    {
        using var chart = new LiveChartViewModel(null);
        chart.InitializeGenericPlotLines(
            [1],
            static _ => "none",
            _ => new ScatterUI(chart.MauiPlot1vm!, new PlotSeriesPoints(PlotGenerators.Series, Pair, Pair, 0), PlotGenerators.Red),
            false);
        var isFirst = ReferenceEquals(((ScatterUI)chart.PlotLinesCollectionUI[0]).PlotLine!.Axes.YAxis, chart.YAxisList[0]);

        await Assert.That(isFirst).IsTrue();
    }

    /// <summary>Checks settable properties keep their values and reach the lines.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Properties_AreKeptAndReachTheLines() =>
        await Assert.That(static () => Gen.Select(PlotGenerators.Name, Gen.Int[1, ManualMaximum], Gen.Bool, Gen.Enum<LegendPosition>(), Drawn.Of).Sample(
            static (title, points, flag, legend) =>
            {
                using var chart = new LiveChartViewModel(null);
                chart.InitializeLinesForScatterPoints(new(PlotGenerators.Series, Pair, Pair, 0));
                using var selected = new ChartObjects();
                using var coordinates = new Signal<Coordinates>();
                chart.Title = title;
                chart.NumberPointsPlotted = points;
                chart.UseFixedNumberOfPoints = flag;
                chart.LegendPosition = legend;
                chart.CrossHairEnabled = flag;
                chart.SelectedSetting = selected;
                chart.LeftPanelVisibility = flag;
                chart.MouseCoordinatesObservable = coordinates;
                chart.RightPropertyVisibility = true;
                _ = chart.LinePropCommand.Execute().Subscribe();
                var line = chart.PlotLinesCollectionUI[0];
                chart.ChartObjectsCollection.Clear();
                chart.UpdateChartObjectsCollection();
                Pixel pixel = new(points, points);
                PlotGenerators.Draw(chart.MauiPlot1vm!);
                var at = chart.MauiPlot1vm!.Plot.GetCoordinates(pixel, chart.XAxis1, chart.FirstYAxis);
                var marker = chart.MauiPlot1vm.Plot.Add.Marker(at);
                chart.LabelCollection.Add(new(marker, chart.MauiPlot1vm.Plot.Add.Text(title, at)));
                chart.ClearLabels();
                chart.ClearLabels();
                return chart.LabelCollection.Count == 0
                    && chart.ChartObjectsCollection.Count == 1
                    && chart.Title == title && line.NumberPointsPlotted == points && line.UseFixedNumberOfPoints == flag
                    && chart.LegendPosition == legend && chart.CrossHairEnabled == flag && ReferenceEquals(chart.SelectedSetting, selected)
                    && chart.LeftPanelVisibility == flag && ReferenceEquals(chart.MouseCoordinatesObservable, coordinates)
                    && !chart.RightPropertyVisibility && chart.Axes.Count == 0 && chart.SeriesSettings.Count == 0 && chart.Logger is not null;
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks a new chart takes the place of the content of its grid, and disposal empties it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_FillsTheGrid_AndDisposeEmptiesTheChart()
    {
        var grid = new Grid { Children = { new BoxView() } };
        var chart = new LiveChartViewModel(grid);
        var isShown = grid.Children.Count == 1 && ReferenceEquals(grid.Children[0], chart.MauiPlot1vm);
        chart.InitializeLinesForScatterPoints(new(PlotGenerators.Series, Pair, Pair, 0));
        chart.AxisLinesUI.Add(new(chart.MauiPlot1vm!, 1, LinePattern.Solid));
        chart.AddCrosshair();
        chart.Dispose();
        chart.Dispose();
        var done = isShown && chart.PlotLinesCollectionUI.Count == 0 && chart.ChartObjectsCollection.Count == 0
            && chart.AxisLinesUI.Count == 0 && chart.CrosshairCollection.Count == 0;

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks pointer positions are published, and a failing subscriber does not stop the chart.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PointerPositions_ArePublished() =>
        await Assert.That(() => Gen.Select(Gen.Int[0, PlotGenerators.Size], Gen.Int[0, PlotGenerators.Size], Drawn.Of).Sample(
            static (x, y) =>
            {
                using var chart = new LiveChartViewModel(null);
                PlotGenerators.Draw(chart.MauiPlot1vm!);
                Pixel pixel = new(x, y);
                var expected = chart.MauiPlot1vm!.Plot.GetCoordinates(pixel, chart.XAxis1, chart.FirstYAxis);
                Coordinates? seen = null;
                using var subscription = chart.MouseCoordinatesObservable.Subscribe(value => seen = value);
                var view = (ISKCanvasView)chart.MauiPlot1vm!;
                view.OnTouch(new(1, SKTouchAction.Moved, SKMouseButton.Left, SKTouchDeviceType.Mouse, new(x, y), false));
                using var failing = chart.MouseCoordinatesObservable.Subscribe(static _ => throw new InvalidOperationException("Subscriber failed."));
                view.OnTouch(new(1, SKTouchAction.Moved, SKMouseButton.Left, SKTouchDeviceType.Mouse, new(x, y), false));
                return seen.Equals(expected);
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Fills a chart in one of the supported ways.</summary>
    /// <param name="chart">The chart.</param>
    /// <param name="kind">The way to fill it.</param>
    /// <param name="count">The number of sources, for the ways that take several.</param>
    /// <param name="axis">The Y axis of the sources.</param>
    /// <returns>Whether the chart should show dates.</returns>
    private static bool Fill(LiveChartViewModel chart, FillKind kind, int count, int axis)
    {
        var points = new PlotSeriesPoints((string?)PlotGenerators.Series, (IList<double>)Pair, (IList<double>?)Pair, axis);
        var scatter = Many<PlotSeriesPoints>(count, new(PlotGenerators.Series, Pair, Pair, axis));
        switch (kind)
        {
            case FillKind.DatedScatter:
            {
                chart.InitializeScatterPlotLines(Many(count, points));
                return true;
            }

            case FillKind.PointScatter:
            {
                chart.InitializeLinesForScatterObservablesPoints(scatter);
                return false;
            }

            case FillKind.DatedSignal:
            {
                chart.InitializeSignalPlotLines(Many(count, points));
                return true;
            }

            case FillKind.DataLogger:
            {
                chart.InitializeDataLoggerPlotLinesWithPoints(Many<CappedSeriesValues>(count, new(PlotGenerators.Series, Pair, axis, Samples)));
                return false;
            }

            case FillKind.Streamer:
            {
                chart.InitializeLinesForSignalObservablesPoints(Many(count, points), 1, Samples);
                return false;
            }

            case FillKind.SignalSets:
            {
                var sets = new PlotSeriesPoints[count];
                Array.Fill(sets, points);
                chart.InitializeLinesForSignalPoints(sets);
                return false;
            }

            case FillKind.SignalSet:
            {
                chart.InitializeLinesForSignalPoints(points);
                return false;
            }

            case FillKind.DatedSignalSet:
            {
                chart.InitializeSignalPlotLines(points);
                return true;
            }

            default:
            {
                chart.InitializeLinesForScatterPoints(new(PlotGenerators.Series, Pair, Pair, axis));
                return true;
            }
        }
    }

    /// <summary>Gets a number of streams that each send one value.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <param name="count">The number of streams.</param>
    /// <param name="value">The value.</param>
    /// <returns>The streams.</returns>
    private static IObservable<T>[] Many<T>(int count, T value)
    {
        var sources = new IObservable<T>[count];
        for (var i = 0; i < count; i++)
        {
            sources[i] = Observable.Return(value);
        }

        return sources;
    }

    /// <summary>Checks an action throws.</summary>
    /// <typeparam name="T">The expected exception.</typeparam>
    /// <param name="action">The action.</param>
    /// <returns>Whether it threw.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool Throws<T>(Action action)
        where T : Exception
    {
        try
        {
            action();
        }
        catch (T)
        {
            return true;
        }

        return false;
    }
}
