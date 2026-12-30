// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CrissCross.Plot;
using CrissCross.Plot.Shared.Tests;
using CsCheck;
using ReactiveUI.Primitives.Signals;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks the series that the live chart view model creates from streams, and what its actions remove or change.</summary>
public sealed partial class LiveChartViewModelPropertyTests
{
    /// <summary>The most series or parts in a test.</summary>
    private const int MostForAction = 4;

    /// <summary>The highest value of a vertical axis that was scaled by hand.</summary>
    private const double HandScaleTop = 100;

    /// <summary>How far an axis limit may be from the value asked for.</summary>
    private const double Tolerance = 1e-9;

    /// <summary>The points of a small series.</summary>
    private static readonly double[] Values = [1, 2, 3];

    /// <summary>The ways to create series.</summary>
    private enum Way
    {
        /// <summary>Signals against dates.</summary>
        DateSignals = 0,

        /// <summary>Scatters against dates.</summary>
        DateScatters = 1,

        /// <summary>Scatters against numbers.</summary>
        Scatters = 2,

        /// <summary>Streaming signals.</summary>
        Streamers = 3,

        /// <summary>Data loggers.</summary>
        DataLoggers = 4,

        /// <summary>Signals given all at once.</summary>
        FixedSignals = 5,
    }

    /// <summary>Checks each way of creating series from streams makes one series for each stream, on the right kind of X axis.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SeriesFromStreams_AreCreatedOneForEachStream()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Int[0, (int)Way.FixedSignals], Gen.Int[1, MostForAction], Drawn.Of),
            static input =>
            {
                var (way, count) = input;
                using var host = Host();
                var model = host.Model;
                var isDate = Create(model, way, count);
                model.UpdateChartObjectsCollection();
                if (model.PlotLinesCollectionUI.Count != count || model.ChartObjectsCollection.Count != count)
                {
                    return false;
                }

                for (var i = 0; i < count; i++)
                {
                    if (model.ChartObjectsCollection[i] != model.PlotLinesCollectionUI[i].ChartSettings)
                    {
                        return false;
                    }
                }

                return model.IsXAxisDateTime == isDate;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks clearing the content leaves no series, labels or plot items.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClearContent_RemovesEverySeriesAndLabel()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Int[1, MostForAction], Gen.Int[0, MostForAction], Drawn.Of),
            static input =>
            {
                var (count, labels) = input;
                using var host = Host();
                var model = host.Model;
                for (var i = 0; i < count; i++)
                {
                    model.InitializeLinesForScatterPoints(new($"series{i}", Values, Values, 0));
                }

                AddLabels(model, labels);
                model.ClearContent();
                return model.PlotLinesCollectionUI.Count == 0
                    && model.ChartObjectsCollection.Count == 0
                    && model.LabelCollection.Count == 0
                    && model.WpfPlot1vm!.Plot.PlottableList.Count == 0;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks clearing labels and crosshairs takes away exactly what they added to the plot.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClearingLabelsAndCrosshairs_TakesAwayOnlyWhatTheyAdded()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Int[0, MostForAction], Gen.Int[0, MostForAction], Drawn.Of),
            static input =>
            {
                var (labels, crosshairs) = input;
                using var host = Host();
                var model = host.Model;
                var plot = model.WpfPlot1vm!.Plot;
                model.InitializeLinesForScatterPoints(new("series", Values, Values, 0));
                var series = plot.PlottableList.Count;

                AddLabels(model, labels);
                for (var i = 0; i < crosshairs; i++)
                {
                    model.AddCrosshair();
                }

                model.ClearLabels();
                var isLabelsGone = model.LabelCollection.Count == 0 && model.CrosshairCollection.Count == crosshairs;
                model.ClearAxisCrosshairs();
                return isLabelsGone && model.CrosshairCollection.Count == 0 && plot.PlottableList.Count == series;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks axis lines come back after the plot was cleared, are not doubled, and are removed on request.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AxisLines_AreRestoredOnceAndRemoved()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Int[0, MostForAction], Gen.Bool, Drawn.Of),
            static input =>
            {
                var (count, isCleared) = input;
                using var host = Host();
                var model = host.Model;
                var control = model.WpfPlot1vm!;
                var plot = control.Plot;
                for (var i = 0; i < count; i++)
                {
                    model.AxisLinesUI.Add(new(control, i, LinePattern.Solid));
                }

                if (isCleared)
                {
                    plot.Clear();
                }

                model.InitializeAxisLines();
                var isShown = plot.PlottableList.Count == count;
                model.ClearAxisLines();
                return isShown && model.AxisLinesUI.Count == 0 && plot.PlottableList.Count == 0;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks the control menu holds exactly the items it was last given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InitializeControlMenu_HoldsTheGivenItems()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Int[0, MostForAction], Gen.Int[0, MostForAction], Drawn.Of),
            static input =>
            {
                var (first, second) = input;
                using var host = Host();
                var model = host.Model;
                model.InitializeControlMenu(Items(first));
                var next = Items(second);
                model.InitializeControlMenu(next);
                model.InitializeControlMenu(null);
                if (model.ControlMenu.Count != second)
                {
                    return false;
                }

                for (var i = 0; i < second; i++)
                {
                    if (model.ControlMenu[i] != next[i])
                    {
                        return false;
                    }
                }

                return true;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks hiding the vertical axes and scaling them by hand act on every axis.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AxisActions_ActOnEveryVerticalAxis()
    {
        var done = await ChartGen.Holds(
            Gen.Int[1, MostForAction],
            static count =>
            {
                using var host = new ChartHost();
                var model = host.Model;
                List<string> names = [];
                List<string> colors = [];
                for (var i = 0; i < count; i++)
                {
                    names.Add($"axis{i}");
                    colors.Add("#FF0000");
                }

                model.YAxesSetup(new(names, colors));
                model.ManualScaleY();
                model.HideAllYAxis();
                foreach (var axis in model.YAxisList)
                {
                    if (axis.IsVisible || Math.Abs(axis.Min) > Tolerance || Math.Abs(axis.Max - HandScaleTop) > Tolerance)
                    {
                        return false;
                    }
                }

                return model.YAxisList.Count == count;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks the properties command closes the panel and the chosen theme is remembered.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TheCommandAndTheTheme_AreApplied()
    {
        var done = await ChartGen.Holds(
            Gen.Bool,
            static isDark =>
            {
                using var host = Host();
                var model = host.Model;
                model.RightPropertyVisibility = Visibility.Visible;
                _ = model.LinePropCommand.Execute().Subscribe();
                var theme = isDark ? ReactivePlotTheme.Dark : ReactivePlotTheme.Light;
                model.ApplyTheme(theme);
                return model.RightPropertyVisibility == Visibility.Collapsed && model.CurrentTheme == theme;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Makes a chart with one vertical axis.</summary>
    /// <returns>The chart.</returns>
    private static ChartHost Host()
    {
        ChartHost host = new();
        host.Model.YAxesSetup(new(["Value"], ["#FFFFFF"]));
        return host;
    }

    /// <summary>Creates series from streams that send nothing.</summary>
    /// <param name="model">The view model.</param>
    /// <param name="way">Which method creates them.</param>
    /// <param name="count">How many streams to give.</param>
    /// <returns>Whether the method makes a date and time X axis.</returns>
    private static bool Create(LiveChartViewModel model, int way, int count)
    {
        var values = Streams<PlotSeriesPoints>(count);
        var positions = Streams<PlotSeriesPoints>(count);
        switch ((Way)way)
        {
            case Way.DateSignals:
                {
                    model.InitializeSignalPlotLines(values);
                    return true;
                }

            case Way.DateScatters:
                {
                    model.InitializeScatterPlotLines(values);
                    return true;
                }

            case Way.Scatters:
                {
                    model.InitializeLinesForScatterObservablesPoints(Streams<PlotSeriesPoints>(count));
                    return false;
                }

            case Way.Streamers:
                {
                    model.InitializeLinesForSignalObservablesPoints(positions, 1, 1);
                    return false;
                }

            case Way.DataLoggers:
                {
                    model.InitializeDataLoggerPlotLinesWithPoints(Streams<CappedSeriesValues>(count));
                    return false;
                }

            default:
                {
                    List<PlotSeriesPoints> data = [];
                    for (var i = 0; i < count; i++)
                    {
                        data.Add(new($"series{i}", Values, Values, 0));
                    }

                    model.InitializeLinesForSignalPoints(data);
                    return false;
                }
        }
    }

    /// <summary>Makes streams that send nothing.</summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="count">How many to make.</param>
    /// <returns>The streams.</returns>
    private static IObservable<T>[] Streams<T>(int count)
    {
        var streams = new IObservable<T>[count];
        for (var i = 0; i < count; i++)
        {
            streams[i] = ReactiveUI.Primitives.Signals.Signal.Silent<T>();
        }

        return streams;
    }

    /// <summary>Adds coordinate labels to the plot.</summary>
    /// <param name="model">The view model.</param>
    /// <param name="count">How many to add.</param>
    private static void AddLabels(LiveChartViewModel model, int count)
    {
        var plot = model.WpfPlot1vm!.Plot;
        for (var i = 0; i < count; i++)
        {
            model.LabelCollection.Add(new(plot.Add.Marker(i, i), plot.Add.Text("label", i, i)));
        }
    }

    /// <summary>Makes control menu items.</summary>
    /// <param name="count">How many to make.</param>
    /// <returns>The items.</returns>
    private static List<ChartObjects> Items(int count)
    {
        List<ChartObjects> items = [];
        for (var i = 0; i < count; i++)
        {
            items.Add(new($"item{i}", "Red"));
        }

        return items;
    }
}
