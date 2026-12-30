// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot;
using CsCheck;
using Microsoft.Maui.Controls;
#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif
using SkiaSharp;
using SkiaSharp.Views.Maui;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="LiveChart"/>.</summary>
public sealed partial class LiveChartPropertyTests
{
    /// <summary>Checks every bindable setting keeps its value and reaches the view model.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_AreKeptAndReachTheViewModel() =>
        await Assert.That(static () => Gen.Select(PlotGenerators.Name, Gen.Int[1, Steps], Gen.Bool, Gen.Enum<LegendPosition>(), PlotGenerators.Value, Drawn.Of).Sample(
            static (title, number, flag, legend, width) =>
            {
                using var chart = new LiveChart
                {
                    TitleContent = title,
                    NumberPointsPlotted = number,
                    UseFixedNumberOfPoints = flag,
                    LegendPosition = legend,
                    LegendWidth = width,
                    RightWidth = new(Math.Abs(width)),
                    NSamples = number,
                    Frequency = number,
                    First = flag,
                    YAxisName = new([title], [PlotGenerators.Hex]),
                };
                return chart.TitleContent == title && chart.ChartTitleTextBlock.Text == title && chart.ViewModel.Title == title
                    && chart.NumberPointsPlotted == number && chart.ViewModel.NumberPointsPlotted == number
                    && chart.UseFixedNumberOfPoints == flag && chart.ViewModel.UseFixedNumberOfPoints == flag
                    && chart.LegendPosition == legend && PlotGenerators.IsNear(chart.LegendWidth, width)
                    && PlotGenerators.IsNear(chart.RightWidth.Value, Math.Abs(width))
                    && chart.NSamples == number && chart.Frequency == number && chart.First == flag
                    && chart.YAxisName.YNames[0] == title && chart.ViewModel.YAxisList.Count == 1
                    && ReferenceEquals(chart.ControlMenu, chart.ViewModel.ControlMenu)
                    && chart.RightPropertiesPanel.ViewModel is not null;
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks each bindable property and the property it identifies read and write one value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task BindableProperties_StoreWhatTheirPropertiesRead() =>
        await Assert.That(static () => Gen.Select(PlotGenerators.Name, Gen.Int[1, Steps], Gen.Bool, Gen.Enum<LegendPosition>(), Drawn.Of).Sample(
            static (title, number, flag, legend) =>
            {
                using var chart = new LiveChart();
                var isStored = ReferenceEquals(chart.GetValue(LiveChart.ControlMenuProperty), chart.ControlMenu);
                foreach (var (property, read, value) in Settings(title, number, flag, legend))
                {
                    chart.SetValue(property, value);
                    isStored &= Equals(read(chart), value) && Equals(chart.GetValue(property), value);
                }

                chart.MaximumTypedCount = number;
                chart.MaximumTypedBatchWindowMilliseconds = number;
                return isStored && (int)chart.GetValue(LiveChart.MaximumTypedCountProperty) == number
                    && (int)chart.GetValue(LiveChart.MaximumTypedBatchWindowMillisecondsProperty) == number;
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks data of each kind can be assigned by type, and data of the wrong type is left out.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task AssignedData_IsShownWhenItMatchesItsType() =>
        await Assert.That(static () => Gen.Select(Gen.Enum<UserPlotType>(), Gen.Enum<UserPlotType>(), Drawn.Of).Sample(
            static (type, sourceType) =>
            {
                using var chart = new LiveChart();
                chart.AssignLiveChartData(Data(sourceType), type);
                var count = chart.ViewModel.PlotLinesCollectionUI.Count;
                Unload(chart);
                var emptied = chart.ViewModel.PlotLinesCollectionUI.Count;
                chart.AssignLiveChartData(Data(sourceType), type);
                var whileDetached = chart.ViewModel.PlotLinesCollectionUI.Count;
                Load(chart);
                var restored = chart.ViewModel.PlotLinesCollectionUI.Count;
                var expected = type == sourceType ? 1 : 0;
                return count == expected && emptied == 0 && whileDetached == 0 && restored == expected;
            },
            iter: PlotGenerators.ChartIterations * Kinds,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks each bindable source is shown, restored after the chart is attached again, and can be cleared.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task BoundSources_AreShownAndRestored() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, Kinds - 1], Gen.Bool, Drawn.Of).Sample(
            static (kind, isDetached) =>
            {
                using var chart = new LiveChart();
                Load(chart);
                if (isDetached)
                {
                    Unload(chart);
                }

                Show(chart, kind);
                Load(chart);
                PlotTestApp.Drain();
                var isShown = chart.ViewModel.PlotLinesCollectionUI.Count > 0 || chart.ViewModel.SeriesSettings.Count > 0
                    || chart.ReactivePlotConnection is not null;
                chart.BindReactivePlotSources();
                Clear(chart);
                return isShown;
            },
            iter: PlotGenerators.ChartIterations * Kinds,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks a theme colors the chart.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task ApplyTheme_ColorsTheChart() =>
        await Assert.That(static () => Gen.OneOf(ReactivePlotTheme.Dark, ReactivePlotTheme.Light).Sample(
            static theme =>
            {
                using var chart = new LiveChart();
                chart.ApplyTheme(theme);
                var isRejected = false;
                try
                {
                    chart.ApplyTheme(null!);
                }
                catch (ArgumentNullException)
                {
                    isRejected = true;
                }

                return isRejected && chart.ViewModel.CurrentTheme == theme
                    && chart.BackgroundColor.Equals(Microsoft.Maui.Graphics.Color.FromArgb(theme.FigureBackground));
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks a dragged crosshair line follows the pointer until it is let go.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task DraggedLines_FollowThePointer() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.Int[1, PlotGenerators.Size - 1], Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (isVertical, to, isDate, isCancelled) =>
            {
                using var chart = new LiveChart();
                var model = chart.ViewModel;
                if (!isDate)
                {
                    model.CreateAxisWithPoints();
                }

                model.AddCrosshair();
                var view = model.MauiPlot1vm!;
                PlotGenerators.Draw(view);
                var crosshair = model.CrosshairCollection[0].PlotLine!;
                Coordinates crossing = new(crosshair.VerticalLine.Position, crosshair.HorizontalLine.Position);
                var at = view.Plot.GetPixel(crossing, model.XAxis1, model.FirstYAxis);

                // A press away from the crossing along one line picks that line only.
                SKPoint press = isVertical ? new(at.X, at.Y + Samples + Samples) : new(at.X + Samples + Samples, at.Y);
                SKPoint move = isVertical ? new(to, press.Y) : new(press.X, to);
                Touch(view, SKTouchAction.Pressed, press);
                Touch(view, SKTouchAction.Moved, move);
                Pixel pixel = new(move.X, move.Y);
                var expected = view.Plot.GetCoordinates(pixel, model.XAxis1, model.FirstYAxis);
                Touch(view, isCancelled ? SKTouchAction.Cancelled : SKTouchAction.Released, move);
                Touch(view, SKTouchAction.Moved, press);
                return isVertical
                    ? PlotGenerators.IsNear(crosshair.VerticalLine.Position, expected.X) && !string.IsNullOrEmpty(crosshair.VerticalLine.Text)
                    : PlotGenerators.IsNear(crosshair.HorizontalLine.Position, expected.Y) && !string.IsNullOrEmpty(crosshair.HorizontalLine.Text);
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks the X axis still fits the data on each draw while automatic scaling is off.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task ManualScaling_StillFitsTheXAxis() =>
        await Assert.That(static () => Gen.Int[1, PlotGenerators.Size].Sample(
            static last =>
            {
                using var chart = new LiveChart();
                Click(chart, "Auto scale");
                var view = chart.ViewModel.MauiPlot1vm!;
                _ = view.Plot.Add.Scatter(new double[] { 0, last }, Pair);
                PlotGenerators.Draw(view);
                var axis = chart.ViewModel.XAxis1;
                return axis.Min <= 0 && axis.Max >= last;
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks a tap adds a label only while labelling is on.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Taps_AddLabelsWhileLabellingIsOn() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.Bool, Gen.Int[0, PlotGenerators.Size], Gen.Int[0, PlotGenerators.Size], Drawn.Of).Sample(
            static (isLabelling, hasPosition, x, y) =>
            {
                using var chart = new LiveChart();
                if (isLabelling)
                {
                    Click(chart, "Label");
                }

                PlotGenerators.Draw(chart.ViewModel.MauiPlot1vm!);
                Point? position = hasPosition ? new(x, y) : null;
                MauiViewEvents.Tap(chart.ViewModel.MauiPlot1vm!, position);
                return chart.ViewModel.LabelCollection.Count == (isLabelling && hasPosition ? 1 : 0);
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks an open editor is rebuilt later when series change, also after a refused request.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task SeriesChanges_RebuildTheOpenEditorLater()
    {
        using var chart = new LiveChart();
        chart.OpenPlotSettings();
        PlotTestApp.Drain();
        using ReactivePlotSeriesSettings first = new(new("first", 0), PlotType.Line, PlotGenerators.Hex);
        using ReactivePlotSeriesSettings second = new(new("second", 0), PlotType.Line, PlotGenerators.Hex);

        // The change arrives while the dispatcher refuses the rebuild that it asks for.
        PlotTestApp.SetDispatch(false, false);
        chart.ViewModel.SeriesSettings.Add(first);
        PlotTestApp.SetDispatch(false, true);
        chart.ViewModel.SeriesSettings.Add(second);
        PlotTestApp.WaitUntil(() => CountNames(chart) == Pair.Length);
        var observed = CountNames(chart);

        await Assert.That(observed).IsEqualTo(Pair.Length);
    }

    /// <summary>Checks dates passed as X to the timestamped scatter property are drawn along the bottom date axis.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task ScatterObservablesWithTimeStamp_DrawsDatesAlongTheBottom() =>
        await Assert.That(() => Gen.Select(Gen.Int[0, Samples], PlotGenerators.Value, static (day, value) => new DayAndValue(day, value)).Array[1, Samples].Sample(
            static points =>
            {
                var first = new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Local);
                var dates = Array.ConvertAll(points, point => first.AddDays(point.Day).ToOADate());
                var values = Array.ConvertAll(points, static point => point.Value);
                using var data = new Signal<PlotSeriesPoints>();
                using var chart = new LiveChart { ScatterObservablesWithTimeStamp = [data] };
                PlotTestApp.Drain();
                data.OnNext(new(PlotGenerators.Series, dates, values, 0));
                PlotTestApp.Drain();
                var line = ((ScatterUI)chart.ViewModel.PlotLinesCollectionUI[0]).PlotLine!;
                var drawn = PlotGenerators.PointsOf(line);

                // A series takes the bottom axis of the plot when it is first rendered.
                PlotGenerators.Draw(chart.ViewModel.MauiPlot1vm!);
                return chart.ViewModel.XAxis1 is CrissCross.Plot.AxisPanels.DateTimeXAxis
                    && ReferenceEquals(line.Axes.XAxis, chart.ViewModel.XAxis1)
                    && PlotGenerators.Matches(Array.ConvertAll(drawn, static point => point.X), dates)
                    && PlotGenerators.Matches(Array.ConvertAll(drawn, static point => point.Y), values);
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Counts the series name editors.</summary>
    /// <param name="chart">The chart.</param>
    /// <returns>The number of editors.</returns>
    private static int CountNames(LiveChart chart)
    {
        var count = 0;
        foreach (var child in Editors(chart))
        {
            count += child is Label { Text: "Name" } ? 1 : 0;
        }

        return count;
    }

    /// <summary>Lists the bindable settings of a chart, each with a value to give it.</summary>
    /// <param name="title">A title.</param>
    /// <param name="number">A number.</param>
    /// <param name="flag">A choice.</param>
    /// <param name="legend">A legend position.</param>
    /// <returns>The property, the reader of the property it identifies, and the value.</returns>
    private static PropertyReadAndValue[] Settings(string title, int number, bool flag, LegendPosition legend)
    {
        var points = new PlotSeriesPoints((string?)title, (IList<double>)Pair, (IList<double>?)Pair, 0);
        return
        [
            new PropertyReadAndValue(LiveChart.TitleProperty, static c => c.TitleContent, title),
            new PropertyReadAndValue(LiveChart.UseFixedNumberOfPointsProperty, static c => c.UseFixedNumberOfPoints, flag),
            new PropertyReadAndValue(LiveChart.NumberPointsPlottedProperty, static c => c.NumberPointsPlotted, number),
            new PropertyReadAndValue(LiveChart.MaximumTypedCountProperty, static c => c.MaximumTypedCount, number),
            new PropertyReadAndValue(LiveChart.MaximumTypedBatchWindowMillisecondsProperty, static c => c.MaximumTypedBatchWindowMilliseconds, number),
            new PropertyReadAndValue(LiveChart.LegendPositionProperty, static c => c.LegendPosition, legend),
            new PropertyReadAndValue(LiveChart.RightWidthProperty, static c => c.RightWidth, new GridLength(number)),
            new PropertyReadAndValue(LiveChart.LegendWidthProperty, static c => c.LegendWidth, (double)number),
            new PropertyReadAndValue(LiveChart.NSamplesProperty, static c => c.NSamples, number),
            new PropertyReadAndValue(LiveChart.FrequencyProperty, static c => c.Frequency, number),
            new PropertyReadAndValue(LiveChart.YAxisNameProperty, static c => c.YAxisName, new YAxisLabels([title], [PlotGenerators.Hex])),
            new PropertyReadAndValue(LiveChart.ObservablesProperty, static c => c.Observables, Array.Empty<IObservable<PlotNamedValue>>()),
            new PropertyReadAndValue(LiveChart.ReactivePlotSourcesProperty, static c => c.ReactivePlotSources, Array.Empty<IReactivePlotSource>()),
            new PropertyReadAndValue(LiveChart.SignalObservablesWithTimeStampProperty, static c => c.SignalObservablesWithTimeStamp, Array.Empty<IObservable<PlotSeriesPoints>>()),
            new PropertyReadAndValue(LiveChart.DataLoggerObservablesWithPointsProperty, static c => c.DataLoggerObservablesWithPoints, Array.Empty<IObservable<CappedSeriesValues>>()),
            new PropertyReadAndValue(LiveChart.SignalObservablesWithPointsProperty, static c => c.SignalObservablesWithPoints, Array.Empty<IObservable<PlotSeriesPoints>>()),
            new PropertyReadAndValue(LiveChart.ScatterObservablesWithTimeStampProperty, static c => c.ScatterObservablesWithTimeStamp, Array.Empty<IObservable<PlotSeriesPoints>>()),
            new PropertyReadAndValue(LiveChart.DataWithTimeStampProperty, static c => c.DataWithTimeStamp, points),
            new PropertyReadAndValue(LiveChart.SignalWithPointsProperty, static c => c.SignalWithPoints, points),
            new PropertyReadAndValue(LiveChart.SignalsWithPointsProperty, static c => c.SignalsWithPoints, new[] { points }),
            new PropertyReadAndValue(LiveChart.ScatterWithPointsProperty, static c => c.ScatterWithPoints, new PlotSeriesPoints(title, Pair, Pair, 0)),
        ];
    }
}
