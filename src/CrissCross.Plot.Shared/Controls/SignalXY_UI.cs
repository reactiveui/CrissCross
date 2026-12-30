// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.DataSources;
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

/// <summary>Plots a fixed set of XY signal values and can show the data point nearest the pointer.</summary>
/// <remarks>All interactions should happen on the UI thread.</remarks>
#if !PLOT_MAUI && !PLOT_AVALONIA && !PLOT_WINUI
[System.Runtime.Versioning.SupportedOSPlatform("windows")]
#endif
[System.Diagnostics.DebuggerDisplay("SignalXY_UI: {Plot}")]
public partial class SignalXY_UI : ReactiveObject, IRxObject, IPlottableUI
{
    /// <summary>The appearance and state of the series, such as its name and color.</summary>
    [Reactive]
    private ChartObjects? _chartSettings;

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

    /// <summary>Initializes a new instance of the <see cref="SignalXY_UI"/> class.
    /// It displays a fixed XY signal with automatic scaling enabled and does not follow the pointer.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="data">The series name, Y values (<c>Value</c>), X values (<c>DateTime</c>) and Y axis index.</param>
    /// <param name="color">The hexadecimal color code of the series, such as <c>#FF0000</c>.</param>
    /// <exception cref="ArgumentNullException">The Y values or X values in <paramref name="data"/> are <see langword="null"/>.</exception>
    public SignalXY_UI(
        PlotHost plot,
        PlotSeriesPoints data,
        string color)
        : this(plot, data, color, true)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="SignalXY_UI"/> class. Manual scaling is off and the series does not follow the pointer.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="data">The series name, Y values (<c>Value</c>), X values (<c>DateTime</c>) and Y axis index.</param>
    /// <param name="color">The hexadecimal color code of the series.</param>
    /// <param name="autoscale">Whether automatic scaling is enabled.</param>
    /// <exception cref="ArgumentNullException">The Y values or X values in <paramref name="data"/> are <see langword="null"/>.</exception>
    public SignalXY_UI(
        PlotHost plot,
        PlotSeriesPoints data,
        string color,
        bool autoscale)
        : this(plot, data, color, autoscale, false)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="SignalXY_UI"/> class.
    /// It enables automatic scaling and moves the crosshair to the data point nearest the pointer.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="data">The series name, Y values (<c>Value</c>), X values (<c>DateTime</c>) and Y axis index.</param>
    /// <param name="color">The hexadecimal color code of the series.</param>
    /// <param name="coordinatesObs">The stream of pointer coordinates, or <see langword="null"/> to not follow the pointer.</param>
    /// <exception cref="ArgumentNullException">The Y values or X values in <paramref name="data"/> are <see langword="null"/>.</exception>
    public SignalXY_UI(
        PlotHost plot,
        PlotSeriesPoints data,
        string color,
        IObservable<Coordinates>? coordinatesObs)
        : this(plot, data, color, true, false, coordinatesObs)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="SignalXY_UI"/> class. The series does not follow the pointer.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="data">The series name, Y values (<c>Value</c>), X values (<c>DateTime</c>) and Y axis index.</param>
    /// <param name="color">The hexadecimal color code of the series.</param>
    /// <param name="autoscale">Whether automatic scaling is enabled.</param>
    /// <param name="manualscale">Whether manual scaling is enabled.</param>
    /// <exception cref="ArgumentNullException">The Y values or X values in <paramref name="data"/> are <see langword="null"/>.</exception>
    public SignalXY_UI(
        PlotHost plot,
        PlotSeriesPoints data,
        string color,
        bool autoscale,
        bool manualscale)
        : this(plot, data, color, autoscale, manualscale, null)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="SignalXY_UI"/> class.
    /// It plots the given values once and can show the data point nearest the pointer.</summary>
    /// <param name="plot">The plot control that shows the series.</param>
    /// <param name="data">The series name, Y values (<c>Value</c>), X values (<c>DateTime</c>) and Y axis index.</param>
    /// <param name="color">The hexadecimal color code of the series.</param>
    /// <param name="autoscale">Whether automatic scaling is enabled.</param>
    /// <param name="manualscale">Whether manual scaling is enabled.</param>
    /// <param name="coordinatesObs">The stream of pointer coordinates, or <see langword="null"/> to not follow the pointer.</param>
    /// <exception cref="ArgumentNullException">The Y values or X values in <paramref name="data"/> are <see langword="null"/>.</exception>
    public SignalXY_UI(
        PlotHost plot,
        PlotSeriesPoints data,
        string color,
        bool autoscale,
        bool manualscale,
        IObservable<Coordinates>? coordinatesObs)
    {
        ArgumentExceptionHelper.ThrowIfNull(data.Y, nameof(data));
        ArgumentExceptionHelper.ThrowIfNull(data.X, nameof(data));

        ChartSettings = new(itemName: data.Name!, color: color);
        _ = ChartSettings.DisposeWith(Disposables);
        ManualScale = manualscale;
        AutoScale = autoscale;

        Plot = plot;
        CreateSignal(color);
        PlotLine!.Data = new SignalXYSourceDoubleArray([.. data.X], [.. data.Y]);
        ChartSettings.AppearanceSubsriptions(Plot, PlotLine);
        ChartSettings.CreateCursorValues(Plot, color);

        if (coordinatesObs is null)
        {
            return;
        }

        MouseCoordinatesObs = coordinatesObs
            .SubscribeSynchronized(Plot.Plot, x =>
            {
                if (PlotLine!.Data.Count <= 0)
                {
                    return;
                }

                var closestCoordinate = PlotLine.GetNearestX(x, Plot.Plot.LastRender, float.MaxValue);

                ChartSettings.Crosshair!.Position = closestCoordinate.Coordinates;
                ChartSettings.Marker!.Position = closestCoordinate.Coordinates;
                ChartSettings.MarkerText!.Location = closestCoordinate.Coordinates;
                ChartSettings.MarkerText!.LabelText = SeriesSamples.PointerLabel(closestCoordinate.Coordinates, null);

                Plot.Refresh();
            })
            .DisposeWith(Disposables);
    }

    /// <summary>Gets or sets the plot control that shows the series.</summary>
    public PlotHost Plot { get; set; }

    /// <summary>Gets or sets the plot line to be displayed on the chart as an XY signal.</summary>
    public SignalXY? PlotLine { get; set; }

    /// <summary>Gets or sets the subscription used to observe mouse coordinate changes.</summary>
    /// <remarks>Dispose the returned object to stop receiving mouse coordinate updates and release associated
    /// resources. Assigning a new value may replace an existing subscription; ensure previous subscriptions are
    /// disposed if no longer needed.</remarks>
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

    /// <summary>Creates a new signal plot line with the specified color.</summary>
    /// <param name="color">A hexadecimal color string that determines the color of the signal line. Must be a valid hex
    /// color code.</param>
    /// <remarks>The signal is initialized with a single data point at the origin. The line width is set to 1
    /// pixel. If the color string is not a valid hex code, an exception may be thrown by the underlying color
    /// conversion method.</remarks>
    public void CreateSignal(string color)
    {
        double[] y = [0];
        double[] x = [0];
        PlotLine = Plot.Plot.Add.SignalXY(x, y);
        PlotLine.LineStyle.Width = 1F;
        PlotLine.Color = ChartObjects.ParseSeriesColor(color);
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

    /// <summary>Releases unmanaged and - optionally - managed resources.</summary>
    /// <param name="disposing"><see langword="true"/> to also dispose the pointer subscription; otherwise, <see langword="false"/>.</param>
    protected virtual void Dispose(bool disposing)
    {
        DisposalOperations.ReleaseManaged(
            this,
            disposing,
            static item => DisposalOperations.Release(item.MouseCoordinatesObs));
        RxObjectOperations.Dispose(in _state, disposing);
    }
}
