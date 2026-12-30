// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.Plot;
#else
using CrissCross.Avalonia.Plot;
#endif
using CrissCross.Plot.Plottables;

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Exercises native Avalonia pointer routing for plot markers and crosshair dragging.</summary>
public sealed partial class LiveChartTests
{
    /// <summary>The tested axis maximum.</summary>
    private const double AxisMaximum = 4;

    /// <summary>The dragged crosshair coordinate.</summary>
    private const double DragCoordinate = 2;

    /// <summary>The coordinate of the crosshair on both axes.</summary>
    private const double Near = 1;

    /// <summary>A coordinate away from the crosshair.</summary>
    private const double Far = 3;

    /// <summary>Verifies native Ctrl-click, hover tooltip, and crosshair dragging.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    [Cultures]
    public async Task NativePointer_AddsMarkerAndDragsCrosshair()
    {
        var chart = new LiveChart();
        using var vm = chart.ViewModel!;
        var window = new Window { Content = chart };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        var control = vm.AvaPlot1vm!;
        var plot = control.Plot;
        plot.Axes.ContinuouslyAutoscale = false;
        plot.Axes.SetLimitsX(0, AxisMaximum, vm.XAxis1);
        plot.Axes.SetLimitsY(0, AxisMaximum, vm.YAxisList[0]);
        vm.AddCrosshair();
        var crosshair = vm.CrosshairCollection[0].PlotLine!;
        crosshair.X = 1;
        crosshair.Y = 1;
        _ = plot.GetImage((int)control.Bounds.Width, (int)control.Bounds.Height);
        var startPixel = plot.GetPixel(new(1, DragCoordinate), vm.XAxis1, vm.YAxisList[0]);
        var endPixel = plot.GetPixel(new(DragCoordinate, DragCoordinate), vm.XAxis1, vm.YAxisList[0]);
        var start = control.TranslatePoint(new(startPixel.X, startPixel.Y), window)!.Value;
        var end = control.TranslatePoint(new(endPixel.X, endPixel.Y), window)!.Value;
        window.MouseDown(end, MouseButton.Left, RawInputModifiers.Control);
        window.MouseUp(end, MouseButton.Left, RawInputModifiers.Control);
        var markerCount = vm.LabelCollection.Count;
        window.MouseMove(start);
        var tooltip = ToolTip.GetTip(control)?.ToString();
        window.MouseDown(start, MouseButton.Left);
        window.MouseMove(end, RawInputModifiers.LeftMouseButton);
        window.MouseUp(end, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
        var finalX = crosshair.X;
        window.Close();
        var observed = new MarkerCountTooltipAndFinalX(markerCount, tooltip, finalX);
        await Assert.That(observed.MarkerCount).IsEqualTo(1);
        await Assert.That(observed.Tooltip).Contains("X:");
        await Assert.That(observed.FinalX).IsGreaterThan(1);
    }

    /// <summary>Checks that Ctrl with the right button adds no coordinate marker. Only the left button adds one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    [Cultures]
    public async Task CtrlWithTheRightButton_AddsNoMarker()
    {
        var chart = new LiveChart();
        using var vm = chart.ViewModel!;
        var window = new Window { Content = chart };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        var control = vm.AvaPlot1vm!;
        var plot = control.Plot;
        plot.Axes.ContinuouslyAutoscale = false;
        plot.Axes.SetLimitsX(0, AxisMaximum, vm.XAxis1);
        plot.Axes.SetLimitsY(0, AxisMaximum, vm.YAxisList[0]);
        _ = plot.GetImage((int)control.Bounds.Width, (int)control.Bounds.Height);
        var pixel = plot.GetPixel(new(DragCoordinate, DragCoordinate), vm.XAxis1, vm.YAxisList[0]);
        var at = control.TranslatePoint(new(pixel.X, pixel.Y), window)!.Value;
        window.MouseDown(at, MouseButton.Right, RawInputModifiers.Control);
        window.MouseUp(at, MouseButton.Right, RawInputModifiers.Control);
        Dispatcher.UIThread.RunJobs();
        var afterTheRightButton = vm.LabelCollection.Count;
        window.MouseDown(at, MouseButton.Left, RawInputModifiers.Control);
        window.MouseUp(at, MouseButton.Left, RawInputModifiers.Control);
        Dispatcher.UIThread.RunJobs();
        var afterTheLeftButton = vm.LabelCollection.Count;
        window.Close();

        await Assert.That(afterTheRightButton).IsEqualTo(0);
        await Assert.That(afterTheLeftButton).IsEqualTo(1);
    }

    /// <summary>
    /// Checks that where a chart with dates is moved past the last date, the pointer adds no marker, shows no
    /// coordinates and moves no upright line, as on every other desktop UI framework.
    /// </summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    [Cultures]
    public async Task PastTheLastDate_ThePointerShowsNoDateAndMovesNoUprightLine()
    {
        const double First = 3_000_000;
        var chart = new LiveChart();
        using var vm = chart.ViewModel!;
        var window = new Window { Content = chart };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        var control = vm.AvaPlot1vm!;
        var plot = control.Plot;
        vm.IsXAxisDateTime = true;
        plot.Axes.ContinuouslyAutoscale = false;
        plot.Axes.SetLimitsX(First, First + AxisMaximum, vm.XAxis1);
        plot.Axes.SetLimitsY(0, AxisMaximum, vm.YAxisList[0]);
        vm.AddCrosshair();
        var crosshair = vm.CrosshairCollection[0].PlotLine!;
        crosshair.X = First + 1;
        crosshair.Y = 1;
        _ = plot.GetImage((int)control.Bounds.Width, (int)control.Bounds.Height);
        var startPixel = plot.GetPixel(new(First + 1, DragCoordinate), vm.XAxis1, vm.YAxisList[0]);
        var endPixel = plot.GetPixel(new(First + DragCoordinate, DragCoordinate), vm.XAxis1, vm.YAxisList[0]);
        var start = control.TranslatePoint(new(startPixel.X, startPixel.Y), window)!.Value;
        var end = control.TranslatePoint(new(endPixel.X, endPixel.Y), window)!.Value;
        window.MouseDown(end, MouseButton.Left, RawInputModifiers.Control);
        window.MouseUp(end, MouseButton.Left, RawInputModifiers.Control);
        window.MouseMove(start);
        window.MouseDown(start, MouseButton.Left);
        window.MouseMove(end, RawInputModifiers.LeftMouseButton);
        window.MouseUp(end, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
        var moved = crosshair.X;
        window.Close();
        var observed = new MarkersHasTipAndMoved(vm.LabelCollection.Count, ToolTip.GetTip(control) is string, moved);

        await Assert.That(observed.Markers).IsEqualTo(0);
        await Assert.That(observed.HasTip).IsFalse();
        await Assert.That(BitConverter.DoubleToInt64Bits(observed.Moved)).IsEqualTo(BitConverter.DoubleToInt64Bits(First + 1));
    }

    /// <summary>Checks the pointer shows which way a line can be dragged, and drags a level line on an unlocked plot.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    [Cultures]
    public async Task CrosshairLines_ShowTheirCursorAndDrag()
    {
        using var stage = new Stage();
        stage.Window.MouseMove(stage.At(Far, Far));
        var empty = stage.Cursor;
        stage.Window.MouseMove(stage.At(Near, Far));
        var upright = stage.Cursor;
        stage.Window.MouseMove(stage.At(Far, Near));
        var level = stage.Cursor;
        stage.Drag(stage.At(Far, Far), stage.At(DragCoordinate, DragCoordinate));
        var untouched = new XAndY(stage.Line.X, stage.Line.Y);
        SettingsPanel.Press(stage.Chart, "Follow / explore data");
        stage.Drag(stage.At(Far, Near), stage.At(Far, DragCoordinate));
        var observed = new CrosshairLinesShowTheirCursorAndDragObservation(empty, upright, level, untouched, stage.Line.Y > Near);

        await Assert.That(observed.Empty).IsEqualTo("Arrow");
        await Assert.That(observed.Upright).IsEqualTo("SizeWestEast");
        await Assert.That(observed.Level).IsEqualTo("SizeNorthSouth");
        await Assert.That(observed.Untouched).IsEqualTo(new(Near, Near));
        await Assert.That(observed.Dragged).IsTrue();
    }

    /// <summary>Checks a line that cannot be dragged stays put and leaves the pointer alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    [Cultures]
    public async Task FixedLines_AreNotDragged()
    {
        using var stage = new Stage();
        stage.Line.HorizontalLine.IsDraggable = false;
        stage.Window.MouseMove(stage.At(Far, Far));
        stage.Window.MouseMove(stage.At(Far, Near));
        stage.Drag(stage.At(Far, Near), stage.At(Far, DragCoordinate));
        var observed = new CursorAndY(stage.Cursor, stage.Line.Y);

        await Assert.That(observed).IsEqualTo(new("Arrow", Near));
    }

    /// <summary>Checks a listener that fails on a moved pointer is logged, with or without a vertical axis.</summary>
    /// <param name="hasAxis">Whether the chart still has a vertical axis of its own.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    [Cultures]
    [Arguments(true)]
    [Arguments(false)]
    public async Task MovedPointer_LogsAListenerThatFails(bool hasAxis)
    {
        using var stage = new Stage();
        var model = stage.Chart.ViewModel!;
        var start = stage.At(Far, Far);
        RecordingLogger logger = new();
        model.Logger = logger;
        var count = 0;
        using var listener = model.MouseCoordinatesObservable.Subscribe(_ =>
        {
            count++;
            throw new InvalidOperationException(nameof(model));
        });
        if (!hasAxis)
        {
            model.YAxisList.Clear();
        }

        stage.Window.MouseMove(start);
        var (heard, logged) = new CountAndErrors(count, logger.Errors);

        using (Assert.Multiple())
        {
            await Assert.That(heard).IsEqualTo(1);
            await Assert.That(logged).IsEqualTo(1);
        }
    }

    /// <summary>Counts the errors that are logged.</summary>
    private sealed class RecordingLogger : Microsoft.Extensions.Logging.ILogger
    {
        /// <summary>Gets the number of errors.</summary>
        public int Errors { get; private set; }

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull => null;

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public bool IsEnabled(Microsoft.Extensions.Logging.LogLevel logLevel) => true;

        /// <inheritdoc/>
        public void Log<TState>(
            Microsoft.Extensions.Logging.LogLevel logLevel,
            Microsoft.Extensions.Logging.EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter) => Errors += logLevel == Microsoft.Extensions.Logging.LogLevel.Error ? 1 : 0;
    }

    /// <summary>A chart in a window with one crosshair and axes from 0 to the maximum.</summary>
    private sealed class Stage : IDisposable
    {
        /// <summary>The view model of the chart.</summary>
        private readonly LiveChartViewModel _model;

        /// <summary>Initializes a new instance of the <see cref="Stage"/> class.</summary>
        public Stage()
        {
            _model = Chart.ViewModel!;
            Window = new() { Content = Chart };
            Window.Show();
            Dispatcher.UIThread.RunJobs();
            Window.UpdateLayout();
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();
            var control = _model.AvaPlot1vm!;
            control.Plot.Axes.ContinuouslyAutoscale = false;
            control.Plot.Axes.SetLimitsX(0, AxisMaximum, _model.XAxis1);
            control.Plot.Axes.SetLimitsY(0, AxisMaximum, _model.YAxisList[0]);
            _model.AddCrosshair();
            Line = _model.CrosshairCollection[0].PlotLine!;
            Line.X = Near;
            Line.Y = Near;
            _ = control.Plot.GetImage((int)control.Bounds.Width, (int)control.Bounds.Height);
        }

        /// <summary>Gets the chart.</summary>
        public LiveChart Chart { get; } = new();

        /// <summary>Gets the window.</summary>
        public Window Window { get; }

        /// <summary>Gets the crosshair.</summary>
        public Crosshair Line { get; }

        /// <summary>Gets the name of the pointer cursor over the plot.</summary>
        public string? Cursor => Chart.FindControl<Grid>("MainChartGrid")!.Cursor?.ToString();

        /// <summary>Gets the window position of a plot coordinate.</summary>
        /// <param name="x">The X value.</param>
        /// <param name="y">The Y value.</param>
        /// <returns>The position.</returns>
        public Point At(double x, double y)
        {
            var control = _model.AvaPlot1vm!;
            var pixel = control.Plot.GetPixel(new(x, y), _model.XAxis1, _model.YAxisList[0]);
            return control.TranslatePoint(new(pixel.X, pixel.Y), Window)!.Value;
        }

        /// <summary>Drags the pointer with the left button.</summary>
        /// <param name="from">Where the button goes down.</param>
        /// <param name="to">Where it comes up.</param>
        public void Drag(Point from, Point to)
        {
            Window.MouseDown(from, MouseButton.Left);
            Window.MouseMove(to, RawInputModifiers.LeftMouseButton);
            Window.MouseUp(to, MouseButton.Left);
            Dispatcher.UIThread.RunJobs();
        }

        /// <inheritdoc/>
        public void Dispose()
        {
            Window.Close();
            _model.Dispose();
        }
    }
}
