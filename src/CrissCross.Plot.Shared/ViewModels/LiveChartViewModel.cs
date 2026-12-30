// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using ReactiveList.Reactive.Collections;
#else
using ReactiveList.Collections;
#endif
using CrissCross.Plot;
using CrissCross.Plot.Palettes;
using CrissCross.Plot.Plottables;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif
using ReactiveUI.SourceGenerators;
using Color = CrissCross.Plot.Color;

#if REACTIVE_SHIM
using static ReactiveUI.Binding.Reactive.ReactiveUIBindingExtensions;
#else
using static ReactiveUI.Binding.ReactiveUIBindingExtensions;
#endif

#if PLOT_MAUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#elif PLOT_MAUI
namespace CrissCross.Maui.Plot;
#elif PLOT_AVALONIA && REACTIVELIST_REACTIVE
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

/// <summary>The view model of a live chart. It manages the chart data, axes, labels and commands.</summary>
/// <remarks>Thread safety is not guaranteed; interactions should occur on the UI thread.</remarks>
[System.Diagnostics.DebuggerDisplay("LiveChartViewModel: {Axes}")]
public partial class LiveChartViewModel : ReactiveObject, IRxObject
{
    /// <summary>The upper boundary used for manual Y-axis scaling.</summary>
    private const double ManualYAxisMaximum = 100;

    /// <summary>The default number of right-side axes.</summary>
    private const int DefaultRightAxisCount = 3;

    /// <summary>The axis index used for temperature data.</summary>
    private const int TemperatureAxisIndex = 2;

    /// <summary>The primary axis label color.</summary>
    private const string PrimaryAxisColor = "#377eb8";

    /// <summary>Logs failures while publishing chart mouse coordinates.</summary>
    private static readonly Action<ILogger, Exception?> MouseLocationErrorLog = LoggerMessage.Define(
        LogLevel.Error,
        new(1, nameof(MouseLocationErrorLog)),
        "Mouse location error.");

    /// <summary>The series settings selected for editing, or <see langword="null"/> when none is selected.</summary>
    [Reactive]
    private ChartObjects? _selectedSetting;

    /// <summary>Whether crosshair pointer values are turned on.</summary>
    [Reactive]
    private bool _crossHairEnabled;

    /// <summary>The chart title. The default is a single space, which hides the title.</summary>
    [Reactive]
    private string _title = " ";

    /// <summary>The place where the legend is shown, such as the top or the right.</summary>
    [Reactive]
    private LegendPosition _legendPosition;

    /// <summary>The disposables and display name behind the <see cref="IRxObject"/> members.</summary>
    private RxObjectState _state = RxObjectOperations.CreateState();

    /// <summary>Gets the UI elements for the data series shown on the chart.</summary>
    /// <remarks>Each element draws one series and holds its appearance settings. <see cref="ClearContent"/> disposes and removes all elements.</remarks>
    public ReactiveList<IPlottableUI> PlotLinesCollectionUI { get; private set; } = [];

    /// <summary>Gets the chart object settings shown in the control menu.</summary>
    /// <remarks>The collection is reactive, so observers can track its changes. Thread safety is
    /// not guaranteed; access from multiple threads should be synchronized.</remarks>
    public ReactiveList<ChartObjects> ControlMenu { get; private set; } = [];

    /// <summary>Gets the axis lines managed by the chart. Call <see cref="InitializeAxisLines"/> to draw them.</summary>
    public ReactiveList<AxisLinesUI> AxisLinesUI { get; private set; } = [];

    /// <summary>Gets the collection of crosshair UI elements currently managed by the control.</summary>
    /// <remarks>The collection is reactive, allowing observers to track changes such as additions or removals
    /// of crosshair elements in real time. Use <see cref="AddCrosshair"/> to add a crosshair and <see cref="ClearAxisCrosshairs"/> to remove them all.</remarks>
    public ReactiveList<Crosshair_UI> CrosshairCollection { get; private set; } = [];

    /// <summary>Gets the collection of marker and text label pairs displayed on the plot.</summary>
    /// <remarks>The collection is reactive, so observers can track items that are added or removed. Each
    /// label contains a marker and its associated text label, allowing for dynamic annotation of the plot.
    /// This property is read-only; to modify the collection, use the methods of the underlying list.</remarks>
    public ReactiveList<PlotLabel> LabelCollection { get; private set; } = [];

    /// <summary>Gets the complete theme currently applied to the plot surface.</summary>
    public ReactivePlotTheme CurrentTheme { get; private set; } = ReactivePlotTheme.Dark;

    /// <summary>Gets editable settings for the attached reactive data series.</summary>
    public ReactiveList<ReactivePlotSeriesSettings> SeriesSettings { get; } = [];

    /// <summary>Gets or sets the observable stream for mouse coordinate updates.</summary>
    /// <remarks>Subscribers to this observable receive notifications whenever the mouse coordinates change.
    /// The stream emits values of type <see cref="Coordinates"/> representing the current mouse position.</remarks>
    public Signal<Coordinates> MouseCoordinatesObservable { get; set; } = new();

    /// <summary>Gets the command that closes the right property panel.</summary>
    /// <remarks>Run this command in response to user interaction. It sets the right property panel visibility to <see langword="false"/>.
    /// The command does not require input parameters and does not produce a result value.
    /// It is intended for use in reactive UI scenarios where command binding is supported.</remarks>
    public ReactiveCommand<Unit, Unit> LinePropCommand { get; }

    /// <summary>Gets or sets the horizontal (X) axis used for plotting data on the chart.</summary>
    public IXAxis XAxis1 { get; set; } = null!;

    /// <summary>Gets or sets the logger used for chart diagnostics.</summary>
    public ILogger Logger { get; set; } = NullLogger.Instance;

    /// <inheritdoc/>
    public string? Name => RxObjectOperations.GetName(this);

    /// <inheritdoc/>
    public string? DisplayName
    {
        get => _state.DisplayName;
        set => RxObjectOperations.SetDisplayName(this, ref _state, value);
    }

    /// <summary>Gets a value indicating whether this instance has been disposed.</summary>
    public bool IsDisposed => RxObjectOperations.IsDisposed(in _state);

    /// <summary>Gets the first Y axis, or the plot's own left axis while the chart has none.</summary>
    internal IYAxis FirstYAxis => YAxisList.Count > 0 ? YAxisList[0] : PlotView!.Plot.Axes.Left;

    /// <summary>Gets the subscriptions that are disposed with this instance.</summary>
    protected CompositeDisposable Disposables => _state.Disposables;

    /// <summary>
    /// Creates an action that automatically adjusts the horizontal axis scaling of a plot using the specified X-axis
    /// configuration.
    /// </summary>
    /// <param name="xaxis">The X-axis configuration to use for auto-scaling. Cannot be null.</param>
    /// <returns>An action that automatically scales the plot X-axis based on the provided configuration.</returns>
    public static Action<RenderPack> AutoScaleX(IXAxis xaxis) => rp => rp.Plot.Axes.AutoScaleX(xaxis);

    /// <summary>Creates an action that automatically scales the plot Y-axis.</summary>
    /// <returns>An action that rescales the plot Y-axis in the provided <see cref="RenderPack"/> to encompass all visible data.</returns>
    /// <remarks>This method is useful for ensuring that all data points are visible along the Y-axis after
    /// data changes or updates. The X-axis range is not affected by this action.</remarks>
    public static Action<RenderPack> AutoScaleY() => static rp => rp.Plot.Axes.AutoScaleY();

    /// <summary>Hides all Y-axis elements by setting their visibility to false.</summary>
    /// <remarks>Call this method to remove all Y-axis visuals from the chart or plot. This affects only the
    /// visibility of the Y-axis elements; it does not remove or alter the underlying axis data.</remarks>
    public void HideAllYAxis()
    {
        foreach (var axis in YAxisList)
        {
            axis.IsVisible = false;
        }
    }

    /// <summary>Configures frameless plot axes without labels or tick marks.</summary>
    /// <remarks>Call this method to create a minimal plot appearance by disabling axis tick labels, hiding
    /// major and minor tick marks, and removing the grid's major lines and plot frame. This is useful for scenarios
    /// where a clean, frameless visualization is desired.</remarks>
    public void AxisStyle()
    {
        PlotView!.Plot!.Axes.Bottom.TickLabelStyle.IsVisible = false;
        PlotView!.Plot!.Axes.Bottom.MajorTickStyle.Length = 0;
        PlotView!.Plot!.Axes.Bottom.MinorTickStyle.Length = 0;

        XAxis1.TickLabelStyle.IsVisible = false;
        XAxis1.MajorTickStyle.Length = 0;
        XAxis1.MinorTickStyle.Length = 0;

        PlotView!.Plot!.Grid.YAxisStyle.MajorLineStyle.Width = 0;
        PlotView!.Plot!.Layout.Frameless();
    }

    /// <summary>Sets the X-axis label, tick, and frame colors.</summary>
    /// <remarks>This method updates the color scheme of the X-axis elements, including label text, tick
    /// marks, and frame lines. Call this method to apply a consistent color style to the X-axis in the chart. This
    /// operation does not affect other axes or chart elements.</remarks>
    public void SetXAxisColour()
    {
        var baseColor = ColorNames.Resolve(CurrentTheme.Axis);

        // colors
        XAxis1.Label.ForeColor = Color.FromHex(PrimaryAxisColor);
        XAxis1.FrameLineStyle.Color = baseColor;
        XAxis1.TickLabelStyle.ForeColor = baseColor;
        XAxis1.MajorTickStyle.Color = baseColor;
        XAxis1.MinorTickStyle.Color = baseColor;
    }

    /// <summary>Removes all label markers and associated text from the plot and clears the label collection.</summary>
    /// <remarks>This method updates the plot by removing all labels currently stored in the label collection
    /// and then refreshes the display. If there are no labels to clear, the method has no effect.</remarks>
    public void ClearLabels()
    {
        if (LabelCollection.Count == 0)
        {
            return;
        }

        foreach (var (marker, text) in LabelCollection)
        {
            PlotView!.Plot.Remove(marker!);
            PlotView!.Plot.Remove(text!);
        }

        LabelCollection.Clear();

        PlotView!.Refresh();
    }

    /// <summary>Removes all crosshair lines and markers from the plot.</summary>
    /// <remarks>This method disposes of each crosshair item and removes its associated visual elements from
    /// the plot. After clearing, the plot is refreshed to reflect the changes. Calling this method when no crosshair
    /// items are present has no effect.</remarks>
    public void ClearAxisCrosshairs()
    {
        if (CrosshairCollection.Count == 0)
        {
            return;
        }

        foreach (var item in CrosshairCollection)
        {
            PlotView!.Plot.Remove(item.PlotLine!);
            PlotView!.Plot.Remove(item.ChartSettings.Crosshair!);
            PlotView!.Plot.Remove(item.ChartSettings.Marker!);
            PlotView!.Plot.Remove(item.ChartSettings.MarkerText!);
            item.Dispose();
        }

        CrosshairCollection.Clear();

        PlotView!.Refresh();
    }

    /// <summary>Removes all axis lines from the plot and disposes of their associated resources.</summary>
    /// <remarks>This method clears the collection of axis line UI elements and removes their corresponding
    /// plottables from the plot. If there are no axis lines present, the method performs no action.</remarks>
    public void ClearAxisLines()
    {
        if (AxisLinesUI.Count == 0)
        {
            return;
        }

        foreach (var item in AxisLinesUI)
        {
            PlotView!.Plot.Remove(item.AxisLine!);
            item.Dispose();
        }

        AxisLinesUI.Clear();
    }

    /// <summary>Sets the Y-axis limits of all axes in the plot to the range 0 to 100.</summary>
    /// <remarks>This method applies the specified Y-axis range to each axis in the collection and refreshes
    /// the plot to reflect the changes. Use this method to manually reset the Y-axis scaling when automatic scaling is
    /// not desired.</remarks>
    public void ManualScaleY()
    {
        foreach (var axis in YAxisList)
        {
            PlotView?.Plot.Axes.SetLimitsY(0, ManualYAxisMaximum, axis);
        }

        PlotView?.Refresh();
    }

    /// <summary>Applies a complete plot theme and refreshes the rendered surface.</summary>
    /// <param name="theme">The theme to apply.</param>
    /// <exception cref="ArgumentNullException"><paramref name="theme"/> is <see langword="null"/>.</exception>
    public void ApplyTheme(ReactivePlotTheme theme)
    {
        ArgumentExceptionHelper.ThrowIfNull(theme);

        CurrentTheme = theme;
        var figureBackground = ColorNames.Resolve(theme.FigureBackground);
        var dataBackground = ColorNames.Resolve(theme.DataBackground);
        var axisColor = ColorNames.Resolve(theme.Axis);
        PlotView!.Plot.Add.Palette = new Penumbra();
        PlotView.Plot.Axes.Color(axisColor);
        PlotView.Plot.Grid.MajorLineColor = ColorNames.Resolve(theme.Grid);
        PlotView.Plot.FigureBackground.Color = figureBackground;
        PlotView.Plot.DataBackground.Color = dataBackground;
        PlotView.Plot.Legend.BackgroundColor = ColorNames.Resolve(theme.LegendBackground);
        PlotView.Plot.Legend.FontColor = ColorNames.Resolve(theme.LegendForeground);
        PlotView.Plot.Legend.OutlineColor = ColorNames.Resolve(theme.LegendForeground);
        PlotView.Refresh();
    }

    /// <summary>Adds a blue crosshair that follows the pointer, bound to the first Y axis and the X axis.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><see cref="YAxisList"/> is empty.</exception>
    public void AddCrosshair()
    {
        // The vertical axis is read after the crosshair is created, so an empty list fails here.
        CrosshairCollection.Add(
            new(
                PlotView!,
                new("crosshair 1", 0),
                color: "Blue",
                isXAxisDateTime: IsXAxisDateTime,
                coordinatesObs: MouseCoordinatesObservable));
        var crosshair = CrosshairCollection[CrosshairCollection.Count - 1].PlotLine!;
        var verticalAxis = CrosshairYAxis;
        crosshair.Axes.YAxis = verticalAxis;
        crosshair.Axes.XAxis = XAxis1;
        crosshair.VerticalLine.Axes.YAxis = verticalAxis;
        crosshair.VerticalLine.Axes.XAxis = XAxis1;
        crosshair.HorizontalLine.Axes.YAxis = verticalAxis;
        crosshair.HorizontalLine.Axes.XAxis = XAxis1;
    }

    /// <summary>Gets the axis line located under the specified mouse coordinates, if any.</summary>
    /// <param name="x">The x-coordinate of the mouse position, in plot units.</param>
    /// <param name="y">The y-coordinate of the mouse position, in plot units.</param>
    /// <returns>An <see cref="AxisLine"/> representing the axis line under the mouse position, or <see
    /// langword="null"/> if no
    /// axis line is found.</returns>
    /// <remarks>This method checks for both horizontal and vertical axis lines near the given coordinates.
    /// The search uses a small radius to determine proximity. If multiple axis lines overlap, the first one found is
    /// returned.</remarks>
    public IAxisLine? GetLineUnderMouse(float x, float y)
    {
        var rect = PlotView!.Plot.GetCoordinateRect(x, y, radius: 5, XAxis1, FirstYAxis);

        foreach (var axLine in CrosshairCollection)
        {
            var plotLine = axLine.PlotLine;
            if (plotLine?.HorizontalLine.IsUnderMouse(rect) == true)
            {
                return plotLine.HorizontalLine;
            }

            if (plotLine?.VerticalLine.IsUnderMouse(rect) == true)
            {
                return plotLine.VerticalLine;
            }
        }

        return null;
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <inheritdoc/>
    public virtual void WhenNavigatedFrom(IViewModelNavigationEventArgs e)
    {
    }

    /// <inheritdoc/>
    public virtual void WhenNavigatedTo(IViewModelNavigationEventArgs e, CompositeDisposable disposables)
    {
    }

    /// <inheritdoc/>
    public virtual void WhenNavigating(IViewModelNavigatingEventArgs e)
    {
    }

    /// <summary>Propagates point-window settings to active plot lines.</summary>
    private void ObservePlotSettings()
    {
        _ = this.WhenAnyValue(static x => x.NumberPointsPlotted)
            .Subscribe(numberOfPoints =>
            {
                foreach (var plotLine in PlotLinesCollectionUI)
                {
                    plotLine.NumberPointsPlotted = numberOfPoints;
                }
            })
            .DisposeWith(Disposables);
        _ = this.WhenAnyValue(static x => x.UseFixedNumberOfPoints)
            .Subscribe(useFixedPointCount =>
            {
                foreach (var plotLine in PlotLinesCollectionUI)
                {
                    plotLine.UseFixedNumberOfPoints = useFixedPointCount;
                }
            })
            .DisposeWith(Disposables);
    }

    /// <summary>Configures plot-axis colors, labels, and units.</summary>
    /// <remarks>This method sets up the left axis, customizes the X axis color scheme, and adds three right Y
    /// axes with distinct labels and colors for phase, displacement, and temperature. It should be called during plot
    /// initialization to ensure axes are correctly styled and labeled before displaying data.</remarks>
    private void AxesSetup()
    {
        var baseColor = ColorNames.Resolve(CurrentTheme.Axis);

        HideLeftAxis(baseColor);
        SetXAxisColour();

        // Setup Y Axis
        for (var i = 0; i < DefaultRightAxisCount; i++)
        {
            YAxisList.Add(ChartAxes.AddRightAxis(PlotView!.Plot, in baseColor));
        }

        // Configure Axis Unit and Color
        YAxisList[0].Label.Text = "Phase [ \u00B0 ]";
        YAxisList[0].Label.ForeColor = Color.FromHex(PrimaryAxisColor);

        YAxisList[1].Label.Text = "[um]";
        YAxisList[1].Label.ForeColor = Color.FromHex("#4daf4a");

        YAxisList[TemperatureAxisIndex].Label.Text = "[\u00B0C]";
        YAxisList[TemperatureAxisIndex].Label.ForeColor = Color.FromHex("#984ea3");

        AxisStyle();
    }

    /// <summary>Logs a failure while publishing the current mouse location.</summary>
    /// <param name="exception">The publishing failure.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void LogMouseLocationError(Exception exception) => MouseLocationErrorLog(Logger, exception);

    /// <summary>
    /// Hides the left axis of the plot by setting its foreground and tick colors to a background color, and updates the
    /// axis frame color.
    /// </summary>
    /// <param name="color">The color to apply to the left axis frame line.</param>
    /// <remarks>This method visually conceals the left axis labels and ticks by matching their colors to the
    /// plot background, while allowing the frame line to remain visible in the specified color.</remarks>
    private void HideLeftAxis(in Color color)
    {
        var l = PlotView!.Plot.Axes.Left;
        var backColour = ColorNames.Resolve(CurrentTheme.DataBackground);
        l.Label.ForeColor = backColour;
        l.FrameLineStyle.Color = color;
        l.TickLabelStyle.ForeColor = backColour;
        l.MajorTickStyle.Color = backColour;
        l.MinorTickStyle.Color = backColour;
    }
}
