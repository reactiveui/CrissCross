// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.Plottables;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif
using ReactiveUI.SourceGenerators;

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

/// <summary>
/// Shows a scatter plot of X and Y values, such as random samples. It can follow a stream of values and scale the axes
/// to fit them.
/// </summary>
/// <remarks>Stream values are applied on the main thread. Dispose the instance to release the plot resources and
/// subscriptions.</remarks>
#if !PLOT_MAUI && !PLOT_AVALONIA && !PLOT_WINUI
[System.Runtime.Versioning.SupportedOSPlatform("windows")]
#endif
[System.Diagnostics.DebuggerDisplay("ScatterUI: {Plot}")]
public partial class ScatterUI : ReactiveObject, IRxObject, IPlottableUI
{
    /// <summary>The appearance and state of the series, such as its name, color and paused state.</summary>
    [Reactive]
    private ChartObjects _chartSettings;

    /// <summary>Whether automatic scaling is enabled.</summary>
    [Reactive]
    private bool _autoScale;

    /// <summary>Whether manual scaling is enabled.</summary>
    [Reactive]
    private bool _manualScale;

    /// <summary>The numeric display mode of the element.</summary>
    [Reactive]
    private int _mode;

    /// <summary>The number of points to show when the point count is fixed.</summary>
    [Reactive]
    private int _numberPointsPlotted;

    /// <summary>Whether only a fixed number of points is shown.</summary>
    [Reactive]
    private bool _useFixedNumberOfPoints;

    /// <summary>The disposables and display name behind the <see cref="IRxObject"/> members.</summary>
    private RxObjectState _state = RxObjectOperations.CreateState();

    /// <summary>Initializes a new instance of the <see cref="ScatterUI"/> class.
    /// It redraws the scatter plot for each stream value and enables automatic scaling.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The stream of series name, X values, Y values and Y axis index.</param>
    /// <param name="color">The initial color as a hexadecimal code, such as <c>#FF0000</c>.</param>
    public ScatterUI(
        PlotHost plot,
        IObservable<PlotSeriesPoints> observable,
        string color)
        : this(plot, observable, color, true)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="ScatterUI"/> class. It redraws the scatter plot for each stream value. Manual scaling is off.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The stream of series name, X values, Y values and Y axis index.</param>
    /// <param name="color">The hexadecimal color code of the series.</param>
    /// <param name="autoscale">Whether to fit the axis limits to the data.</param>
    public ScatterUI(
        PlotHost plot,
        IObservable<PlotSeriesPoints> observable,
        string color,
        bool autoscale)
        : this(plot, observable, color, autoscale, false)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="ScatterUI"/> class.
    /// It redraws the scatter plot for each stream value that has a name and equal, non-empty X and Y lists.
    /// If either scale flag is set, the axis limits fit the data with a margin of 1.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The stream of series name, X values, Y values and Y axis index.</param>
    /// <param name="color">The hexadecimal color code of the series.</param>
    /// <param name="autoscale">Whether automatic scaling is enabled.</param>
    /// <param name="manualscale">Whether manual scaling is enabled.</param>
    public ScatterUI(
        PlotHost plot,
        IObservable<PlotSeriesPoints> observable,
        string color,
        bool autoscale,
        bool manualscale)
    {
        ChartSettings = new("---", color);
        ManualScale = manualscale;
        AutoScale = autoscale;

        Plot = plot;

        CreateScatter(color);

        // Set name from first emission of the observable
        _ = observable
            .Take(1)
            .Where(static d => !string.IsNullOrEmpty(d.Name))
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .Subscribe(data => ChartSettings.ItemName = data.Name!)
            .DisposeWith(Disposables);

        UpdateScatter(observable);
        FollowSettings();
    }

    /// <summary>Initializes a new instance of the <see cref="ScatterUI"/> class. It draws a fixed set of points and enables automatic scaling.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="data">The series name, X values, Y values and Y axis index. Each X value needs a matching Y value.</param>
    /// <param name="color">The hexadecimal color code of the series.</param>
    /// <exception cref="ArgumentNullException">The X or Y list in <paramref name="data"/> is <see langword="null"/>.</exception>
    public ScatterUI(
        PlotHost plot,
        PlotSeriesPoints data,
        string color)
        : this(plot, data, color, true)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="ScatterUI"/> class. It draws a fixed set of points with manual scaling off.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="data">The series name, X values, Y values and Y axis index. Each X value needs a matching Y value.</param>
    /// <param name="color">The hexadecimal color code of the series.</param>
    /// <param name="autoscale">Whether automatic scaling is enabled.</param>
    /// <exception cref="ArgumentNullException">The X or Y list in <paramref name="data"/> is <see langword="null"/>.</exception>
    public ScatterUI(
        PlotHost plot,
        PlotSeriesPoints data,
        string color,
        bool autoscale)
        : this(plot, data, color, autoscale, false)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="ScatterUI"/> class. It draws a fixed set of points once.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="data">The series name, X values, Y values and Y axis index. Each X value needs a matching Y value.</param>
    /// <param name="color">The hexadecimal color code of the series.</param>
    /// <param name="autoscale">Whether automatic scaling is enabled.</param>
    /// <param name="manualscale">Whether manual scaling is enabled.</param>
    /// <exception cref="ArgumentNullException">The X or Y list in <paramref name="data"/> is <see langword="null"/>.</exception>
    public ScatterUI(
        PlotHost plot,
        PlotSeriesPoints data,
        string color,
        bool autoscale,
        bool manualscale)
    {
        ChartSettings = new("---", color);
        ManualScale = manualscale;
        AutoScale = autoscale;

        Plot = plot;
        ChartSettings.DisplayedValue = 0;

        // Set name from data parameter (not observable)
        if (!string.IsNullOrEmpty(data.Name))
        {
            ChartSettings.ItemName = data.Name;
        }

        CreateScatter(color);

        // InsertData refuses a missing list.
        InsertData(data.X!, data.Y!);
        FollowSettings();
    }

    /// <summary>Gets or sets the plot control that shows the series.</summary>
    public PlotHost Plot { get; set; }

    /// <summary>Gets or sets the plot line to be displayed on the scatter chart.</summary>
    public Scatter? PlotLine { get; set; }

    /// <summary>Gets or sets the collection of axes used for chart rendering and data visualization.</summary>
    /// <remarks>Use this property to configure the axes for the chart, such as setting axis types, ranges, or
    /// labels. Modifying the axes affects how data is displayed and interpreted within the chart.</remarks>
    public IAxes Axes { get; set; } = new Axes();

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

    /// <summary>Gets the subscriptions that are disposed with this instance.</summary>
    protected CompositeDisposable Disposables => _state.Disposables;

    /// <summary>
    /// Subscribes to a stream and replaces the scatter data for each value. Updates are applied on the main thread.
    /// If manual or automatic scaling is set, the axis limits fit the data with a margin of 1. Values are ignored while the series is paused.
    /// </summary>
    /// <param name="observable">The stream of series data. Values without a name, or without equal and non-empty X and Y lists, are ignored.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void UpdateScatter(IObservable<PlotSeriesPoints> observable) =>
        observable
            .Where(static data =>
                data.Name is not null
                && data.X is not null
                && data.Y is not null
                && data.X.Count > 0
                && data.Y.Count > 0
                && data.X.Count == data.Y.Count)
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .SubscribeSynchronized(Plot.Plot, data => ShowBound(data.X!, data.Y!))
            .DisposeWith(Disposables);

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

    /// <summary>Makes the series take its color, width and visibility from the chart settings.</summary>
    private partial void FollowSettings();
}
