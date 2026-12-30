// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
#if REACTIVE_SHIM
using ReactiveList.Reactive.Collections;
#else
using ReactiveList.Collections;
#endif
using CrissCross.Plot;
using Microsoft.Maui.Controls;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif
using ReactiveUI.SourceGenerators;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#else
namespace CrissCross.Maui.Plot;
#endif

/// <summary>What a MAUI chart view model needs from its plot view and layout.</summary>
public partial class LiveChartViewModel
{
    /// <summary>The subscriptions that move plot lines between Y axes. They end when the plot lines are removed.</summary>
    private readonly List<IDisposable> _axisSubscriptions = [];

    /// <summary>The plot view that draws the chart.</summary>
    private MauiPlot? _mauiPlot1;

    /// <summary>Gets or sets a value indicating whether the right property panel is visible.</summary>
    [Reactive]
    private bool _rightPropertyVisibility;

    /// <summary>Initializes a new instance of the <see cref="LiveChartViewModel"/> class.</summary>
    /// <param name="grid">The grid that hosts the chart view, or <see langword="null"/> to create the chart without adding it to a grid.</param>
    /// <remarks>The constructor sets up the chart axes, the dark theme, the UI collections and the commands needed for an
    /// interactive chart. If <paramref name="grid"/> is not <see langword="null"/>, its child elements are removed and the
    /// chart view is added to it.</remarks>
    public LiveChartViewModel(Grid? grid)
    {
        InitializeChart(grid);
        AxesSetup(); // axes colors setup
        ApplyTheme(CurrentTheme);
        Initializations2();
        LinePropCommand = ReactiveCommand.Create(CollapseRightPropertyPanel);
        _ = LinePropCommand.DisposeWith(Disposables);
        ObservePlotSettings();
    }

    /// <summary>Gets the collection of Y-axis objects for the chart.</summary>
    /// <remarks>Use the collection for charts with several scales or overlaid data series. The chart clears it when the
    /// view model is created. The axes that the chart methods draw on and assign to data series are in
    /// <see cref="YAxisList"/>.</remarks>
    public ReactiveList<IYAxis> Axes { get; } = [];

    /// <summary>Gets or sets the plot view that draws the chart. Setting a different view raises a property change notification.</summary>
    public MauiPlot? MauiPlot1vm
    {
        get => _mauiPlot1;
        set => this.RaiseAndSetIfChanged(ref _mauiPlot1, value);
    }

    /// <summary>Gets or sets a value indicating whether the left panel is visible. The constructor sets it to <see langword="true"/>.</summary>
    public bool LeftPanelVisibility { get; set; }

    /// <summary>Gets the list of Y axes that data series are drawn against.</summary>
    /// <remarks>A data series selects an axis by its zero-based position in the list. The order of the list also follows the
    /// order in which the axes were added to the plot. The constructor creates three right-side axes. Use
    /// <see cref="YAxesSetup"/> to replace them.</remarks>
    public List<IYAxis> YAxisList { get; } = [];

    /// <summary>Gets the plot view that the shared chart members draw on.</summary>
    private MauiPlot? PlotView => MauiPlot1vm;

    /// <summary>Gets the Y axis that a new crosshair uses.</summary>
    private IYAxis CrosshairYAxis => FirstYAxis;

    /// <summary>Creates an action that scales all axes in a plot to fit the data.</summary>
    /// <returns>An action that rescales all axes of the plot in the <see cref="RenderPack"/> it receives, so that all data points are shown.</returns>
    /// <remarks>Use this action after you add, remove or change plot data. An axis keeps its earlier limits when scaling
    /// would give it a range that is empty or not finite.</remarks>
    public static Action<RenderPack> AutoScaleAll()
    {
        List<SavedAxisRange> previousRanges = [];
        return rp =>
        {
            previousRanges.Clear();
            foreach (var axis in rp.Plot.Axes.GetAxes())
            {
                previousRanges.Add(new(axis, axis.Min, axis.Max));
            }

            rp.Plot.Axes.AutoScale();
            foreach (var (axis, min, max) in previousRanges)
            {
                if (!HasFiniteRange(axis.Min, axis.Max))
                {
                    SetFiniteRange(axis, min, max);
                }
            }
        };
    }

    /// <summary>Replaces the bottom axis with one that shows date and time ticks.</summary>
    /// <remarks>Call this method when the plot shows time-based data. The new axis keeps the limits of an earlier date axis
    /// when they form a finite range. Otherwise it covers the current day. Items on the earlier bottom axis move to the new
    /// one, and the axis colors are set from the current theme. <see cref="MauiPlot1vm"/> must be set.</remarks>
    public void CreateAxisWithTimeStamp()
    {
        var plot = MauiPlot1vm!.Plot;
        using (plot.EnterSync())
        {
            var previousAxis = plot.Axes.Bottom;
            var today = DateTime.Today.ToOADate();
            var min = previousAxis is CrissCross.Plot.AxisPanels.DateTimeXAxis ? previousAxis.Min : today;
            var max = previousAxis is CrissCross.Plot.AxisPanels.DateTimeXAxis ? previousAxis.Max : today + 1;
            XAxis1 = new CrissCross.Plot.AxisPanels.DateTimeXAxis();
            SetFiniteRange(XAxis1, min, max, today, today + 1);
            plot.Axes.Remove(Edge.Bottom);
            plot.Axes.AddBottomAxis(XAxis1);
            plot.Axes.DefaultGrid.XAxis = XAxis1;
            MoveToXAxis(plot, previousAxis, XAxis1);
            SetXAxisColour();
        }

        IsXAxisDateTime = true;
    }

    /// <summary>Replaces the bottom axis with a numeric axis.</summary>
    /// <remarks>Call this method when the plot shows data with numeric X values, or to reset the bottom axis. The new axis
    /// keeps the earlier limits when they form a finite range. Otherwise it covers 0 to 1. Items on the earlier bottom axis
    /// move to the new one, and the axis colors are set from the current theme. <see cref="MauiPlot1vm"/> must be set.</remarks>
    public void CreateAxisWithPoints()
    {
        var plot = MauiPlot1vm!.Plot;
        using (plot.EnterSync())
        {
            var previousAxis = plot.Axes.Bottom;
            var min = previousAxis.Min;
            var max = previousAxis.Max;
            plot.Axes.Remove(previousAxis);
            XAxis1 = plot.Axes.AddBottomAxis();
            SetFiniteRange(XAxis1, min, max);
            plot.Axes.DefaultGrid.XAxis = XAxis1;
            MoveToXAxis(plot, previousAxis, XAxis1);
            SetXAxisColour();
        }

        IsXAxisDateTime = false;
    }

    /// <summary>Removes plot data, controls, crosshairs and labels and releases their resources.</summary>
    /// <remarks>Call this method to empty the plot. It clears everything drawn on the plot, disposes the plot lines,
    /// crosshairs and control menu items, and removes the labels. Afterwards <see cref="PlotLinesCollectionUI"/>,
    /// <see cref="ChartObjectsCollection"/>, <see cref="CrosshairCollection"/>, <see cref="ControlMenu"/> and
    /// <see cref="LabelCollection"/> are empty. Axis lines stay in <see cref="AxisLinesUI"/>.</remarks>
    public void ClearContent()
    {
        foreach (var subscription in _axisSubscriptions)
        {
            subscription.Dispose();
        }

        _axisSubscriptions.Clear();
        ClearAxisCrosshairs();
        MauiPlot1vm?.Plot.Clear();

        ListChanges.Run(ClearBoundLists);

        // LABELS
        ClearLabels();
    }

    /// <summary>Replaces the Y axes with new right-side axes that use the supplied names and colors, and hides the left axis.</summary>
    /// <param name="data">The axis names and their hexadecimal label colors, matched by position. When the lists differ in length, the extra entries are ignored.</param>
    public void YAxesSetup(YAxisLabels data)
    {
        var baseColor = ColorNames.Resolve(CurrentTheme.Axis);

        // hide left axis always, i just want right ones
        HideLeftAxis(baseColor);

        List<IYAxis> previousAxes = [.. YAxisList];
        ChartAxes.ReplaceRightAxes(MauiPlot1vm!.Plot, YAxisList, data.YNames, data.HexColors, in baseColor);
        MoveToYAxes(MauiPlot1vm!.Plot, previousAxes, YAxisList);
    }

    /// <summary>Releases the plot lines, crosshairs, axis lines and subscriptions of the chart.</summary>
    /// <param name="disposing"><see langword="true"/> to release managed resources; otherwise, <see langword="false"/>.</param>
    protected virtual void Dispose(bool disposing)
    {
        DisposalOperations.ReleaseManaged(
            this,
            disposing,
            static item =>
        {
            item.ClearContent();
            item.ClearAxisLines();
        });
        RxObjectOperations.Dispose(in _state, disposing);
    }

    /// <summary>Moves the items on one X axis to another. The caller holds the plot lock.</summary>
    /// <param name="plot">The plot that holds the items.</param>
    /// <param name="previousAxis">The axis to move from.</param>
    /// <param name="axis">The axis to move to.</param>
    private static void MoveToXAxis(PlotModel plot, IXAxis previousAxis, IXAxis axis)
    {
        foreach (var plottable in plot.PlottableList)
        {
            if (ReferenceEquals(plottable.Axes.XAxis, previousAxis))
            {
                plottable.Axes.XAxis = axis;
            }
        }
    }

    /// <summary>Moves the items on replaced Y axes to the new axis in the same position, or to the last one.</summary>
    /// <param name="plot">The plot that holds the items.</param>
    /// <param name="previousAxes">The replaced axes.</param>
    /// <param name="axes">The new axes. Nothing moves when there are none.</param>
    private static void MoveToYAxes(PlotModel plot, List<IYAxis> previousAxes, List<IYAxis> axes)
    {
        if (axes.Count == 0)
        {
            return;
        }

        using (plot.EnterSync())
        {
            foreach (var plottable in plot.PlottableList)
            {
                var index = previousAxes.IndexOf(plottable.Axes.YAxis);
                if (index < 0)
                {
                    continue;
                }

                var axis = axes[Math.Min(index, axes.Count - 1)];
                axis.IsVisible |= previousAxes[index].IsVisible;
                plottable.Axes.YAxis = axis;
            }
        }
    }

    /// <summary>Checks that two axis limits form a finite range that is not empty.</summary>
    /// <param name="min">The first limit.</param>
    /// <param name="max">The second limit.</param>
    /// <returns><see langword="true"/> when both limits and their difference are finite and the limits differ; otherwise, <see langword="false"/>.</returns>
    private static bool HasFiniteRange(double min, double max) => double.IsFinite(min) && double.IsFinite(max) && Math.Abs(max - min) > 0 && double.IsFinite(max - min);

    /// <summary>Sets the axis limits to the requested values, or to fallback values when the requested range cannot be used.</summary>
    /// <param name="axis">The axis to change.</param>
    /// <param name="min">The requested first limit.</param>
    /// <param name="max">The requested second limit.</param>
    /// <param name="fallbackMin">The first limit to use instead. The default is 0.</param>
    /// <param name="fallbackMax">The second limit to use instead. The default is 1.</param>
    private static void SetFiniteRange(IAxis axis, double min, double max, double fallbackMin = 0, double fallbackMax = 1)
    {
        axis.Min = HasFiniteRange(min, max) ? min : fallbackMin;
        axis.Max = HasFiniteRange(min, max) ? max : fallbackMax;
    }

    /// <summary>Creates the plot view and adds a date and time bottom axis.</summary>
    /// <param name="grid">The grid that hosts the plot view, or <see langword="null"/>.</param>
    private void InitializeChart(Grid? grid)
    {
        MauiPlot1vm = new();
        grid?.Children.Clear();
        grid?.Children.Add(MauiPlot1vm);
        LeftPanelVisibility = true;
        XAxis1 = MauiPlot1vm.Plot.Axes.AddBottomAxis();
        CreateAxisWithTimeStamp();
    }

    /// <summary>Disposes the plot lines and menu entries, and empties the lists that controls bind to.</summary>
    private void ClearBoundLists()
    {
        DisposePlotLines();
        ChartObjectsCollection.Clear();
        DisposeControlMenu();
    }

    /// <summary>Hides the right property panel.</summary>
    private void CollapseRightPropertyPanel() => RightPropertyVisibility = false;
}
