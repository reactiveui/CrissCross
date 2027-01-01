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
/// Plots a stream of signal data, such as values over time.
/// It marks the data point nearest to the pointer. It performs well with long histories.
/// </summary>
#if !PLOT_MAUI && !PLOT_AVALONIA && !PLOT_WINUI
[System.Runtime.Versioning.SupportedOSPlatform("windows")]
#endif
[System.Diagnostics.DebuggerDisplay("SignalUI: {Plot}")]
public partial class SignalUI : ReactiveObject, IRxObject, IPlottableUI
{
    /// <summary>The initial number of signal points shown in the viewport.</summary>
    private const int InitialViewPointCount = 100;

    /// <summary>A working buffer for the Y values of the new points in a batch.</summary>
    private readonly List<double> _uniqueDataBuffer = [];

    /// <summary>A working buffer for the X values of the new points in a batch.</summary>
    private readonly List<double> _uniqueTimeBuffer = [];

    /// <summary>The plot whose render lock guards the data.</summary>
    private readonly CrissCross.Plot.Plot _syncedPlot;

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

    /// <summary>Whether incoming X values are date and time ticks. A tick is 100 nanoseconds.</summary>
    [Reactive]
    private bool _ticks;

    /// <summary>The disposables and display name behind the <see cref="IRxObject"/> members.</summary>
    private RxObjectState _state = RxObjectOperations.CreateState();

    /// <summary>Initializes a new instance of the <see cref="SignalUI"/> class. It uses the default signal options.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The stream of points: series name, X values, Y values and Y axis index.</param>
    /// <param name="coordinatesObs">The pointer coordinates used to move the crosshair and marker to the nearest point.</param>
    /// <param name="color">The hexadecimal color code of the series, such as <c>#FF0000</c>.</param>
    public SignalUI(
        PlotHost plot,
        IObservable<PlotSeriesPoints> observable,
        IObservable<Coordinates> coordinatesObs,
        string color)
        : this(plot, observable, coordinatesObs, color, new SignalUIOptions())
    {
    }

    /// <summary>Initializes a new instance of the <see cref="SignalUI"/> class.
    /// It sets automatic scaling and keeps the other signal options at their defaults.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The stream of points: series name, X values, Y values and Y axis index.</param>
    /// <param name="coordinatesObs">The pointer coordinates used to move the crosshair and marker to the nearest point.</param>
    /// <param name="color">The hexadecimal color code of the series.</param>
    /// <param name="autoscale">A value indicating whether automatic scaling is enabled.</param>
    public SignalUI(
        PlotHost plot,
        IObservable<PlotSeriesPoints> observable,
        IObservable<Coordinates> coordinatesObs,
        string color,
        bool autoscale)
        : this(plot, observable, coordinatesObs, color, new SignalUIOptions { AutoScale = autoscale })
    {
    }

    /// <summary>Initializes a new instance of the <see cref="SignalUI"/> class.
    /// It sets both scaling flags and keeps the other signal options at their defaults.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The stream of points: series name, X values, Y values and Y axis index.</param>
    /// <param name="coordinatesObs">The pointer coordinates used to move the crosshair and marker to the nearest point.</param>
    /// <param name="color">The hexadecimal color code of the series.</param>
    /// <param name="autoscale">A value indicating whether automatic scaling is enabled.</param>
    /// <param name="manualscale">A value indicating whether manual scaling is enabled.</param>
    public SignalUI(
        PlotHost plot,
        IObservable<PlotSeriesPoints> observable,
        IObservable<Coordinates> coordinatesObs,
        string color,
        bool autoscale,
        bool manualscale)
        : this(plot, observable, coordinatesObs, color, CreateOptions(autoscale, manualscale))
    {
    }

    /// <summary>Initializes a new instance of the <see cref="SignalUI"/> class.
    /// It sets the scaling flags and can follow a stream that switches fixed-point display on and off.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The stream of points: series name, X values, Y values and Y axis index.</param>
    /// <param name="coordinatesObs">The pointer coordinates used to move the crosshair and marker to the nearest point.</param>
    /// <param name="color">The hexadecimal color code of the series.</param>
    /// <param name="autoscale">A value indicating whether automatic scaling is enabled.</param>
    /// <param name="manualscale">A value indicating whether manual scaling is enabled.</param>
    /// <param name="fixedPoints">The optional stream controlling fixed-point display mode.</param>
    public SignalUI(
        PlotHost plot,
        IObservable<PlotSeriesPoints> observable,
        IObservable<Coordinates> coordinatesObs,
        string color,
        bool autoscale,
        bool manualscale,
        IObservable<bool>? fixedPoints)
        : this(plot, observable, coordinatesObs, color, CreateOptions(autoscale, manualscale, fixedPoints))
    {
    }

    /// <summary>Initializes a new instance of the <see cref="SignalUI"/> class.
    /// It adds a data logger line to the plot, appends each stream batch and takes the series name from the first value.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The stream of points: series name, X values, Y values and Y axis index.</param>
    /// <param name="coordinatesObs">The pointer coordinates used to move the crosshair and marker to the nearest point.</param>
    /// <param name="color">The hexadecimal color code of the series.</param>
    /// <param name="options">The signal configuration.</param>
    /// <exception cref="ArgumentNullException"><paramref name="options"/> is <see langword="null"/>.</exception>
    public SignalUI(
        PlotHost plot,
        IObservable<PlotSeriesPoints> observable,
        IObservable<Coordinates> coordinatesObs,
        string color,
        SignalUIOptions options)
    {
        ArgumentExceptionHelper.ThrowIfNull(options);

        ChartSettings = new("---", color);
        ManualScale = options.ManualScale;
        AutoScale = options.AutoScale;
        options.FixedPoints?.ObserveOn(RxSchedulers.MainThreadScheduler).Subscribe(x => UseFixedNumberOfPoints = x).DisposeWith(Disposables);
        options.NumberPointsPlotted?.ObserveOn(RxSchedulers.MainThreadScheduler).Subscribe(x => NumberPointsPlotted = x).DisposeWith(Disposables);

        Ticks = options.Ticks;
        Plot = plot;
        _syncedPlot = plot.Plot;
        CreateDataLogger(color);

        // Set name from first emission of the observable
        _ = observable
            .Take(1)
            .Where(static d => !string.IsNullOrEmpty(d.Name))
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .Subscribe(data => ChartSettings.ItemName = data.Name!)
            .DisposeWith(Disposables);

        UpdateSignal(observable);
        ChartSettings.CreateCursorValues(Plot, color);
        ChartSettings.AppearanceSubsriptions(Plot, PlotLine!);

        MouseCoordinatesObs = coordinatesObs
            .Retry(int.MaxValue)
            .SubscribeSynchronized(Plot.Plot, x =>
            {
                var coordinates = PointerPoints(PlotLine);
                if (coordinates is null || coordinates.Count == 0)
                {
                    return;
                }

                // Find closest coordinate using binary search-like approach for better performance
                var closestCoordinate = SeriesSamples.FindClosestByX(coordinates, x.X);

                ChartSettings.Crosshair!.Position = closestCoordinate;
                ChartSettings.Marker!.Position = closestCoordinate;
                ChartSettings.MarkerText!.Location = closestCoordinate;
                ChartSettings.MarkerText!.LabelText = SeriesSamples.PointerLabel(closestCoordinate, _ticks ? "G" : null);

                Plot.Refresh();
            })
            .DisposeWith(Disposables);
    }

    /// <summary>Gets or sets the plot control that shows the series.</summary>
    public PlotHost Plot { get; set; }

    /// <summary>Gets or sets the data logger used for plotting line data.</summary>
    public DataLogger? PlotLine { get; set; }

    /// <summary>Gets or sets an observable subscription for mouse coordinate updates.</summary>
    /// <remarks>Dispose the returned object to unsubscribe from mouse coordinate notifications and release
    /// resources. The property may be null if no subscription is active.</remarks>
    public IDisposable? MouseCoordinatesObs { get; set; }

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

    /// <summary>Removes all plotted points, so earlier X values can be plotted again. The chart is not refreshed.</summary>
    public void ClearData()
    {
        using (_syncedPlot.EnterSync())
        {
            PlotLine!.Data.Coordinates.Clear();
            _uniqueDataBuffer.Clear();
            _uniqueTimeBuffer.Clear();
        }
    }

    /// <summary>Adds a new data logger line to the plot and stores it in <see cref="PlotLine"/>. The view slides and starts 100 units wide.</summary>
    /// <param name="color">The hexadecimal color code of the line.</param>
    public void CreateDataLogger(string color)
    {
        PlotLine = Plot.Plot.Add.DataLogger();
        PlotLine.ViewSlide();
        PlotLine.ManageAxisLimits = false;
        PlotLine.LineStyle.Width = 1;
        PlotLine.Color = ChartObjects.ParseSeriesColor(color);
        PlotLine.ViewSlide(InitialViewPointCount);
    }

    /// <summary>
    /// Subscribes to a stream and appends its points in X order. Points at or before the newest plotted point are skipped,
    /// and an X value repeated within a batch is added once. Batches are ignored while the series is paused. When the point
    /// count is fixed, the oldest points are removed.
    /// </summary>
    /// <param name="observable">
    /// The stream of series name, Y values, X values and Y axis index. Batches need a name and equal, non-empty lists.
    /// When ticks are enabled, the X values are date and time ticks.
    /// </param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void UpdateSignal(
        IObservable<PlotSeriesPoints> observable) =>
        observable
            .ObserveOn(RxSchedulers.TaskpoolScheduler)
            .Where(static d =>
                !string.IsNullOrEmpty(d.Name)
                && d.Y is not null
                && d.X is not null
                && d.Y.Count > 0
                && d.X.Count > 0
                && d.Y.Count == d.X.Count)
            .Select(data => new TimedSignalValues(data.Y!, CreateTimeValues(data.X!, _ticks)))
            .Retry(int.MaxValue)
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .SubscribeSynchronized(Plot.Plot, data => AppendSignalData(data.Values, data.Times, null, false))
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

    /// <summary>Converts source X values to the representation used by the plot.</summary>
    /// <param name="source">The source X values.</param>
    /// <param name="isTicks">Whether the source X values are date and time ticks.</param>
    /// <returns>The converted X values.</returns>
    internal static double[] CreateTimeValues(IList<double> source, bool isTicks)
    {
        var result = new double[source.Count];
        for (var i = 0; i < source.Count; i++)
        {
            result[i] = isTicks
                ? ClockTicks.ToAxisPosition(source[i])
                : source[i];
        }

        return result;
    }

    /// <summary>Draws the points of a bound series before it returns, so that they stay in order with the clears and limits
    /// of that series. Lists of unequal length are ignored.</summary>
    /// <param name="values">The Y values.</param>
    /// <param name="positions">The source X values.</param>
    /// <param name="limit">The point limit of the series, or <see langword="null"/> or zero for none.</param>
    /// <param name="keepsOldest">Whether the limit keeps the oldest points rather than the newest.</param>
    internal void ShowBound(IReadOnlyList<double> values, IReadOnlyList<double> positions, int? limit, bool keepsOldest)
    {
        if (values.Count != positions.Count || ChartSettings.IsPaused)
        {
            return;
        }

        SeriesSamples.CollectNew(values, positions, _ticks, GetNewestPosition(), _uniqueTimeBuffer, _uniqueDataBuffer);
        ShowCollected(limit, keepsOldest);
    }

    /// <summary>Releases unmanaged and - optionally - managed resources.</summary>
    /// <param name="disposing"><see langword="true"/> to also dispose the chart settings and pointer subscription; otherwise, <see langword="false"/>.</param>
    protected virtual void Dispose(bool disposing)
    {
        DisposalOperations.ReleaseManaged(
            this,
            disposing,
            static item =>
            {
                item.ChartSettings.Dispose();
                DisposalOperations.Release(item.MouseCoordinatesObs);
                item._uniqueDataBuffer.Clear();
                item._uniqueTimeBuffer.Clear();
            });
        RxObjectOperations.Dispose(in _state, disposing);
    }

    /// <summary>Creates configuration from the legacy scalar constructor arguments.</summary>
    /// <param name="autoScale">A value indicating whether automatic scaling is enabled.</param>
    /// <param name="manualScale">A value indicating whether manual scaling is enabled.</param>
    /// <returns>The signal configuration.</returns>
    private static SignalUIOptions CreateOptions(
        bool autoScale,
        bool manualScale) => new() { AutoScale = autoScale, ManualScale = manualScale };

    /// <summary>Creates configuration from the legacy scalar constructor arguments.</summary>
    /// <param name="autoScale">A value indicating whether automatic scaling is enabled.</param>
    /// <param name="manualScale">A value indicating whether manual scaling is enabled.</param>
    /// <param name="fixedPoints">The optional stream controlling fixed-point display mode.</param>
    /// <returns>The signal configuration.</returns>
    private static SignalUIOptions CreateOptions(
        bool autoScale,
        bool manualScale,
        IObservable<bool>? fixedPoints) =>
        new() { AutoScale = autoScale, ManualScale = manualScale, FixedPoints = fixedPoints };

    /// <summary>Adds a validated signal batch to the plot.</summary>
    /// <param name="values">The Y values.</param>
    /// <param name="timeValues">The converted X values.</param>
    /// <param name="limit">The point limit of the series, or <see langword="null"/> or zero for none.</param>
    /// <param name="keepsOldest">Whether the limit keeps the oldest points rather than the newest.</param>
    private void AppendSignalData(IList<double> values, double[] timeValues, int? limit, bool keepsOldest)
    {
        if (ChartSettings.IsPaused)
        {
            return;
        }

        SeriesSamples.CollectNew(values, timeValues, GetNewestPosition(), _uniqueTimeBuffer, _uniqueDataBuffer);
        ShowCollected(limit, keepsOldest);
    }

    /// <summary>Finds the place of the newest plotted point.</summary>
    /// <returns>The X value, or <see langword="null"/> when nothing is plotted.</returns>
    private double? GetNewestPosition()
    {
        var plotted = PlotLine!.Data.Coordinates;
        return plotted.Count == 0 ? null : plotted[^1].X;
    }

    /// <summary>Draws the points in the buffers, applies the point limits and redraws the chart.</summary>
    /// <param name="limit">The point limit of the series, or <see langword="null"/> or zero for none.</param>
    /// <param name="keepsOldest">Whether the limit keeps the oldest points rather than the newest.</param>
    private void ShowCollected(int? limit, bool keepsOldest)
    {
        for (var i = 0; i < _uniqueTimeBuffer.Count; i++)
        {
            PlotLine!.Add(_uniqueTimeBuffer[i], _uniqueDataBuffer[i]);
        }

        // The limit applies even when every point was drawn before, because it can be new or smaller.
        SeriesSamples.TrimSeries(PlotLine!.Data.Coordinates, limit, keepsOldest);
        TrimDisplayedPoints();
        PlotLine.ManageAxisLimits = false;

        Plot.Refresh();
    }

    /// <summary>Trims plotted coordinates when fixed-point display mode is active.</summary>
    private void TrimDisplayedPoints()
    {
        if (!UseFixedNumberOfPoints)
        {
            return;
        }

        var points = PlotLine!.Data.Coordinates;
        points.RemoveRange(0, SeriesSamples.ExcessCount(points.Count, NumberPointsPlotted));
    }
}
