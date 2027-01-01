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

/// <summary>Streams real-time data onto a plot that holds a fixed window of the newest samples.</summary>
/// <remarks>Stream values are applied on the main thread. Dispose the instance to release its resources.</remarks>
#if !PLOT_MAUI && !PLOT_AVALONIA && !PLOT_WINUI
[System.Runtime.Versioning.SupportedOSPlatform("windows")]
#endif
[System.Diagnostics.DebuggerDisplay("StreamerUI: {Plot}")]
public partial class StreamerUI : ReactiveObject, IRxObject, IPlottableUI
{
    /// <summary>The sample count that divides <c>_fs</c> to give the streamer period.</summary>
    private readonly uint _sampleCount = 1;

    /// <summary>The sampling frequency value, divided by the sample count to give the streamer period.</summary>
    private readonly int _fs = 1;

    /// <summary>The initial point capacity of the streamer line.</summary>
    private readonly int _numberPointsPlottedSaved;

    /// <summary>Stores the reusable buffer for incoming samples.</summary>
    private double[] _valueBuffer;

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

    /// <summary>Initializes a new instance of the <see cref="StreamerUI"/> class. It uses the default streamer options.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The stream of series name, Y values, X values and Y axis index.</param>
    /// <param name="fs">The sampling frequency, in Hz, used for interpreting the data stream.</param>
    /// <param name="sampleCount">The number of samples to buffer for the streaming plot. Must be greater than
    /// 0.</param>
    /// <param name="plottedPointCount">The initial number of data points to display on the plot.</param>
    /// <param name="color">The color used for the plot line and chart appearance, as a hexadecimal color code.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="sampleCount"/> is 0, or <paramref name="plottedPointCount"/> is negative.</exception>
    public StreamerUI(
        PlotHost plot,
        IObservable<PlotSeriesPoints> observable,
        int fs,
        uint sampleCount,
        int plottedPointCount,
        string color)
        : this(plot, observable, fs, sampleCount, plottedPointCount, color, new StreamerUIOptions())
    {
    }

    /// <summary>Initializes a new instance of the <see cref="StreamerUI"/> class.
    /// It sets automatic scaling and keeps the other streamer options at their defaults.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The stream of series name, Y values, X values and Y axis index.</param>
    /// <param name="fs">The sampling frequency. The streamer period is this value divided by <paramref name="sampleCount"/>.</param>
    /// <param name="sampleCount">The sample count. It must be greater than 0.</param>
    /// <param name="plottedPointCount">The number of points the streamer line holds.</param>
    /// <param name="color">The hexadecimal color code of the series.</param>
    /// <param name="autoscale">A value indicating whether automatic scaling is enabled.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="sampleCount"/> is 0, or <paramref name="plottedPointCount"/> is negative.</exception>
    public StreamerUI(
        PlotHost plot,
        IObservable<PlotSeriesPoints> observable,
        int fs,
        uint sampleCount,
        int plottedPointCount,
        string color,
        bool autoscale)
        : this(
            plot,
            observable,
            fs,
            sampleCount,
            plottedPointCount,
            color,
            new StreamerUIOptions { AutoScale = autoscale })
    {
    }

    /// <summary>Initializes a new instance of the <see cref="StreamerUI"/> class.
    /// It adds a data streamer line to the plot, feeds it from the stream and takes the series name from the first value.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="observable">The stream of series name, Y values, X values and Y axis index.</param>
    /// <param name="fs">The sampling frequency. The streamer period is this value divided by <paramref name="sampleCount"/>.</param>
    /// <param name="sampleCount">The sample count. It must be greater than 0.</param>
    /// <param name="plottedPointCount">The number of points the streamer line holds.</param>
    /// <param name="color">The hexadecimal color code of the series.</param>
    /// <param name="options">The streamer configuration.</param>
    /// <exception cref="ArgumentNullException"><paramref name="options"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="sampleCount"/> is 0, or <paramref name="plottedPointCount"/> is negative.</exception>
    public StreamerUI(
        PlotHost plot,
        IObservable<PlotSeriesPoints> observable,
        int fs,
        uint sampleCount,
        int plottedPointCount,
        string color,
        StreamerUIOptions options)
    {
        ChartSettings = new();
        ArgumentExceptionHelper.ThrowIfNull(options);
        CheckCounts(sampleCount, plottedPointCount);

        ChartSettings = new("---", color);
        ManualScale = options.ManualScale;
        AutoScale = options.AutoScale;
        UseFixedNumberOfPoints = options.FixedPoints;

        _sampleCount = sampleCount;
        _fs = fs;
        _numberPointsPlottedSaved = plottedPointCount;
        _valueBuffer = new double[plottedPointCount];

        Plot = plot;

        CreateStreamer(color);

        // Set name from first emission of the observable
        _ = observable
            .Take(1)
            .Where(static d => !string.IsNullOrEmpty(d.Name))
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .Subscribe(data => ChartSettings.ItemName = data.Name!)
            .DisposeWith(Disposables);

        UpdateStreamerFixedPoints(observable);
        ChartSettings.CreateCursorValues(Plot, color);
        ChartSettings.AppearanceSubsriptions(Plot, PlotLine!);
    }

    /// <summary>Gets or sets the plot control that shows the series.</summary>
    public PlotHost Plot { get; set; }

    /// <summary>Gets or sets the data streamer used to plot line data in the visualization.</summary>
    public DataStreamer? PlotLine { get; set; }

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

    /// <summary>Initializes a new data streamer line on the plot using the specified color.</summary>
    /// <param name="color">A string representing the color of the streamer line, specified in hexadecimal format (e.g.,
    /// "#FF0000" for red).</param>
    /// <remarks>The method configures the streamer line with default width and period settings, and scrolls
    /// the view to the left to display the most recent data points. The color parameter must be a valid hexadecimal
    /// color code; otherwise, an exception may be thrown by the color parsing logic.</remarks>
    public void CreateStreamer(string color)
    {
        PlotLine = Plot.Plot.Add.DataStreamer(_numberPointsPlottedSaved);
        var darray = new double[_numberPointsPlottedSaved];
        PlotLine.Data = new(darray);
        PlotLine.ViewScrollLeft();
        PlotLine.Period = (double)_fs / _sampleCount;
        PlotLine.LineStyle.Width = 1F;
        PlotLine.Color = ChartObjects.ParseSeriesColor(color);
    }

    /// <summary>
    /// Subscribes to a stream and adds the newest Y values of each batch to the streamer, up to its capacity. The chart then refreshes.
    /// Batches are ignored while the series is paused. A streamer line must exist before values arrive.
    /// </summary>
    /// <param name="observable">The stream of series name, Y values, X values and Y axis index. Batches need a name and equal, non-empty lists.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void UpdateStreamerFixedPoints(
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
            .Retry(int.MaxValue)
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .SubscribeSynchronized(Plot.Plot, d =>
            {
                if (ChartSettings.IsPaused)
                {
                    return;
                }

                var count = SeriesSamples.CopyNewest(d.Y!, PlotLine!.Data.Length, ref _valueBuffer);

                // For DataStreamer, we need to provide an IEnumerable<double>
                // Use ArraySegment which implements IEnumerable without allocation
                var segment = new ArraySegment<double>(_valueBuffer, 0, count);
                PlotLine!.AddRange(segment);
                PlotLine!.ManageAxisLimits = false;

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

    /// <summary>Draws the values of a bound series before it returns, so that they stay in order with the clears of that series.
    /// Lists of unequal length are ignored, and so is every value while the series is paused.</summary>
    /// <param name="values">The Y values.</param>
    /// <param name="positions">The X values. Only their number is used.</param>
    internal void ShowBound(IReadOnlyList<double> values, IReadOnlyList<double> positions)
    {
        if (values.Count == 0 || values.Count != positions.Count || ChartSettings.IsPaused)
        {
            return;
        }

        var data = PlotLine!.Data;
        for (var i = SeriesSamples.ExcessCount(values.Count, data.Length); i < values.Count; i++)
        {
            data.Add(values[i]);
        }

        PlotLine.ManageAxisLimits = false;
        Plot.Refresh();
    }

    /// <summary>Releases unmanaged and - optionally - managed resources.</summary>
    /// <param name="disposing"><see langword="true"/> to also dispose the chart settings; otherwise, <see langword="false"/>.</param>
    protected virtual void Dispose(bool disposing)
    {
        DisposalOperations.ReleaseManaged(
            this,
            disposing,
            static item =>
            {
                // Disposing the settings also disposes their checked command.
                item._chartSettings.Dispose();
            });
        RxObjectOperations.Dispose(in _state, disposing);
    }
}
