// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot;
using SkiaSharp.Views.Maui;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif

#if REACTIVE_SHIM
using static ReactiveUI.Binding.Reactive.ReactiveUIBindingExtensions;
#else
using static ReactiveUI.Binding.ReactiveUIBindingExtensions;
#endif

using Color = CrissCross.Plot.Color;
using Colors = CrissCross.Plot.Colors;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#else
namespace CrissCross.Maui.Plot;
#endif

/// <summary>How a MAUI chart adds plot lines and follows the pointer.</summary>
public partial class LiveChartViewModel
{
    /// <summary>Adds each line in <see cref="AxisLinesUI"/> to the plot.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The Y axis index of a line does not exist in <see cref="YAxisList"/>.</exception>
    /// <remarks>The method attaches each line to its Y axis and to the bottom X axis. It does nothing when there are no
    /// axis lines.</remarks>
    public void InitializeAxisLines()
    {
        if (AxisLinesUI.Count == 0)
        {
            return;
        }

        foreach (var item in AxisLinesUI)
        {
            // An item with an unknown orientation has no line.
            if (item.AxisLine is not { } line)
            {
                continue;
            }

            // The axis is read first, so that a wrong axis number leaves nothing on the plot.
            var verticalAxis = YAxisList[item.Axis];

            // A line adds itself to its plot, and is only missing after the plot was cleared.
            var plot = MauiPlot1vm!.Plot;
            if (!plot.PlottableList.Contains(line))
            {
                _ = plot.Add.Plottable(line);
            }

            line.Axes.YAxis = verticalAxis;
            line.Axes.XAxis = XAxis1;
        }
    }

    /// <summary>Gets the drawn chart item from a plot UI element.</summary>
    /// <param name="newItem">The plot UI element.</param>
    /// <returns>The item that the element draws on the plot.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="newItem"/> is null or is not a supported plot UI element.</exception>
    private static IPlottable GetPlottable(object newItem) =>
        newItem switch
        {
            SignalUI signal => signal.PlotLine!,
            ScatterUI scatter => scatter.PlotLine!,
            DataLoggerUI logger => logger.PlotLine!,
            SignalXY_UI signalXY => signalXY.PlotLine!,
            StreamerUI streamer => streamer.PlotLine!,
            _ => throw new ArgumentNullException(nameof(newItem)),
        };

    /// <summary>Replaces the bottom axis with one of the wanted type.</summary>
    /// <param name="isXAxisDateTime"><see langword="true"/> for a date and time axis; <see langword="false"/> for a numeric axis.</param>
    private void ConfigureXAxis(bool isXAxisDateTime)
    {
        if (isXAxisDateTime)
        {
            CreateAxisWithTimeStamp();
            return;
        }

        CreateAxisWithPoints();
    }

    /// <summary>Creates one plot line, assigns its Y axis and adds it to the chart collection.</summary>
    /// <typeparam name="T">The data item type.</typeparam>
    /// <param name="plotLine">The data item for the plot line.</param>
    /// <param name="getYAxis">The function that selects the Y axis.</param>
    /// <param name="createPlotUI">The function that creates the plot UI element.</param>
    /// <exception cref="ArgumentNullException">The created plot UI element is null or is not supported.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The selected Y axis index does not exist.</exception>
    private void AddGenericPlotLine<T>(T plotLine, Func<T, object> getYAxis, Func<T, object> createPlotUI)
    {
        // A wrong axis number is rejected before the line is drawn, so that it leaves nothing on the plot.
        var axisSource = getYAxis(plotLine);
        if (axisSource is int index)
        {
            _ = ChartAxes.ShowAxis(YAxisList, index);
        }

        var newItem = createPlotUI(plotLine);
        var line = GetPlottable(newItem);
        var lineUI = (IPlottableUI)newItem;
        AssignYAxis(axisSource, line, lineUI);
        AddSeries(lineUI);
    }

    /// <summary>Assigns a Y axis to a plot line from an index or from a stream of indexes.</summary>
    /// <param name="axisSource">An <see cref="int"/> index or an observable of <see cref="int"/>. Any other value selects the first axis.</param>
    /// <param name="line">The drawn plot line.</param>
    /// <param name="lineUI">The plot UI element.</param>
    /// <exception cref="ArgumentOutOfRangeException">The index does not exist.</exception>
    private void AssignYAxis(object axisSource, IPlottable line, IPlottableUI lineUI)
    {
        if (axisSource is IObservable<int> observable)
        {
            _axisSubscriptions.Add(
                observable
                    .DistinctUntilChanged()
                    .ObserveOn(RxSchedulers.MainThreadScheduler)
                    .SubscribeSynchronized(MauiPlot1vm!.Plot, axis => AssignYAxis(axis, line, lineUI)));
            return;
        }

        if (axisSource is int axis)
        {
            AssignYAxis(axis, line, lineUI);
            return;
        }

        AssignDefaultYAxis(line, lineUI);
    }

    /// <summary>Attaches a plot line, its marker, marker text and crosshair to the Y axis at an index.</summary>
    /// <param name="axis">The zero-based Y axis index.</param>
    /// <param name="line">The drawn plot line.</param>
    /// <param name="lineUI">The plot UI element.</param>
    /// <exception cref="ArgumentOutOfRangeException">The index does not exist.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void AssignYAxis(int axis, IPlottable line, IPlottableUI lineUI) =>
        ChartAxes.MoveSeries(lineUI, line, ChartAxes.ShowAxis(YAxisList, axis));

    /// <summary>Assigns the first Y axis to a plot line.</summary>
    /// <param name="line">The drawn plot line.</param>
    /// <param name="lineUI">The plot UI element.</param>
    /// <exception cref="ArgumentOutOfRangeException">There are no Y axes.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void AssignDefaultYAxis(IPlottable line, IPlottableUI lineUI) => AssignYAxis(0, line, lineUI);

    /// <summary>Watches mouse and touch events on the plot and sends the matching plot coordinates to <see cref="MouseCoordinatesObservable"/>.</summary>
    /// <remarks>Each touch event on the plot surface sends the current coordinates to subscribers. The event stream retries
    /// after errors. An error raised while sending the coordinates is logged. The subscription ends when the view model's
    /// disposables are disposed. Call this method while the view model is being set up so that coordinate updates are
    /// available.</remarks>
    private void InitializeMouseObservable()
    {
        // The handler is removed from the view that it was added to, even when MauiPlot1vm has changed since.
        var view = MauiPlot1vm!;
        _ = EventSignal
            .From<EventHandler<SKTouchEventArgs>, SKTouchEventArgs>(
                static handler => handler.Invoke,
                handler => view.Touch += handler,
                handler => view.Touch -= handler)
            .Retry(int.MaxValue)
            .Subscribe(e =>
            {
                var position = e.Location;
                SendPointerPosition(new(position.X, position.Y));
            })
            .DisposeWith(Disposables);
    }
}
