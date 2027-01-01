// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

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

/// <summary>Plots continuous live data with a data logger. It can keep only the newest points.</summary>
/// <remarks>Stream values are applied on the main thread. Dispose the instance to release its resources.</remarks>
#if !PLOT_MAUI && !PLOT_AVALONIA && !PLOT_WINUI
[System.Runtime.Versioning.SupportedOSPlatform("windows")]
#endif
[System.Diagnostics.DebuggerDisplay("DataLoggerUI: {Plot}")]
public partial class DataLoggerUI : ReactiveObject, IRxObject, IPlottableUI
{
    /// <summary>A reusable buffer that holds incoming values before they are added to the logger.</summary>
    private double[]? _valueBuffer;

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

    /// <summary>Initializes a new instance of the <see cref="DataLoggerUI"/> class.
    /// It takes the series name from the first stream value. This overload does not add the stream values to the plot.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The stream that supplies the series name, X values, Y values and Y axis index.</param>
    /// <param name="color">The hexadecimal color code of the series, such as <c>#FF0000</c>.</param>
    public DataLoggerUI(
        PlotHost plot,
        IObservable<PlotSeriesPoints> observable,
        string color)
        : this(plot, observable, color, true)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="DataLoggerUI"/> class.
    /// It takes the series name from the first stream value. This overload does not add the stream values to the plot.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The stream that supplies the series name, X values, Y values and Y axis index.</param>
    /// <param name="color">The hexadecimal color code of the series.</param>
    /// <param name="autoscale">Whether automatic scaling is enabled.</param>
    public DataLoggerUI(
        PlotHost plot,
        IObservable<PlotSeriesPoints> observable,
        string color,
        bool autoscale)
        : this(plot, observable, color, autoscale, false)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="DataLoggerUI"/> class.
    /// It takes the series name from the first stream value. This overload does not add the stream values to the plot.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The stream that supplies the series name, X values, Y values and Y axis index.</param>
    /// <param name="color">The hexadecimal color code of the series.</param>
    /// <param name="autoscale">Whether automatic scaling is enabled.</param>
    /// <param name="manualscale">Whether manual scaling is enabled.</param>
    public DataLoggerUI(
        PlotHost plot,
        IObservable<PlotSeriesPoints> observable,
        string color,
        bool autoscale,
        bool manualscale)
        : this(plot, observable, color, autoscale, manualscale, false)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="DataLoggerUI"/> class.
    /// It takes the series name from the first stream value. This overload does not add the stream values to the plot.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The stream that supplies the series name, X values, Y values and Y axis index.</param>
    /// <param name="color">The hexadecimal color code of the series.</param>
    /// <param name="autoscale">Whether automatic scaling is enabled.</param>
    /// <param name="manualscale">Whether manual scaling is enabled.</param>
    /// <param name="points">A flag for showing points. This constructor does not use it.</param>
    public DataLoggerUI(
        PlotHost plot,
        IObservable<PlotSeriesPoints> observable,
        string color,
        bool autoscale,
        bool manualscale,
        bool points)
    {
        ChartSettings = new("---", color);
        ManualScale = manualscale;
        AutoScale = autoscale;

        Plot = plot;
        CreateDataLogger(color);

        // Set name from first emission of the observable
        _ = observable
            .Take(1)
            .Where(static d => !string.IsNullOrEmpty(d.Name))
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .Subscribe(data => ChartSettings.ItemName = data.Name!)
            .DisposeWith(Disposables);

        ChartSettings.AppearanceSubsriptions(Plot, PlotLine!);
    }

    /// <summary>Initializes a new instance of the <see cref="DataLoggerUI"/> class. It adds each batch of stream values to a data logger plot.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The stream of values: series name, values, Y axis index and the maximum number of points to keep.</param>
    /// <param name="color">The hexadecimal color code of the series, such as <c>#FF0000</c>.</param>
    public DataLoggerUI(
        PlotHost plot,
        IObservable<CappedSeriesValues> observable,
        string color)
        : this(plot, observable, color, true)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="DataLoggerUI"/> class. It adds each batch of stream values to a data logger plot.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The stream of values: series name, values, Y axis index and the maximum number of points to keep.</param>
    /// <param name="color">The hexadecimal color code of the series.</param>
    /// <param name="autoscale">Whether automatic scaling is enabled.</param>
    public DataLoggerUI(
        PlotHost plot,
        IObservable<CappedSeriesValues> observable,
        string color,
        bool autoscale)
        : this(plot, observable, color, autoscale, false)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="DataLoggerUI"/> class. It adds each batch of stream values to a data logger plot.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The stream of values: series name, values, Y axis index and the maximum number of points to keep.</param>
    /// <param name="color">The hexadecimal color code of the series.</param>
    /// <param name="autoscale">Whether automatic scaling is enabled.</param>
    /// <param name="manualscale">Whether manual scaling is enabled.</param>
    public DataLoggerUI(
        PlotHost plot,
        IObservable<CappedSeriesValues> observable,
        string color,
        bool autoscale,
        bool manualscale)
        : this(plot, observable, color, autoscale, manualscale, false)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="DataLoggerUI"/> class.
    /// It adds each batch of stream values to a data logger plot and takes the series name from the first value.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The stream of values: series name, values, Y axis index and the maximum number of points to keep.</param>
    /// <param name="color">The hexadecimal color code of the series.</param>
    /// <param name="autoscale">Whether automatic scaling is enabled.</param>
    /// <param name="manualscale">Whether manual scaling is enabled.</param>
    /// <param name="points">A flag for showing points. This constructor does not use it.</param>
    public DataLoggerUI(
        PlotHost plot,
        IObservable<CappedSeriesValues> observable,
        string color,
        bool autoscale,
        bool manualscale,
        bool points)
    {
        ChartSettings = new("---", color);
        ManualScale = manualscale;
        AutoScale = autoscale;

        Plot = plot;
        CreateDataLogger(color);

        // Set name from first emission of the observable
        _ = observable
            .Take(1)
            .Where(static d => !string.IsNullOrEmpty(d.Name))
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .Subscribe(data => ChartSettings.ItemName = data.Name!)
            .DisposeWith(Disposables);

        UpdateDataLogger(observable);
        ChartSettings.AppearanceSubsriptions(Plot, PlotLine!);
    }

    /// <summary>Gets or sets the plot control that shows the series.</summary>
    public PlotHost Plot { get; set; }

    /// <summary>Gets or sets the data logger used for recording plot line information.</summary>
    public DataLogger? PlotLine { get; set; }

    /// <summary>Gets or sets the most points this series keeps, whatever its source asks for.</summary>
    /// <value>The maximum, or null, the default, to follow <see cref="ReactivePlotBindingOptions.MaximumLoggedPoints"/> of
    /// <see cref="ReactivePlotBindingOptions.Default"/>. Less than 1 counts as 1.</value>
    public int? MaximumLoggedPoints { get; set; }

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

    /// <summary>Adds a new sliding-view data logger to the plot and stores it in <see cref="PlotLine"/>. Any earlier logger stays on the plot.</summary>
    /// <param name="color">The hexadecimal color code of the line.</param>
    public void CreateDataLogger(string color)
    {
        PlotLine = Plot.Plot.Add.DataLogger();
        PlotLine.ViewSlide();
        PlotLine.ManageAxisLimits = false;
        PlotLine.LineStyle.Width = 1;
        PlotLine.Color = ChartObjects.ParseSeriesColor(color);
    }

    /// <summary>
    /// Subscribes to a stream and appends each batch of values to the data logger. The oldest points are removed above the batch limit.
    /// Batches are ignored while the series is paused. A logger must exist before values arrive.
    /// </summary>
    /// <param name="observable">
    /// The stream of series name, values, Y axis index and the maximum number of points to keep, capped by <see cref="MaximumLoggedPoints"/>.
    /// Batches with an empty name, no values or a limit of 0 or less are ignored.
    /// </param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void UpdateDataLogger(IObservable<CappedSeriesValues> observable) =>
        observable
            .ObserveOn(RxSchedulers.TaskpoolScheduler)
            .Where(static d => !string.IsNullOrEmpty(d.Name) && d.Values?.Count > 0 && d.MaximumPoints > 0)
            .Select(static data => new DataLoggerPoints(data.Values!, data.MaximumPoints))
            .Retry(int.MaxValue)
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .SubscribeSynchronized(Plot.Plot, d =>
            {
                if (ChartSettings.IsPaused)
                {
                    return;
                }

                var (valueList, requested) = d;
                var retained = ReactivePlotBindingOptions.LimitLoggedPoints(requested, MaximumLoggedPoints);
                var count = valueList.Count;

                // Reuse or grow buffer to avoid allocations
                if (_valueBuffer is null || _valueBuffer.Length < count)
                {
                    _valueBuffer = new double[count];
                }

                // Copy values to buffer
                for (var i = 0; i < count; i++)
                {
                    _valueBuffer[i] = valueList[i];
                }

                // Use ArraySegment since CrissCross.Plot DataLogger doesn't support Span
                if (count == _valueBuffer.Length)
                {
                    PlotLine!.Add(_valueBuffer);
                }
                else
                {
                    var values = new double[count];
                    Array.Copy(_valueBuffer, values, count);
                    PlotLine!.Add(values);
                }

                PlotLine!.Data.Coordinates.RemoveRange(0, SeriesSamples.ExcessCount(PlotLine.Data.Coordinates.Count, retained));
                PlotLine.ManageAxisLimits = false;
                Plot.Refresh();
            })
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

    /// <summary>Draws the points of a bound series before it returns, so that they stay in order with the clears and limits
    /// of that series.</summary>
    /// <param name="values">The Y values.</param>
    /// <param name="limit">The point limit of the series, or <see langword="null"/> or zero for none.</param>
    /// <param name="window">The most points the chart shows.</param>
    /// <param name="keepsOldest">Whether the series limit keeps the oldest points rather than the newest.</param>
    internal void ShowBound(IReadOnlyList<double> values, int? limit, int window, bool keepsOldest)
    {
        if (ChartSettings.IsPaused)
        {
            return;
        }

        for (var i = 0; i < values.Count; i++)
        {
            PlotLine!.Add(values[i]);
        }

        var points = PlotLine!.Data.Coordinates;
        SeriesSamples.TrimSeries(points, limit, keepsOldest);
        SeriesSamples.TrimSeries(points, ReactivePlotBindingOptions.LimitLoggedPoints(window, MaximumLoggedPoints), keepsOldest: false);
        PlotLine.ManageAxisLimits = false;
        Plot.Refresh();
    }

    /// <summary>Releases unmanaged and - optionally - managed resources.</summary>
    /// <param name="disposing"><see langword="true"/> to also dispose the chart settings and release the buffer; otherwise, <see langword="false"/>.</param>
    protected virtual void Dispose(bool disposing)
    {
        DisposalOperations.ReleaseManaged(
            this,
            disposing,
            static item =>
            {
                // Disposing the settings also disposes their checked command.
                item.ChartSettings.Dispose();
                item._valueBuffer = null;
            });
        RxObjectOperations.Dispose(in _state, disposing);
    }
}
