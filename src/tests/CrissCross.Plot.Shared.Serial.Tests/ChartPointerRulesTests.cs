// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !PLOT_MAUI
using System.Globalization;
using CrissCross.Plot;
using CrissCross.Plot.Shared.Tests;
using PlotCursor = CrissCross.Plot.Cursor;
using PlotModel = CrissCross.Plot.Plot;

#if PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot.Tests;
#else
namespace CrissCross.WPF.Plot.Tests;
#endif

/// <summary>Tests of <see cref="ChartPointerRules"/>, the pointer rules that every desktop chart shares.</summary>
public sealed class ChartPointerRulesTests
{
    /// <summary>The width the plot is drawn at.</summary>
    private const int Width = 400;

    /// <summary>The height the plot is drawn at.</summary>
    private const int Height = 300;

    /// <summary>The name of the series used.</summary>
    private const string SeriesName = "Speed";

    /// <summary>The distance from the pointer within which a line is found, as the chart uses it.</summary>
    private const int Radius = 5;

    /// <summary>An X value far outside the dates that a date axis can show.</summary>
    private const double BeyondDates = 1e12;

    /// <summary>An X value that a date axis shows as a day in the year 2026.</summary>
    private const double ADate = 46_000;

    /// <summary>The size of the axis ranges the plot is drawn with.</summary>
    private const double View = 10;

    /// <summary>A pointer position inside the data area of the plot.</summary>
    private static readonly Pixel Inside = new(200F, 150F);

    /// <summary>Verifies that the sources share a date axis only when every one that names its axis names one date kind.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UsesDateAxis_NeedsOneKindOfDateAxis()
    {
        var dates = ReactivePlotSource.FromDateTimeLive(new(SeriesName, 0), Observable.Empty<TimestampedValue>());
        var numbers = ReactivePlotSource.FromLive(new(SeriesName, 0), Observable.Empty<PlotDataPoint>());
        var unknown = ReactivePlotSource.FromUpdates(new(SeriesName, 0), PlotType.Signal, Observable.Empty<ReactivePlotUpdate>());
        IReactivePlotSource[] onlyDates = [dates];
        IReactivePlotSource[] datesAndUnknown = [dates, unknown];
        IReactivePlotSource[] mixed = [dates, numbers];
        IReactivePlotSource[] onlyNumbers = [numbers];
        IReactivePlotSource[] none = [];

        await Assert.That(ChartPointerRules.UsesDateAxis(onlyDates)).IsTrue();
        await Assert.That(ChartPointerRules.UsesDateAxis(datesAndUnknown)).IsTrue();
        await Assert.That(ChartPointerRules.UsesDateAxis(mixed)).IsFalse();
        await Assert.That(ChartPointerRules.UsesDateAxis(onlyNumbers)).IsFalse();
        await Assert.That(ChartPointerRules.UsesDateAxis(none)).IsFalse();
    }

    /// <summary>Verifies that the cursor over an axis line says which way the line can be dragged.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DragCursor_SaysWhichWayALineDrags()
    {
        using PlotModel plot = new();
        var upright = plot.Add.VerticalLine(1);
        upright.IsDraggable = true;
        var level = plot.Add.HorizontalLine(1);
        level.IsDraggable = true;
        var still = plot.Add.VerticalLine(1);

        await Assert.That(ChartPointerRules.DragCursor(null)).IsEqualTo(PlotCursor.Arrow);
        await Assert.That(ChartPointerRules.DragCursor(upright)).IsEqualTo(PlotCursor.SizeWestEast);
        await Assert.That(ChartPointerRules.DragCursor(level)).IsEqualTo(PlotCursor.SizeNorthSouth);
        await Assert.That(ChartPointerRules.DragCursor(still)).IsEqualTo(PlotCursor.Arrow);
    }

    /// <summary>Verifies that the chart takes a date axis for date sources and a number axis for the rest.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task ConfigureXAxis_ChoosesDatesOrNumbers()
    {
        using var chart = new ChartHost();
        IReactivePlotSource[] dates = [ReactivePlotSource.FromDateTimeLive(new(SeriesName, 0), Observable.Empty<TimestampedValue>())];
        IReactivePlotSource[] numbers = [ReactivePlotSource.FromLive(new(SeriesName, 0), Observable.Empty<PlotDataPoint>())];

        ChartPointerRules.ConfigureXAxis(chart.Model, dates);
        var withDates = chart.Model.IsXAxisDateTime;
        ChartPointerRules.ConfigureXAxis(chart.Model, numbers);
        var withNumbers = chart.Model.IsXAxisDateTime;

        await Assert.That(withDates).IsTrue();
        await Assert.That(withNumbers).IsFalse();
    }

    /// <summary>Verifies that only signal series follow the choice to show the values under the pointer.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task SynchronizePointerValues_MarksEverySignalSeries()
    {
        using var chart = new ChartHost();
        chart.Model.InitializeLinesForSignalPoints([new PlotSeriesPoints(SeriesName, [0], [1], 0)]);
        var lines = chart.Model.PlotLinesCollectionUI;

        ChartPointerRules.SynchronizePointerValues(chart.Model.SeriesSettings, lines, true);
        var shown = lines[0].ChartSettings.IsCrossHairVisible;
        ChartPointerRules.SynchronizePointerValues(chart.Model.SeriesSettings, lines, false);
        var hidden = lines[0].ChartSettings.IsCrossHairVisible;

        await Assert.That(shown).IsTrue();
        await Assert.That(hidden).IsFalse();
    }

    /// <summary>Verifies that a press that asks for a marker adds one, and that a press on empty space picks up nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task Press_AddsAMarkerOrPicksUpNothing()
    {
        using var chart = new ChartHost();
        var model = chart.Model;
        model.CreateAxisWithPoints();
        Draw(model, 0, View);
        var labelsAtFirst = model.LabelCollection.Count;

        var afterMarker = ChartPointerRules.Press(model, Inside, true);
        var labels = model.LabelCollection.Count;
        var afterPlainPress = ChartPointerRules.Press(model, Inside, false);
        var withoutModel = ChartPointerRules.Press(null, Inside, false);

        await Assert.That(afterMarker).IsNull();
        await Assert.That(labels).IsEqualTo(labelsAtFirst + 1);
        await Assert.That(afterPlainPress).IsNull();
        await Assert.That(withoutModel).IsNull();
    }

    /// <summary>Verifies that a press on a crosshair line picks the line up and stops the plot from panning, until it is let go.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task Press_PicksUpTheLineUnderThePointer()
    {
        using var chart = new ChartHost();
        var model = chart.Model;
        var plot = model.PlotView!;
        model.CreateAxisWithPoints();
        model.AddCrosshair();
        plot.UserInputProcessor.Enable();
        Draw(model, 0, View);
        var crosshair = model.CrosshairCollection[0].PlotLine!;
        crosshair.Position = plot.Plot.GetCoordinates(Inside, model.XAxis1, model.FirstYAxis);

        var picked = ChartPointerRules.Press(model, Inside, false);
        var isEnabledWhileDragging = plot.UserInputProcessor.IsEnabled;
        ChartPointerRules.Release(model, locked: true);
        var isEnabledWhenLocked = plot.UserInputProcessor.IsEnabled;
        ChartPointerRules.Release(model, locked: false);

        await Assert.That(picked).IsSameReferenceAs(crosshair.HorizontalLine);
        await Assert.That(isEnabledWhileDragging).IsFalse();
        await Assert.That(isEnabledWhenLocked).IsFalse();
        await Assert.That(plot.UserInputProcessor.IsEnabled).IsTrue();
    }

    /// <summary>Verifies that the marker of a date axis is refused where the axis has no date, and that nothing is drawn there.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task AddCoordinateMarker_OnADateAxis_NeedsADate()
    {
        using var chart = new ChartHost();
        var model = chart.Model;
        model.CreateAxisWithTimeStamp();
        model.IsXAxisDateTime = true;
        Draw(model, BeyondDates, BeyondDates + 1);
        var labelsAtFirst = model.LabelCollection.Count;

        ChartPointerRules.AddCoordinateMarker(model, Inside);
        var withoutADate = model.LabelCollection.Count;
        var hoverWithoutADate = ChartPointerRules.HoverText(model, Inside);
        Draw(model, ADate, ADate + 1);
        ChartPointerRules.AddCoordinateMarker(model, Inside);
        var hoverWithADate = ChartPointerRules.HoverText(model, Inside);

        await Assert.That(withoutADate).IsEqualTo(labelsAtFirst);
        await Assert.That(hoverWithoutADate).IsNull();
        await Assert.That(model.LabelCollection.Count).IsEqualTo(labelsAtFirst + 1);
        await Assert.That(hoverWithADate).IsNotNull();
    }

    /// <summary>Verifies that the text under the pointer gives the coordinates in the current culture.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task HoverText_GivesTheCoordinates()
    {
        using var chart = new ChartHost();
        var model = chart.Model;
        model.CreateAxisWithPoints();
        model.IsXAxisDateTime = false;
        Draw(model, 0, View);
        var coordinates = model.PlotView!.Plot.GetCoordinates(Inside, model.XAxis1, model.FirstYAxis);

        var text = ChartPointerRules.HoverText(model, Inside);

        await Assert.That(text).IsEqualTo(
            $"X: {coordinates.X.ToString("F3", CultureInfo.CurrentCulture)}{Environment.NewLine}Y: {coordinates.Y:F3}");
    }

    /// <summary>Verifies that a dragged line follows the pointer and shows where it is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task Drag_MovesTheLineToThePointer()
    {
        using var chart = new ChartHost();
        var model = chart.Model;
        var plot = model.PlotView!.Plot;
        model.CreateAxisWithPoints();
        model.IsXAxisDateTime = false;
        var level = plot.Add.HorizontalLine(double.MaxValue);
        var upright = plot.Add.VerticalLine(double.MaxValue);
        Draw(model, 0, View);
        var under = plot.GetCoordinateRect(Inside.X, Inside.Y, radius: Radius, model.XAxis1, model.FirstYAxis);

        ChartPointerRules.Drag(model, level, Inside);
        ChartPointerRules.Drag(model, upright, Inside);

        await Assert.That(BitConverter.DoubleToInt64Bits(level.Y)).IsEqualTo(BitConverter.DoubleToInt64Bits(under.VerticalCenter));
        await Assert.That(level.Text).IsEqualTo($"{level.Y:0.00}");
        await Assert.That(BitConverter.DoubleToInt64Bits(upright.X)).IsEqualTo(BitConverter.DoubleToInt64Bits(under.HorizontalCenter));
        await Assert.That(upright.Text).IsEqualTo($"{upright.X:0.00}");
    }

    /// <summary>Verifies that a line dragged across a date axis shows a date, and stays where it is where the axis has none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task Drag_OnADateAxis_NeedsADate()
    {
        const double Start = 1;
        using var chart = new ChartHost();
        var model = chart.Model;
        var plot = model.PlotView!.Plot;
        model.CreateAxisWithTimeStamp();
        model.IsXAxisDateTime = true;
        var upright = plot.Add.VerticalLine(Start);
        Draw(model, BeyondDates, BeyondDates + 1);

        ChartPointerRules.Drag(model, upright, Inside);
        var withoutADate = upright.X;
        Draw(model, ADate, ADate + 1);
        ChartPointerRules.Drag(model, upright, Inside);

        await Assert.That(BitConverter.DoubleToInt64Bits(withoutADate)).IsEqualTo(BitConverter.DoubleToInt64Bits(Start));
        await Assert.That(upright.X).IsBetween(ADate, ADate + 1);
        await Assert.That(upright.Text).IsEqualTo(AxisDates.ToText(upright.X, "T"));
    }

    /// <summary>Gives the chart known axis limits and draws it, so that a pixel stands for a known coordinate.</summary>
    /// <param name="model">The view model of the chart.</param>
    /// <param name="left">The X value at the left edge.</param>
    /// <param name="right">The X value at the right edge.</param>
    private static void Draw(LiveChartViewModel model, double left, double right)
    {
        var plot = model.PlotView!.Plot;

        // A chart follows its data until it is unlocked, which would replace these limits when it is drawn.
        plot.Axes.ContinuouslyAutoscale = false;
        plot.Axes.SetLimitsX(left, right, model.XAxis1);
        plot.Axes.SetLimitsY(0, View, model.FirstYAxis);
        plot.RenderInMemory(Width, Height);
    }
}
#endif
