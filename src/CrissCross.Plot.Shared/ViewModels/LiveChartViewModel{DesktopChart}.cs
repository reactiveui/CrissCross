// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !PLOT_MAUI
#if REACTIVE_SHIM
using ReactiveList.Reactive.Collections;
#else
using ReactiveList.Collections;
#endif
#if !REACTIVE_SHIM
using ReactiveUI;
#endif
using CrissCross.Plot;
#if PLOT_AVALONIA
using Grid = global::Avalonia.Controls.Grid;
#elif PLOT_WINUI
using Grid = Microsoft.UI.Xaml.Controls.Grid;
#else
using Grid = System.Windows.Controls.Grid;
#endif

#if PLOT_AVALONIA && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#elif PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot;
#elif PLOT_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.Plot;
#elif PLOT_WINUI
namespace CrissCross.WinUI.Plot;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <content>How a desktop chart is created, emptied and released, and how its series find their Y axis.</content>
public partial class LiveChartViewModel
{
    /// <summary>Initializes a new instance of the <see cref="LiveChartViewModel"/> class.</summary>
    /// <param name="grid">The grid that hosts the plot control. Pass null to create the plot without placing it in a grid.</param>
    /// <remarks>This constructor creates the plot, applies the dark theme, sets up the axes and creates the commands.
    /// It also starts pointer position tracking. If the grid is not null, its child elements are removed before the plot is added.</remarks>
    public LiveChartViewModel(Grid grid)
    {
        Disposables.Add(AxisSubscriptions);
        var plot = CreatePlot(grid?.Name);
        ApplyTheme(ReactivePlotTheme.Dark);
        grid?.Children.Clear();
        grid?.Children.Add(plot);
        XAxis1 = plot.Plot.Axes.AddBottomAxis();
        CreateAxisWithTimeStamp();
        AxesSetup();
        ApplyTheme(CurrentTheme);
        Initializations2();
        LinePropCommand = ReactiveCommand.Create(CollapseRightPropertyPanel);
        _ = LinePropCommand.DisposeWith(Disposables);
        ObservePlotSettings();
    }

    /// <summary>Gets a collection of Y-axis objects.</summary>
    /// <remarks>The view model creates this collection empty. Its methods that set up the plot use <see cref="YAxisList"/> instead.
    /// Changing this collection does not add axes to the plot through those methods.</remarks>
    public ReactiveList<IYAxis> Axes { get; } = [];

    /// <summary>Gets the right-side Y axes of the chart.</summary>
    /// <remarks>A series selects its Y axis by its zero-based position in this list. The constructor creates three axes,
    /// and <see cref="YAxesSetup"/> replaces them.</remarks>
    public List<IYAxis> YAxisList { get; } = [];

    /// <summary>Gets the subscriptions that move the current series between Y axes.</summary>
    private CompositeDisposable AxisSubscriptions { get; } = [];

    /// <summary>Creates an action that automatically adjusts all axes in a plot to fit the current data.</summary>
    /// <returns>An action that rescales all axes of the plot in the supplied <see cref="RenderPack"/> to show all data points.</returns>
    public static Action<RenderPack> AutoScaleAll() => static rp => rp.Plot.Axes.AutoScale();

    /// <summary>Removes plot data, controls, and labels and releases their resources.</summary>
    /// <remarks>Call this method to empty the plot. It disposes the plot lines and control menu items and clears those two collections.
    /// It also clears the labels. It does not clear <see cref="CrosshairCollection"/> or <see cref="AxisLinesUI"/>.</remarks>
    public void ClearContent()
    {
        PlotView?.Plot.Clear();

        // A removed series must stop listening, or its stream could still show a Y axis.
        AxisSubscriptions.Clear();

        ListChanges.Run(ClearBoundLists);
        ClearLabels();
    }

    /// <summary>Refuses a fixed Y axis number that the chart does not have, and shows the axis that it names.</summary>
    /// <param name="axisSource">The Y axis of a series: an <see cref="int"/> index, or a stream of indexes.</param>
    /// <param name="axes">The Y axes of the chart.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="axisSource"/> is an index that is not the position of a Y axis.</exception>
    internal static void CheckFixedAxis(object axisSource, IReadOnlyList<IYAxis> axes)
    {
        if (axisSource is not int index)
        {
            return;
        }

        _ = ChartAxes.ShowAxis(axes, index);
    }

    /// <summary>Gets the Y axis number that a series starts on.</summary>
    /// <param name="axisSource">The Y axis of a series: an <see cref="int"/> index, or anything else for the first axis.</param>
    /// <returns>The zero-based index of the Y axis.</returns>
    internal static int FixedAxisIndex(object axisSource) => axisSource is int index ? index : 0;

    /// <summary>Checks that a series factory made a series that draws something.</summary>
    /// <param name="created">What the factory returned.</param>
    /// <param name="factoryName">The name of the factory argument, for the exception.</param>
    /// <returns>The series.</returns>
    /// <exception cref="ArgumentNullException">The factory returned no series, or a series with nothing to draw.</exception>
    internal static IPlottableUI RequirePlotItem(object? created, string factoryName) =>
        created is IPlottableUI series && series.GetPlottable() is not null ? series : throw new ArgumentNullException(factoryName);

    /// <summary>Releases the axis subscriptions and the other subscriptions of the chart.</summary>
    /// <param name="disposing"><see langword="true"/> to release managed resources.</param>
    protected virtual void Dispose(bool disposing) => RxObjectOperations.Dispose(in _state, disposing);

    /// <summary>Creates one series, draws it against its Y axis and adds it to the chart.</summary>
    /// <typeparam name="T">The data item type.</typeparam>
    /// <param name="plotLine">The data item of the series.</param>
    /// <param name="getYAxis">Selects the Y axis of the series: an index, or a stream of indexes.</param>
    /// <param name="createPlotUI">Creates the series.</param>
    /// <exception cref="ArgumentNullException">The created series is null or has nothing to draw.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The selected Y axis index does not exist.</exception>
    private void AddGenericPlotLine<T>(T plotLine, Func<T, object> getYAxis, Func<T, object> createPlotUI)
    {
        // A wrong axis number is rejected before the line is drawn, so that it leaves nothing on the plot.
        var axisSource = getYAxis(plotLine);
        CheckFixedAxis(axisSource, YAxisList);
        var lineUI = RequirePlotItem(createPlotUI(plotLine), nameof(createPlotUI));
        AssignYAxis(axisSource, lineUI);
        AddSeries(lineUI);
    }

    /// <summary>Draws a series against the Y axis that its source names, now and each time a stream names another.</summary>
    /// <param name="axisSource">An <see cref="int"/> index or an observable of <see cref="int"/>. Any other value selects the first axis.</param>
    /// <param name="lineUI">The series.</param>
    private void AssignYAxis(object axisSource, IPlottableUI lineUI)
    {
        if (axisSource is IObservable<int> observable)
        {
            _ = observable
                .DistinctUntilChanged()
                .ObserveOn(RxSchedulers.MainThreadScheduler)
                .SubscribeSynchronized(PlotView!.Plot, axis => AssignYAxisIndex(axis, lineUI))
                .DisposeWith(AxisSubscriptions);
            return;
        }

        AssignYAxisIndex(FixedAxisIndex(axisSource), lineUI);
    }

    /// <summary>Draws a series, its marker, marker text and crosshair against the Y axis at an index.</summary>
    /// <param name="axis">The zero-based Y axis index.</param>
    /// <param name="lineUI">The series.</param>
    private void AssignYAxisIndex(int axis, IPlottableUI lineUI)
    {
        var verticalAxis = ChartAxes.ShowAxis(YAxisList, axis);

        // A series can replace its plot item when new data arrives, so the current one is read here.
        ChartAxes.MoveSeries(lineUI, lineUI.GetPlottable()!, verticalAxis);
    }

    /// <summary>Disposes the plot lines and menu entries, and empties the lists that controls bind to.</summary>
    private void ClearBoundLists()
    {
        DisposePlotLines();
        DisposeControlMenu();
        ChartObjectsCollection.Clear();
    }
}
#endif
