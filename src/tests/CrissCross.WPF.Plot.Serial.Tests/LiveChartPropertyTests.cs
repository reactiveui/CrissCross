// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Threading;
using CrissCross.Plot;
using CrissCross.Plot.Shared.Tests;
using CsCheck;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks the rules of the live chart over generated input.</summary>
public sealed partial class LiveChartPropertyTests
{
    /// <summary>The largest generated size.</summary>
    private const int Largest = 500;

    /// <summary>The ticks of the first generated time.</summary>
    private static readonly long Start = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc).Ticks;

    /// <summary>A data property of the chart, named after the property.</summary>
    private enum Feed
    {
        /// <summary>Scatter streams.</summary>
        ScatterObservablesWithTimeStamp = 0,

        /// <summary>Signal streams with tick times.</summary>
        SignalObservablesWithTimeStamp = 1,

        /// <summary>Data logger streams.</summary>
        DataLoggerObservablesWithPoints = 2,

        /// <summary>One fixed signal with times.</summary>
        DataWithTimeStamp = 3,

        /// <summary>One fixed signal with positions.</summary>
        SignalWithPoints = 4,

        /// <summary>Several fixed signals.</summary>
        SignalsWithPoints = 5,

        /// <summary>Streamer streams.</summary>
        SignalObservablesWithPoints = 6,

        /// <summary>One fixed scatter, added to the series already shown.</summary>
        ScatterWithPoints = 7,
    }

    /// <summary>Checks a chart gives back what its plain properties are set to, and tells its view model.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Properties_KeepTheirValues()
    {
        using var host = new ChartHost();
        var chart = host.Chart;
        var model = host.Model;
        Gen.Select(ChartGen.Name, Gen.Enum<LegendPosition>(), Gen.Bool, Gen.Int, Gen.Int[0, Largest], Gen.Int[0, Largest], Drawn.Of)
            .Sample(
                (title, legend, isFixed, count, width, samples) =>
                {
                    PlotNamedValue reading = new(title, width);
                    IObservable<PlotNamedValue>[] observables = [Observable.Return(reading)];
                    chart.Observables = observables;
                    chart.TitleContent = title;
                    chart.LegendPosition = legend;
                    chart.UseFixedNumberOfPoints = isFixed;
                    chart.NumberPointsPlotted = count;
                    chart.LegendWidth = width;
                    chart.RightWidth = new(width);
                    chart.NSamples = samples;
                    chart.Frequency = count;
                    return ReferenceEquals(chart.Observables, observables)
                        && Backs(chart, LiveChart.ObservablesProperty, nameof(LiveChart.Observables), observables)
                        && chart.TitleContent == title && model.Title == title
                        && Backs(chart, LiveChart.TitleProperty, nameof(LiveChart.TitleContent), title)
                        && chart.LegendPosition == legend && model.LegendPosition == legend
                        && Backs(chart, LiveChart.LegendPositionProperty, nameof(LiveChart.LegendPosition), legend)
                        && chart.UseFixedNumberOfPoints == isFixed && model.UseFixedNumberOfPoints == isFixed
                        && Backs(chart, LiveChart.UseFixedNumberOfPointsProperty, nameof(LiveChart.UseFixedNumberOfPoints), isFixed)
                        && chart.NumberPointsPlotted == count && model.NumberPointsPlotted == count
                        && Backs(chart, LiveChart.NumberPointsPlottedProperty, nameof(LiveChart.NumberPointsPlotted), count)
                        && chart.LegendWidth.CompareTo(width) == 0 && chart.RightLegendViewer.Width.CompareTo(width) == 0
                        && Backs(chart, LiveChart.LegendWidthProperty, nameof(LiveChart.LegendWidth), (double)width)
                        && chart.RightWidth == new GridLength(width)
                        && Backs(chart, LiveChart.RightWidthProperty, nameof(LiveChart.RightWidth), new GridLength(width))
                        && chart.NSamples == samples && Backs(chart, LiveChart.NSamplesProperty, nameof(LiveChart.NSamples), samples)
                        && chart.Frequency == count && Backs(chart, LiveChart.FrequencyProperty, nameof(LiveChart.Frequency), count);
                },
                iter: ChartGen.Cases,
                threads: 1);

        await Assert.That(chart.First).IsFalse();
    }

    /// <summary>Checks each data property, set directly or through <see cref="LiveChart.AssignLiveChartData"/>, draws its data.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DataProperties_AssignLiveChartData_DrawTheData()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Enum<Feed>(), Gen.Bool, ChartGen.Values.Array[1, Most], Gen.Int[1, ChartGen.Longest], Drawn.Of),
            static input =>
            {
                var (feed, usesAssign, series, limit) = input;
                using var host = new ChartHost();
                var chart = host.Chart;
                chart.NumberPointsPlotted = limit;
                chart.NSamples = limit;
                chart.Frequency = series.Length;
                return Draws(host, feed, usesAssign, series, limit) && ReferenceEquals(chart.ControlMenu, host.Model.ControlMenu);
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks each data property and the control menu give back what their dependency property holds.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DataProperties_AreBackedByTheirDependencyProperties()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Int[0, Most], ChartGen.Values, Drawn.Of),
            static input =>
            {
                var (count, values) = input;
                using var host = new ChartHost();
                var chart = host.Chart;
                chart.NumberPointsPlotted = values.Length;
                var streams = Streams<PlotSeriesPoints>(count);
                var logs = Streams<CappedSeriesValues>(count);
                PlotSeriesPoints tuple = new("series", ChartGen.Positions(values.Length), values, 0);
                PlotSeriesPoints scatter = new("series", ChartGen.Positions(values.Length), values, 0);
                PlotSeriesPoints[] tuples = [tuple];
                chart.ScatterObservablesWithTimeStamp = streams;
                chart.SignalObservablesWithTimeStamp = streams;
                chart.SignalObservablesWithPoints = streams;
                chart.DataLoggerObservablesWithPoints = logs;
                chart.DataWithTimeStamp = tuple;
                chart.SignalWithPoints = tuple;
                chart.SignalsWithPoints = tuples;
                chart.ScatterWithPoints = scatter;
                return ReferenceEquals(chart.ScatterObservablesWithTimeStamp, streams)
                    && Backs(chart, LiveChart.ScatterObservablesWithTimeStampProperty, nameof(LiveChart.ScatterObservablesWithTimeStamp), streams)
                    && ReferenceEquals(chart.SignalObservablesWithTimeStamp, streams)
                    && Backs(chart, LiveChart.SignalObservablesWithTimeStampProperty, nameof(LiveChart.SignalObservablesWithTimeStamp), streams)
                    && ReferenceEquals(chart.SignalObservablesWithPoints, streams)
                    && Backs(chart, LiveChart.SignalObservablesWithPointsProperty, nameof(LiveChart.SignalObservablesWithPoints), streams)
                    && ReferenceEquals(chart.DataLoggerObservablesWithPoints, logs)
                    && Backs(chart, LiveChart.DataLoggerObservablesWithPointsProperty, nameof(LiveChart.DataLoggerObservablesWithPoints), logs)
                    && chart.DataWithTimeStamp == tuple
                    && Backs(chart, LiveChart.DataWithTimeStampProperty, nameof(LiveChart.DataWithTimeStamp), tuple)
                    && chart.SignalWithPoints == tuple
                    && Backs(chart, LiveChart.SignalWithPointsProperty, nameof(LiveChart.SignalWithPoints), tuple)
                    && ReferenceEquals(chart.SignalsWithPoints, tuples)
                    && Backs(chart, LiveChart.SignalsWithPointsProperty, nameof(LiveChart.SignalsWithPoints), tuples)
                    && chart.ScatterWithPoints == scatter
                    && Backs(chart, LiveChart.ScatterWithPointsProperty, nameof(LiveChart.ScatterWithPoints), scatter)
                    && Backs(chart, LiveChart.ControlMenuProperty, nameof(LiveChart.ControlMenu), chart.ControlMenu);
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks a payload that does not match its declared type changes nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AssignLiveChartData_MismatchedPayload_ChangesNothing()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Enum<UserPlotType>(), ChartGen.Name, Drawn.Of),
            static input =>
            {
                var (type, text) = input;
                using var host = new ChartHost();
                host.Chart.AssignLiveChartData(text, type);
                return host.Model.PlotLinesCollectionUI.Count == 0 && host.Chart.ControlMenu.Count == 0;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks each payload record holds its data and compares by it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PayloadRecords_HoldTheirData()
    {
        var done = await ChartGen.Holds(
            Gen.Select(ChartGen.Name, ChartGen.Values, Drawn.Of),
            static input =>
            {
                var (name, values) = input;
                PlotSeriesPoints tuple = new(name, values, values, 0);
                PlotSeriesPoints scatter = new(name, values, values, 0);
                PlotSeriesPoints[] tuples = [tuple];
                IObservable<PlotSeriesPoints>[] streams = [Observable.Return(tuple)];
                IObservable<CappedSeriesValues>[] logs = [Observable.Empty<CappedSeriesValues>()];
                return new LiveChart.SignalEnumObsTicks(streams) == new LiveChart.SignalEnumObsTicks(streams)
                    && ReferenceEquals(new LiveChart.SignalEnumObsTicks(streams).Data, streams)
                    && ReferenceEquals(new LiveChart.DataLoggerEnumObsPoints(logs).Data, logs)
                    && new LiveChart.SignalXYTimestamp(tuple).Data == tuple
                    && new LiveChart.SignalXYPoints(tuple).Data == tuple
                    && ReferenceEquals(new LiveChart.SignalXYEnumPoints(tuples).Data, tuples)
                    && ReferenceEquals(new LiveChart.StreamerEnumObsPoints(streams).Data, streams)
                    && ReferenceEquals(new LiveChart.ScatterEnumObsPoints(streams).Data, streams)
                    && new LiveChart.ScatterPoints(scatter).Data == scatter;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks named axes replace the Y axes only when both lists have entries.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task YAxisName_BuildsTheAxes()
    {
        var done = await ChartGen.Holds(
            Gen.Select(ChartGen.Name.Array[0, Most], ChartGen.HexColor.Array[0, Most], Drawn.Of),
            static input =>
            {
                var (names, colors) = input;
                using var host = new ChartHost();
                var before = host.Model.YAxisList.Count;
                host.Chart.YAxisName = new(names, colors);
                var isBuilt = names.Length > 0 && colors.Length > 0;
                var axes = host.Model.YAxisList;
                var isSame = axes.Count == (isBuilt ? Math.Min(names.Length, colors.Length) : before);
                for (var i = 0; isSame && isBuilt && i < axes.Count; i++)
                {
                    isSame = axes[i].Label.Text == names[i];
                }

                return isSame && ReferenceEquals(host.Chart.YAxisName.YNames, names)
                    && LiveChart.YAxisNameProperty.Name == nameof(LiveChart.YAxisName);
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks reactive sources give one series each, and a date axis exactly when they declare dates.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReactivePlotSources_AddOneSeriesEach()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Int[1, Most], ChartGen.Values, Drawn.Of),
            static input =>
            {
                var (count, values) = input;
                using var host = new ChartHost();
                List<Signal<PlotSeriesPoints>> streams = [];
                var sources = new IReactivePlotSource[count];
                for (var i = 0; i < count; i++)
                {
                    Signal<PlotSeriesPoints> stream = new();
                    streams.Add(stream);
                    sources[i] = ReactivePlotSource.FromSignalPoints(stream);
                }

                host.Chart.ReactivePlotSources = sources;
                for (var i = 0; i < count; i++)
                {
                    streams[i].OnNext(new($"series{i}", ChartGen.Positions(values.Length), values, 0));
                }

                var isSame = ReferenceEquals(host.Chart.ReactivePlotSources, sources)
                    && Backs(host.Chart, LiveChart.ReactivePlotSourcesProperty, nameof(LiveChart.ReactivePlotSources), sources)
                    && host.Model.SeriesSettings.Count == count
                    && host.Model.PlotLinesCollectionUI.Count == count
                    && !host.Model.IsXAxisDateTime;
                host.Chart.ReactivePlotSources = null;
                foreach (var stream in streams)
                {
                    stream.Dispose();
                }

                return isSame && host.Chart.ReactivePlotSources is null && host.Model.SeriesSettings.Count == 0;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks the named parts of a shown chart follow its title and legend settings.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShownParts_FollowTitleAndLegend()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.OneOf(Gen.Const(" "), ChartGen.Name), Gen.Enum<LegendPosition>(), Drawn.Of),
            static input =>
            {
                var (title, legend) = input;
                using var host = new ChartHost();
                var chart = host.Chart;
                Window window = new() { Content = chart };
                window.Show();
                try
                {
                    chart.Dispatcher.Invoke(static () => { }, DispatcherPriority.ApplicationIdle);
                    chart.TitleContent = title;
                    chart.LegendPosition = legend;
                    return ReferenceEquals(chart.ChartTitleTextBlock, chart.FindName("Title"))
                        && ReferenceEquals(chart.RightLegendViewer, chart.FindName("RightLegend"))
                        && ReferenceEquals(chart.TopLegendViewer, chart.FindName("TopLegend"))
                        && ReferenceEquals(chart.RightPropertiesPanel, chart.FindName("RightProperties"))
                        && chart.ChartTitleTextBlock.Text == title
                        && chart.ChartTitleTextBlock.Visibility == (title == " " ? Visibility.Collapsed : Visibility.Visible)
                        && chart.RightLegendViewer.Visibility == (legend == LegendPosition.Right ? Visibility.Visible : Visibility.Collapsed)
                        && chart.TopLegendViewer.Visibility == (legend == LegendPosition.Top ? Visibility.Visible : Visibility.Collapsed)
                        && chart.RightPropertiesPanel.Visibility == Visibility.Collapsed;
                }
                finally
                {
                    window.Close();
                }
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks a dependency property is named after the property and holds its value.</summary>
    /// <param name="chart">The chart.</param>
    /// <param name="property">The dependency property.</param>
    /// <param name="name">The property name.</param>
    /// <param name="expected">The expected value.</param>
    /// <returns>True if both match.</returns>
    private static bool Backs(LiveChart chart, DependencyProperty property, string name, object expected) =>
        property.Name == name && Equals(chart.GetValue(property), expected);

    /// <summary>Gives the chart one kind of data and compares what is drawn with the data.</summary>
    /// <param name="host">The chart.</param>
    /// <param name="feed">The property to fill.</param>
    /// <param name="usesAssign">Whether to go through <see cref="LiveChart.AssignLiveChartData"/>.</param>
    /// <param name="series">The values of each series.</param>
    /// <param name="limit">The point limit.</param>
    /// <returns>True if every series is drawn as given.</returns>
    private static bool Draws(ChartHost host, Feed feed, bool usesAssign, double[][] series, int limit) => feed switch
    {
        Feed.ScatterObservablesWithTimeStamp => DrawsScatterStreams(host, usesAssign, series),
        Feed.SignalObservablesWithTimeStamp => DrawsSignalStreams(host, usesAssign, series),
        Feed.DataLoggerObservablesWithPoints => DrawsLoggerStreams(host, usesAssign, series, limit),
        Feed.SignalObservablesWithPoints => DrawsStreamerStreams(host, usesAssign, series, limit),
        Feed.ScatterWithPoints => DrawsFixedScatter(host, usesAssign, series),
        _ => DrawsFixedSignals(host, feed, usesAssign, series),
    };

    /// <summary>Fills the scatter stream property with dates as X, which are drawn along the bottom date axis.</summary>
    /// <param name="host">The chart.</param>
    /// <param name="usesAssign">Whether to use the payload record.</param>
    /// <param name="series">The values of each series.</param>
    /// <returns>True if every series is drawn as given.</returns>
    private static bool DrawsScatterStreams(ChartHost host, bool usesAssign, double[][] series)
    {
        var streams = Streams<PlotSeriesPoints>(series.Length);
        if (usesAssign)
        {
            host.Chart.AssignLiveChartData(new LiveChart.ScatterEnumObsPoints(streams), UserPlotType.ScatterEnumObsPoints);
        }
        else
        {
            host.Chart.ScatterObservablesWithTimeStamp = streams;
        }

        var isSame = host.Model.PlotLinesCollectionUI.Count == series.Length;
        for (var i = 0; isSame && i < series.Length; i++)
        {
            var dates = new double[series[i].Length];
            for (var j = 0; j < dates.Length; j++)
            {
                dates[j] = new DateTime(Start + (j * TimeSpan.TicksPerDay), DateTimeKind.Utc).ToOADate();
            }

            streams[i].OnNext(new($"series{i}", dates, series[i], 0));
            var line = (ScatterUI)host.Model.PlotLinesCollectionUI[i];
            var bottom = host.Model.Control.Plot.Axes.Bottom;

            // A series with no axis of its own is drawn on the bottom axis.
            isSame = line.ChartSettings.ItemName == $"series{i}"
                && bottom is CrissCross.Plot.AxisPanels.DateTimeXAxis
                && ReferenceEquals(line.PlotLine!.Axes.XAxis ?? bottom, bottom)
                && ChartGen.Same(line.PlotLine.Data.GetScatterPoints(), ChartGen.Points(dates, series[i]));
        }

        return isSame;
    }

    /// <summary>Fills the signal stream property, whose times are clock ticks.</summary>
    /// <param name="host">The chart.</param>
    /// <param name="usesAssign">Whether to use the payload record.</param>
    /// <param name="series">The values of each series.</param>
    /// <returns>True if every series is drawn as given.</returns>
    private static bool DrawsSignalStreams(ChartHost host, bool usesAssign, double[][] series)
    {
        var streams = Streams<PlotSeriesPoints>(series.Length);
        if (usesAssign)
        {
            host.Chart.AssignLiveChartData(new LiveChart.SignalEnumObsTicks(streams), UserPlotType.SignalEnumObsTicks);
        }
        else
        {
            host.Chart.SignalObservablesWithTimeStamp = streams;
        }

        var isSame = host.Model.PlotLinesCollectionUI.Count == series.Length;
        for (var i = 0; isSame && i < series.Length; i++)
        {
            var ticks = new double[series[i].Length];
            var dates = new double[ticks.Length];
            for (var j = 0; j < ticks.Length; j++)
            {
                var time = Start + (j * TimeSpan.TicksPerDay);
                ticks[j] = time;
                dates[j] = new DateTime(time, DateTimeKind.Utc).ToOADate();
            }

            streams[i].OnNext(new($"series{i}", ticks, series[i], 0));
            var line = (SignalUI)host.Model.PlotLinesCollectionUI[i];
            isSame = line.ChartSettings.ItemName == $"series{i}"
                && ChartGen.Same(line.PlotLine!.Data.Coordinates, ChartGen.Points(dates, series[i]));
        }

        return isSame;
    }

    /// <summary>Fills the data logger stream property.</summary>
    /// <param name="host">The chart.</param>
    /// <param name="usesAssign">Whether to use the payload record.</param>
    /// <param name="series">The values of each series.</param>
    /// <param name="limit">The point limit.</param>
    /// <returns>True if every series keeps its newest values.</returns>
    private static bool DrawsLoggerStreams(ChartHost host, bool usesAssign, double[][] series, int limit)
    {
        var streams = Streams<CappedSeriesValues>(series.Length);
        if (usesAssign)
        {
            host.Chart.AssignLiveChartData(new LiveChart.DataLoggerEnumObsPoints(streams), UserPlotType.DataLoggerEnumObsPoints);
        }
        else
        {
            host.Chart.DataLoggerObservablesWithPoints = streams;
        }

        var isSame = host.Model.PlotLinesCollectionUI.Count == series.Length;
        for (var i = 0; isSame && i < series.Length; i++)
        {
            streams[i].OnNext(new($"series{i}", series[i], 0, limit));
            var drawn = ((DataLoggerUI)host.Model.PlotLinesCollectionUI[i]).PlotLine!.Data.Coordinates;
            var first = Math.Max(0, series[i].Length - limit);
            isSame = drawn.Count == series[i].Length - first;
            for (var j = 0; isSame && j < drawn.Count; j++)
            {
                isSame = drawn[j].Y.CompareTo(series[i][first + j]) == 0;
            }
        }

        return isSame;
    }

    /// <summary>Fills the streamer property, whose period is the frequency over the sample count.</summary>
    /// <param name="host">The chart.</param>
    /// <param name="usesAssign">Whether to use the payload record.</param>
    /// <param name="series">The values of each series.</param>
    /// <param name="limit">The buffer length and sample count.</param>
    /// <returns>True if every buffer ends with its series.</returns>
    private static bool DrawsStreamerStreams(ChartHost host, bool usesAssign, double[][] series, int limit)
    {
        var streams = Streams<PlotSeriesPoints>(series.Length);
        if (usesAssign)
        {
            host.Chart.AssignLiveChartData(new LiveChart.StreamerEnumObsPoints(streams), UserPlotType.StreamerEnumObsPoints);
        }
        else
        {
            host.Chart.SignalObservablesWithPoints = streams;
        }

        var isSame = host.Model.PlotLinesCollectionUI.Count == series.Length;
        for (var i = 0; isSame && i < series.Length; i++)
        {
            streams[i].OnNext(new($"series{i}", ChartGen.Positions(series[i].Length), series[i], 0));
            var line = ((StreamerUI)host.Model.PlotLinesCollectionUI[i]).PlotLine!;
            isSame = line.Period.CompareTo((double)series.Length / limit) == 0
                && line.Data.Length == limit
                && line.Data.NewestPoint.CompareTo(series[i][^1]) == 0;
        }

        return isSame;
    }

    /// <summary>Fills the fixed scatter property once for each series, which adds each one to the chart.</summary>
    /// <param name="host">The chart.</param>
    /// <param name="usesAssign">Whether to use the payload record.</param>
    /// <param name="series">The values of each series.</param>
    /// <returns>True if every series is drawn and listed in the control menu.</returns>
    private static bool DrawsFixedScatter(ChartHost host, bool usesAssign, double[][] series)
    {
        var isSame = true;
        for (var i = 0; isSame && i < series.Length; i++)
        {
            var positions = ChartGen.Positions(series[i].Length);
            PlotSeriesPoints data = new($"series{i}", positions, series[i], 0);
            if (usesAssign)
            {
                host.Chart.AssignLiveChartData(new LiveChart.ScatterPoints(data), UserPlotType.ScatterPoints);
            }
            else
            {
                host.Chart.ScatterWithPoints = data;
            }

            var line = (ScatterUI)host.Model.PlotLinesCollectionUI[i];
            isSame = host.Model.PlotLinesCollectionUI.Count == i + 1
                && host.Chart.ControlMenu.Count == i + 1
                && ReferenceEquals(host.Chart.ControlMenu[i], line.ChartSettings)
                && ChartGen.Same(line.PlotLine!.Data.GetScatterPoints(), ChartGen.Points(positions, series[i]));
        }

        return isSame;
    }

    /// <summary>Fills one of the fixed signal properties.</summary>
    /// <param name="host">The chart.</param>
    /// <param name="feed">The property to fill.</param>
    /// <param name="usesAssign">Whether to use the payload record.</param>
    /// <param name="series">The values of each series.</param>
    /// <returns>True if every series is drawn as given.</returns>
    private static bool DrawsFixedSignals(ChartHost host, Feed feed, bool usesAssign, double[][] series)
    {
        var data = new PlotSeriesPoints[feed == Feed.SignalsWithPoints ? series.Length : 1];
        for (var i = 0; i < data.Length; i++)
        {
            data[i] = new($"series{i}", ChartGen.Positions(series[i].Length), series[i], 0);
        }

        var chart = host.Chart;
        Fill(chart, feed, usesAssign, data);
        var lines = host.Model.PlotLinesCollectionUI;
        var isSame = lines.Count == data.Length && chart.ControlMenu.Count == (feed == Feed.DataWithTimeStamp ? 0 : data.Length);
        for (var i = 0; isSame && i < data.Length; i++)
        {
            var source = (IDataSource)((SignalXY_UI)lines[i]).PlotLine!.Data;
            isSame = source.Length == series[i].Length;
            for (var j = 0; isSame && j < source.Length; j++)
            {
                isSame = source.GetCoordinate(j) == new Coordinates(j, series[i][j]);
            }
        }

        return isSame;
    }

    /// <summary>Sets one of the fixed signal properties.</summary>
    /// <param name="chart">The chart.</param>
    /// <param name="feed">The property to fill.</param>
    /// <param name="usesAssign">Whether to use the payload record.</param>
    /// <param name="data">The series.</param>
    private static void Fill(LiveChart chart, Feed feed, bool usesAssign, PlotSeriesPoints[] data)
    {
        if (feed == Feed.DataWithTimeStamp)
        {
            if (usesAssign)
            {
                chart.AssignLiveChartData(new LiveChart.SignalXYTimestamp(data[0]), UserPlotType.SignalXYTimestamp);
                return;
            }

            chart.DataWithTimeStamp = data[0];
            return;
        }

        if (feed == Feed.SignalWithPoints)
        {
            if (usesAssign)
            {
                chart.AssignLiveChartData(new LiveChart.SignalXYPoints(data[0]), UserPlotType.SignalXYPoints);
                return;
            }

            chart.SignalWithPoints = data[0];
            return;
        }

        if (usesAssign)
        {
            chart.AssignLiveChartData(new LiveChart.SignalXYEnumPoints(data), UserPlotType.SignalXYEnumPoints);
            return;
        }

        chart.SignalsWithPoints = data;
    }

    /// <summary>Creates streams that the test pushes to.</summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="count">How many streams.</param>
    /// <returns>The streams.</returns>
    private static Signal<T>[] Streams<T>(int count)
    {
        var streams = new Signal<T>[count];
        for (var i = 0; i < count; i++)
        {
            streams[i] = new();
        }

        return streams;
    }
}
