// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif
using CrissCross.Plot;
using CrissCross.Plot.DataSources;
using CrissCross.Plot.Plottables;

#if REACTIVE_SHIM
using static ReactiveUI.Binding.Reactive.ReactiveUIBindingExtensions;
#else
using static ReactiveUI.Binding.ReactiveUIBindingExtensions;
#endif

using Color = CrissCross.Plot.Color;
#if PLOT_MAUI && REACTIVELIST_REACTIVE
using PlatformControl = CrissCross.Reactive.Maui.Plot.MauiPlot;
#elif PLOT_MAUI
using PlatformControl = CrissCross.Maui.Plot.MauiPlot;
#elif PLOT_AVALONIA && REACTIVELIST_REACTIVE
using PlatformControl = CrissCross.Reactive.Avalonia.Plot.AvaPlot;
#elif PLOT_AVALONIA
using PlatformControl = CrissCross.Avalonia.Plot.AvaPlot;
#elif PLOT_WINUI && REACTIVELIST_REACTIVE
using PlatformControl = CrissCross.Reactive.WinUI.Plot.WinUiPlot;
#elif PLOT_WINUI
using PlatformControl = CrissCross.WinUI.Plot.WinUiPlot;
#elif REACTIVELIST_REACTIVE
using PlatformControl = CrissCross.Reactive.WPF.Plot.WpfPlot;
#else
using PlatformControl = CrissCross.WPF.Plot.WpfPlot;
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

/// <summary>Draws one data series on a chart and keeps it up to date as reactive plot updates arrive.</summary>
#if PLOT_MAUI
internal sealed partial class MauiReactivePlotAdapter : IReactivePlotAdapter, IKeepsOldestPoints
#elif PLOT_AVALONIA
internal sealed partial class AvaloniaReactivePlotAdapter : IReactivePlotAdapter, IKeepsOldestPoints
#elif PLOT_WINUI
internal sealed partial class WinUiReactivePlotAdapter : IReactivePlotAdapter, IKeepsOldestPoints
#else
internal sealed partial class WpfReactivePlotAdapter : IReactivePlotAdapter, IKeepsOldestPoints
#endif
{
    /// <summary>The live chart view model that shows the series.</summary>
    private readonly LiveChartViewModel _chart;

    /// <summary>The series color to use when an update does not name one.</summary>
    private readonly string _color;

    /// <summary>The user-editable series settings, which are kept between source updates.</summary>
    private readonly ReactivePlotSeriesSettings _settings;

    /// <summary>The data feed for a signal series, or <see langword="null"/> for other plot types.</summary>
    private readonly Signal<PlotSeriesPoints>? _signalSubject;

    /// <summary>The data feed for a scatter series, or <see langword="null"/> for other plot types.</summary>
    private readonly Signal<PlotSeriesPoints>? _scatterSubject;

    /// <summary>The data feed for a data logger series, or <see langword="null"/> for other plot types.</summary>
    private readonly Signal<CappedSeriesValues>? _dataLoggerSubject;

    /// <summary>The data feed for a streamer series, or <see langword="null"/> for other plot types.</summary>
    private readonly Signal<PlotSeriesPoints>? _streamerSubject;

    /// <summary>The kept X values, used to redraw the series after appends and setting changes.</summary>
    private readonly List<double> _retainedX = [];

    /// <summary>The kept Y values, used to redraw the series after appends and setting changes.</summary>
    private readonly List<double> _retainedY = [];

    /// <summary>The points on the chart, which a line, step line, area, stem or points series reads each time it is drawn.</summary>
    private readonly List<Coordinates> _shownPoints = [];

    /// <summary>What changes while the series lives. It is written under the plot lock only.</summary>
    private ReactivePlotAdapterState _state;

    /// <summary>A flag that is nonzero after the adapter has been disposed.</summary>
    private int _disposed;

    /// <summary>Initializes a new instance of the adapter.</summary>
    /// <param name="chart">The live chart view model that will show the series. Its plot must exist.</param>
    /// <param name="key">The key that identifies the series.</param>
    /// <param name="plotType">The way the series is drawn.</param>
    /// <param name="color">The default series color, as a color name or a hexadecimal value that starts with <c>#</c>.</param>
    /// <exception cref="ArgumentNullException"><paramref name="chart"/> or <paramref name="color"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="plotType"/> is not a supported plot type.</exception>
#if PLOT_MAUI
    internal MauiReactivePlotAdapter(LiveChartViewModel chart, PlotSeriesKey key, PlotType plotType, string color)
#elif PLOT_AVALONIA
    internal AvaloniaReactivePlotAdapter(LiveChartViewModel chart, PlotSeriesKey key, PlotType plotType, string color)
#elif PLOT_WINUI
    internal WinUiReactivePlotAdapter(LiveChartViewModel chart, PlotSeriesKey key, PlotType plotType, string color)
#else
    internal WpfReactivePlotAdapter(LiveChartViewModel chart, PlotSeriesKey key, PlotType plotType, string color)
#endif
    {
        ArgumentExceptionHelper.ThrowIfNull(chart);
        ArgumentExceptionHelper.ThrowIfNull(color);

        _chart = chart;
        _color = color;
        Key = key;
        PlotType = plotType;
        _settings = new(key, plotType, color);
        _state = new() { Surface = CurrentSurface! };
        _signalSubject = plotType == PlotType.Signal ? new() : null;
        _scatterSubject = plotType == PlotType.Scatter ? new() : null;
        _dataLoggerSubject = plotType == PlotType.DataLogger ? new() : null;
        _streamerSubject = plotType == PlotType.Streamer ? new() : null;
        using (SyncedPlot.EnterSync())
        {
            var ui = CreateUi(plotType);
            _chart.ListChanges.Run(() => _chart.SeriesSettings.Add(_settings));
            _settings.PropertyChanged += SettingsChanged;
            _chart.PropertyChanged += ChartSettingsChanged;
            _state = _state with { Ui = ui };
            AddUiIfPresent();
        }
    }

    /// <summary>Gets the key that identifies the series.</summary>
    public PlotSeriesKey Key { get; }

    /// <summary>Gets the way the series is drawn.</summary>
    public PlotType PlotType { get; }

    /// <inheritdoc/>
    public bool KeepsOldestPoints
    {
        get => _state.KeepsOldestPoints;
        set
        {
            using (SyncedPlot.EnterSync())
            {
                _state = _state with { KeepsOldestPoints = value };
            }
        }
    }

    /// <summary>Gets the plot control that the series is drawn on.</summary>
    private PlatformControl Surface => _state.Surface!;

    /// <summary>Gets the lock of the plot that the next change goes to: the plot of the chart's control, or the last one when it has none.</summary>
    private CrissCross.Plot.Plot SyncedPlot => (CurrentSurface ?? Surface).Plot;

    /// <summary>Gets the plot that the series is drawn on.</summary>
    private CrissCross.Plot.Plot DrawnPlot => Surface.Plot;

    /// <summary>Applies an update to the series and redraws the chart. A paused series ignores every update except a clear.</summary>
    /// <param name="update">The data, X-axis kind and options to apply.</param>
    /// <exception cref="ObjectDisposedException">The adapter has been disposed.</exception>
    public void Apply(ReactivePlotUpdate update)
    {
        using (SyncedPlot.EnterSync())
        {
            ApplyCore(update);
        }
    }

    /// <summary>Removes the series and its settings from the chart and releases its resources. Later calls do nothing.</summary>
    public void Dispose()
    {
        using (SyncedPlot.EnterSync())
        {
            // The series may still be on a control that the chart has since replaced, so that plot is locked too.
            using (DrawnPlot.EnterSync())
            {
                DisposeCore();
            }
        }
    }

    /// <summary>Converts X values to the form the chart draws. Tick values become OLE Automation dates in local time.</summary>
    /// <param name="x">The source X values.</param>
    /// <param name="axisKind">The way the X values are read. Only tick values are converted.</param>
    /// <returns>A new array of X values to draw. A tick value that is not a time becomes <see cref="double.NaN"/>, which draws a gap.</returns>
    internal static double[] ConvertXValues(IReadOnlyList<double> x, PlotXAxisKind axisKind)
    {
        double[] converted = [.. x];
        ConvertInPlace(converted, axisKind);
        return converted;
    }

    /// <summary>Changes X values to the form the chart draws.</summary>
    /// <param name="x">The X values to change.</param>
    /// <param name="axisKind">The way the X values are read. Only tick values are changed.</param>
    private static void ConvertInPlace(double[] x, PlotXAxisKind axisKind)
    {
        if (axisKind != PlotXAxisKind.Ticks)
        {
            return;
        }

        for (var i = 0; i < x.Length; i++)
        {
            x[i] = ClockTicks.ToAxisPosition(x[i]);
        }
    }

    /// <summary>Replaces the data of a signal XY UI element with an empty data set.</summary>
    /// <param name="signalXy">The signal XY UI element to clear.</param>
    private static void ClearSignalXy(SignalXY_UI signalXy) =>
        signalXy.PlotLine!.Data = new SignalXYSourceDoubleArray([], []);

    /// <summary>Tells subscribers that a data feed has ended, then disposes it.</summary>
    /// <typeparam name="T">The type of value the feed sends.</typeparam>
    /// <param name="subject">The data feed, or <see langword="null"/> to do nothing.</param>
    private static void DisposeSubject<T>(Signal<T>? subject)
    {
        if (subject is null)
        {
            return;
        }

        subject.OnCompleted();
        subject.Dispose();
    }

    /// <summary>Adds a step line, which joins points with horizontal and vertical segments.</summary>
    /// <param name="plot">The plot that receives the line.</param>
    /// <param name="points">The points to draw. The line reads this list each time it is drawn.</param>
    /// <returns>The new scatter line.</returns>
    private static Scatter CreateStepLine(CrissCross.Plot.Plot plot, List<Coordinates> points)
    {
        var scatter = plot.Add.ScatterLine(points);
        scatter.ConnectStyle = ConnectStyle.StepHorizontal;
        return scatter;
    }

    /// <summary>Adds a bar for each point.</summary>
    /// <param name="plot">The plot that receives the bars.</param>
    /// <param name="points">Where each bar stands and the value it shows.</param>
    /// <returns>The new bar series.</returns>
    private static BarPlot CreateBars(CrissCross.Plot.Plot plot, List<Coordinates> points)
    {
        List<Bar> bars = [with(capacity: points.Count)];
        SeriesSamples.PlaceBars(bars, points);
        return plot.Add.Bars(bars);
    }

    /// <summary>Sets the legend text of a series.</summary>
    /// <param name="plottable">The drawn series item. It is a stem series or has legend text of its own.</param>
    /// <param name="name">The series name.</param>
    /// <param name="showInLegend"><see langword="true"/> to show the name; <see langword="false"/> to set empty legend text.</param>
    private static void SetLegendText(IPlottable plottable, string name, bool showInLegend)
    {
        var legendText = showInLegend ? name : string.Empty;
        if (plottable is IHasLegendText legend)
        {
            legend.LegendText = legendText;
            return;
        }

        ((LollipopPlot)plottable).LegendText = legendText;
    }

    /// <summary>Gives a streamer a new view.</summary>
    /// <param name="streamer">The streamer.</param>
    /// <param name="mode">How the newest values enter the view.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="mode"/> is not a known value.</exception>
    private static void ShowStreamerView(DataStreamer streamer, StreamerViewMode mode)
    {
        switch (mode)
        {
            case StreamerViewMode.ScrollLeft:
            {
                streamer.ViewScrollLeft();
                break;
            }

            case StreamerViewMode.ScrollRight:
            {
                streamer.ViewScrollRight();
                break;
            }

            case StreamerViewMode.WipeLeft:
            {
                streamer.ViewWipeLeft();
                break;
            }

            case StreamerViewMode.WipeRight:
            {
                streamer.ViewWipeRight();
                break;
            }

            default:
            {
                throw new ArgumentOutOfRangeException(nameof(mode), mode, "Unsupported streamer view mode.");
            }
        }
    }

    /// <summary>Tells whether an update kind is one that the adapter knows. An update of another kind changes nothing.</summary>
    /// <param name="kind">The kind of the update.</param>
    /// <returns><see langword="true"/> for appends, replaces and clears.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool IsKnownKind(ReactivePlotUpdateKind kind) =>
        kind is ReactivePlotUpdateKind.Append or ReactivePlotUpdateKind.Replace or ReactivePlotUpdateKind.Clear;

    /// <summary>Applies a complete update. The caller must hold the plot lock.</summary>
    /// <param name="update">The data, X-axis kind and options to apply.</param>
    /// <exception cref="ObjectDisposedException">The adapter has been disposed.</exception>
    private void ApplyCore(ReactivePlotUpdate update)
    {
        EnsureNotDisposed();
        if (!IsKnownKind(update.Kind))
        {
            return;
        }

        FollowSurface();
        if (!_state.SettingsInitialized && update.Kind != ReactivePlotUpdateKind.Clear)
        {
            _settings.Initialize(update);
            _state = _state with { SettingsInitialized = true };
        }

        if (_settings.IsPaused && update.Kind != ReactivePlotUpdateKind.Clear)
        {
            return;
        }

        var incomingSnapshot = update.MaxPoints is not null && PlotType != PlotType.DataLogger;
        _state = _state with { IncomingSnapshot = incomingSnapshot };
        if (_settings.MaxPoints is { } maxPoints && maxPoints != update.MaxPoints)
        {
            update = update with { MaxPoints = maxPoints };
        }

        ConfigureXAxis(update.XAxisKind);
        _state = _state with { LastXAxisKind = update.XAxisKind };
        if (TryApplyClear(update))
        {
            return;
        }

        ApplyStreamerSettings();

        ApplyPlotUpdate(update);
        TrimUiPoints();
        ApplyStyle(_settings.CreateStyle());
        AssignAxis(update.Key.Axis);
        RefreshSurface();
    }

    /// <summary>Removes the series and releases its resources once. The caller must hold the plot lock.</summary>
    private void DisposeCore()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
        {
            return;
        }

        _settings.PropertyChanged -= SettingsChanged;
        _chart.PropertyChanged -= ChartSettingsChanged;
        _chart.ListChanges.Run(() => _chart.SeriesSettings.Remove(_settings));
        _settings.Dispose();
        if (_state.Ui is not null)
        {
            DetachUi(_state.Ui);
        }

        DisposeSubject(_signalSubject);
        DisposeSubject(_scatterSubject);
        DisposeSubject(_dataLoggerSubject);
        DisposeSubject(_streamerSubject);
        _state.Ui?.Dispose();
        RemoveSnapshotPlottable();
    }

    /// <summary>Creates the UI element that a plot type has from the start, on the current control.</summary>
    /// <param name="plotType">The way the series is drawn.</param>
    /// <returns>The element, or <see langword="null"/> when the plot type creates one later or uses none.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="plotType"/> is not a supported plot type.</exception>
    private IPlottableUI? CreateUi(PlotType plotType) =>
        plotType switch
        {
            PlotType.Scatter => new ScatterUI(Surface, _scatterSubject!, _color),
            PlotType.DataLogger => new DataLoggerUI(Surface, _dataLoggerSubject!, _color),
            PlotType.Streamer => new StreamerUI(
                Surface,
                _streamerSubject!,
                fs: 1,
                sampleCount: 1,
                plottedPointCount: Math.Max(1, _chart.NumberPointsPlotted),
                _color),
            PlotType.Signal or PlotType.SignalXY or PlotType.Line or PlotType.StepLine or PlotType.Area or PlotType.Bar or PlotType.Stem or PlotType.Points => null,
            _ => throw new ArgumentOutOfRangeException(nameof(plotType), plotType, "Unsupported reactive plot type."),
        };

    /// <summary>Draws the series again when the chart has a new plot control. The caller must hold the lock of the new plot.</summary>
    private void FollowSurface()
    {
        if (CurrentSurface is not { } current || ReferenceEquals(current, Surface))
        {
            return;
        }

        // The old plot is locked too, because the series leaves it.
        using (DrawnPlot.EnterSync())
        {
            MoveTo(current);
        }
    }

    /// <summary>Takes the series off its plot and draws it on another control, with the points it showed.</summary>
    /// <param name="control">The control that the series moves to.</param>
    private void MoveTo(PlatformControl control)
    {
        var old = _state.Ui;
        Coordinates[] points = old switch
        {
            SignalUI signal => [.. signal.PlotLine!.Data.Coordinates],
            DataLoggerUI dataLogger => [.. dataLogger.PlotLine!.Data.Coordinates],
            _ => [],
        };
        var samples = (old as StreamerUI)?.PlotLine!.Data;
        RemoveUi(old);
        RemoveSnapshotPlottable();
        _state = _state with { Surface = control, Ui = null };
        DrawAgain(old is SignalUI, points);
        if (samples is not null)
        {
            ((StreamerUI)_state.Ui!).PlotLine!.Data = samples;
        }

        ReapplyRetainedData();
        if (!_state.SettingsInitialized)
        {
            return;
        }

        ApplyStyle(_settings.CreateStyle());
    }

    /// <summary>Takes the element of a moved series off the chart and releases it.</summary>
    /// <param name="ui">The element, or <see langword="null"/> to do nothing.</param>
    private void RemoveUi(IPlottableUI? ui)
    {
        if (ui is null)
        {
            return;
        }

        DetachUi(ui);
        ui.Dispose();
    }

    /// <summary>Creates the UI element of a moved series and gives it the points of the old one.</summary>
    /// <param name="isSignal">Whether the old element was a signal, which is created for an X-axis kind.</param>
    /// <param name="points">The points that the old element showed.</param>
    private void DrawAgain(bool isSignal, Coordinates[] points)
    {
        if (isSignal)
        {
            EnsureSignalUi(_state.LastXAxisKind);
            ((SignalUI)_state.Ui!).PlotLine!.Data.Coordinates.AddRange(points);
            return;
        }

        var ui = CreateUi(PlotType);
        _state = _state with { Ui = ui };
        AddUiIfPresent();
        if (ui is not DataLoggerUI dataLogger)
        {
            return;
        }

        dataLogger.PlotLine!.Data.Coordinates.AddRange(points);
    }

    /// <summary>Takes the element of a series off the chart.</summary>
    /// <param name="ui">The element of the series.</param>
    private void DetachUi(IPlottableUI ui)
    {
        ui.ChartSettings.PropertyChanged -= UiSettingsChanged;
        _chart.ListChanges.Run(() => _chart.PlotLinesCollectionUI.Remove(ui));
        ui.RemoveFromPlot(Surface.Plot);
        _chart.UpdateChartObjectsCollection();
    }

    /// <summary>Redraws the plot control, when the chart has one.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void RefreshSurface() => CurrentSurface?.Refresh();

    /// <summary>Makes the chart X axis match the X values of the series.</summary>
    /// <param name="axisKind">The way the X values are read.</param>
    private void ConfigureXAxis(PlotXAxisKind axisKind)
    {
        var isDateTime = axisKind is PlotXAxisKind.OADate or PlotXAxisKind.Ticks;
        if (_chart.IsXAxisDateTime == isDateTime)
        {
            return;
        }

        if (isDateTime)
        {
            _chart.CreateAxisWithTimeStamp();
        }
        else
        {
            _chart.CreateAxisWithPoints();
        }

        _chart.IsXAxisDateTime = isDateTime;
    }

    /// <summary>Puts the kept points straight into the scatter series, so that a later clear cannot be overtaken by them.</summary>
    /// <param name="update">The incoming update.</param>
    private void ApplyScatter(ReactivePlotUpdate update)
    {
        var arrays = FillArrays(update);
        ((ScatterUI)_state.Ui!).ShowOwned(arrays.X, arrays.Y);
    }

    /// <summary>Replaces the streamer buffer with zeros, when the series has one.</summary>
    /// <param name="streamer">The streamer UI element.</param>
    private void ClearStreamer(StreamerUI streamer)
    {
        if (streamer.PlotLine?.Data is null)
        {
            return;
        }

        streamer.PlotLine.Data = new(new double[GetStreamerCapacity()]);
    }

    /// <summary>Throws when the adapter has been disposed.</summary>
    /// <exception cref="ObjectDisposedException">The adapter has been disposed.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void EnsureNotDisposed() =>
        ObjectDisposedExceptionHelper.ThrowIf(Volatile.Read(ref _disposed) != 0, this);

    /// <summary>Clears the series when the update is a clear, or a replace of a series that adds to the points it holds.</summary>
    /// <param name="update">The incoming update.</param>
    /// <returns><see langword="true"/> for a clear, which needs no further work; otherwise, <see langword="false"/>.</returns>
    private bool TryApplyClear(ReactivePlotUpdate update)
    {
        if (update.Kind == ReactivePlotUpdateKind.Clear)
        {
            ApplyClear(update);
            return true;
        }

        // Every other plot type is drawn again from the points of the update, so it needs no clear.
        if (update.Kind == ReactivePlotUpdateKind.Replace && PlotType is PlotType.Signal or PlotType.DataLogger or PlotType.Streamer)
        {
            ClearUi();
        }

        return false;
    }

    /// <summary>Sends the update data to the series in the way its plot type needs.</summary>
    /// <param name="update">An update that is not a clear.</param>
    private void ApplyPlotUpdate(ReactivePlotUpdate update)
    {
        switch (PlotType)
        {
            case PlotType.Signal:
            {
                ApplySignal(update);
                break;
            }

            case PlotType.Scatter:
            {
                ApplyScatter(update);
                break;
            }

            case PlotType.DataLogger:
            {
                ApplyDataLogger(update);
                break;
            }

            case PlotType.Streamer:
            {
                ApplyStreamer(update);
                break;
            }

            case PlotType.SignalXY:
            {
                ApplySignalXy(update);
                break;
            }

            default:
            {
                // The constructor rejects every type that is not one of the chart types drawn from a snapshot.
                ApplySnapshot(update);
                break;
            }
        }
    }

    /// <summary>Shows the kept points as a line, step line, area, bar, stem or points series. An item that is on the plot stays and shows the new points.</summary>
    /// <param name="update">The incoming update.</param>
    private void ApplySnapshot(ReactivePlotUpdate update)
    {
        ShowNewestPoints(update);
        var plot = Surface.Plot;
        if (_state.SnapshotPlottable is { } drawn && plot.PlottableList.Contains(drawn))
        {
            // Every other item reads the list of points when it is drawn.
            if (drawn is BarPlot bars)
            {
                SeriesSamples.PlaceBars(bars.Bars, _shownPoints);
            }

            return;
        }

        // The style, legend text and area fill are applied after this method.
        IPlottable snapshotPlottable = PlotType switch
        {
            PlotType.StepLine => CreateStepLine(plot, _shownPoints),
            PlotType.Bar => CreateBars(plot, _shownPoints),
            PlotType.Stem => plot.Add.Lollipop(_shownPoints),
            PlotType.Points => plot.Add.ScatterPoints(_shownPoints),
            _ => plot.Add.ScatterLine(_shownPoints),
        };
        _state = _state with { SnapshotPlottable = snapshotPlottable };
    }

    /// <summary>Adds an update to the kept points and puts the newest ones in the list that the series is drawn from.</summary>
    /// <param name="update">The incoming update.</param>
    private void ShowNewestPoints(ReactivePlotUpdate update)
    {
        // Points that are on the chart stay in the list when the update only adds to them.
        var isTicks = update.XAxisKind == PlotXAxisKind.Ticks;
        var isAdded = update.Kind == ReactivePlotUpdateKind.Append && !_state.IncomingSnapshot && _state.ShownAsTicks == isTicks;
        var added = update.X.Count;
        var count = PrepareSnapshotUpdate(update);
        SeriesSamples.ShowNewest(_shownPoints, _retainedX, _retainedY, count, isAdded ? added : count, isTicks);
        _state = _state with { ShownAsTicks = isTicks };
    }

    /// <summary>Applies a style to the active series.</summary>
    /// <param name="style">The series style.</param>
    private void ApplyStyle(ReactivePlotSeriesStyle style)
    {
        ApplyUiSettings(style);

        if (_state.SnapshotPlottable is null)
        {
            return;
        }

        var color = ColorNames.Resolve(style.Color!);
        SetLegendText(_state.SnapshotPlottable, _settings.SeriesLabel, style.ShowInLegend);
        _state.SnapshotPlottable.IsVisible = style.LineMode != PlotLineMode.Hidden;
        if (PlotType == PlotType.Area && _state.SnapshotPlottable is Scatter area)
        {
            area.FillY = style.BaselineMode != PlotBaselineMode.None;
            area.FillYValue = style.BaselineMode == PlotBaselineMode.Custom ? style.Baseline : 0;
        }

        switch (_state.SnapshotPlottable)
        {
            case Scatter scatter:
            {
                ApplyLineAndMarkerStyle(scatter, color, style);
                break;
            }

            case BarPlot bars:
            {
                bars.Color = color;
                break;
            }

            default:
            {
                ApplyLineAndMarkerStyle((LollipopPlot)_state.SnapshotPlottable, color, style);
                break;
            }
        }

        static void ApplyLineAndMarkerStyle<TSeries>(TSeries series, Color color, ReactivePlotSeriesStyle style)
            where TSeries : class, IHasLine, IHasMarker
        {
            series.LineColor = color;
            series.MarkerColor = color;
            series.LineWidth = style.LineMode == PlotLineMode.MarkersOnly ? 0 : style.LineWidth;
            series.MarkerSize = style.LineMode == PlotLineMode.LineOnly ? 0 : style.MarkerSize;
        }
    }

    /// <summary>Copies the settings and style to the series UI element, if the series has one.</summary>
    /// <param name="style">The style to apply.</param>
    private void ApplyUiSettings(ReactivePlotSeriesStyle style)
    {
        if (_state.Ui is null)
        {
            return;
        }

        _state = _state with { ApplyingSettings = true };
        try
        {
            _state.Ui.ChartSettings.LineWidth = style.LineWidth;
            _state.Ui.ChartSettings.ItemName = _settings.SeriesLabel;
            _state.Ui.NumberPointsPlotted = GetPointLimit();
            _state.Ui.UseFixedNumberOfPoints = GetPointLimit() != int.MaxValue;
            _state.Ui.ChartSettings.IsCrossHairVisible = _settings.IsCrossHairVisible;
            _state.Ui.ChartSettings.IsChecked = style.LineMode != PlotLineMode.Hidden;
            _state.Ui.ChartSettings.Visibility = style.LineMode == PlotLineMode.Hidden ? "Invisible" : "Visible";
            if (!string.IsNullOrWhiteSpace(style.Color))
            {
                _state.Ui.ChartSettings.Color = style.Color;
            }

            ApplyUiStyle(style);
        }
        finally
        {
            _state = _state with { ApplyingSettings = false };
        }
    }

    /// <summary>Saves visibility and crosshair changes made on the series UI element to the series settings.</summary>
    /// <param name="sender">The chart settings that changed.</param>
    /// <param name="args">The details that name the changed property.</param>
    private void UiSettingsChanged(object? sender, PropertyChangedEventArgs args)
    {
        if (_state.ApplyingSettings || !_state.SettingsInitialized)
        {
            return;
        }

        var chartSettings = (ChartObjects)sender!;
        if (args.PropertyName == nameof(ChartObjects.IsChecked))
        {
            _settings.IsVisible = chartSettings.IsChecked;
        }

        if (args.PropertyName != nameof(ChartObjects.IsCrossHairVisible))
        {
            return;
        }

        _settings.IsCrossHairVisible = chartSettings.IsCrossHairVisible;
    }

    /// <summary>Restyles and redraws the series as soon as its settings change.</summary>
    /// <param name="sender">The series settings that changed.</param>
    /// <param name="args">The details that name the changed property.</param>
    private void SettingsChanged(object? sender, PropertyChangedEventArgs args)
    {
        using (SyncedPlot.EnterSync())
        {
            if (!_state.SettingsInitialized || Volatile.Read(ref _disposed) != 0)
            {
                return;
            }

            FollowSurface();
            ApplyStyle(_settings.CreateStyle());
            TrimUiPoints();
            if (args.PropertyName == nameof(ReactivePlotSeriesSettings.MaxPoints))
            {
                ReapplyRetainedData();
            }

            RefreshSurface();
        }
    }

    /// <summary>Redraws the series when the chart-wide point limit changes, without waiting for new data.</summary>
    /// <param name="sender">The chart view model that changed.</param>
    /// <param name="args">The details that name the changed property.</param>
    private void ChartSettingsChanged(object? sender, PropertyChangedEventArgs args)
    {
        if (args.PropertyName is not (nameof(LiveChartViewModel.NumberPointsPlotted) or nameof(LiveChartViewModel.UseFixedNumberOfPoints)))
        {
            return;
        }

        using (SyncedPlot.EnterSync())
        {
            // A handler that ran before this one may have disposed the series.
            if (Volatile.Read(ref _disposed) != 0)
            {
                return;
            }

            FollowSurface();
            ReapplyRetainedData();
            ApplyStyle(_settings.CreateStyle());
            TrimUiPoints();
            RefreshSurface();
        }
    }

    /// <summary>Redraws the kept data without waiting for the source to send more. It does nothing when no data is kept.</summary>
    private void ReapplyRetainedData()
    {
        if (_retainedX.Count == 0 || Volatile.Read(ref _disposed) != 0)
        {
            return;
        }

        var replay = new ReactivePlotUpdate(
            Key,
            PlotType,
            ReactivePlotUpdateKind.Replace,
            _retainedX.ToArray(),
            _retainedY.ToArray(),
            _state.LastXAxisKind,
            0,
            _settings.MaxPoints,
            _settings.CreateStyle());
        ApplyPlotUpdate(replay);
        ApplyStyle(replay.Style!);
        AssignAxis(Key.Axis);
    }

    /// <summary>Removes the oldest points above the point limit from signal and data logger series.</summary>
    private void TrimUiPoints()
    {
        var points = _state.Ui switch
        {
            SignalUI signal => signal.PlotLine!.Data.Coordinates,
            DataLoggerUI dataLogger => dataLogger.PlotLine!.Data.Coordinates,
            _ => null,
        };

        if (points is null)
        {
            return;
        }

        if (PlotType is PlotType.Signal or PlotType.DataLogger && KeepsOldestPoints)
        {
            SeriesSamples.TrimSeries(points, _settings.MaxPoints, keepsOldest: true);
        }

        SeriesSamples.TrimSeries(points, GetPointLimit(), keepsOldest: false);
    }

    /// <summary>Finds the smallest point limit set by the series and, when it uses a fixed number of points, by the chart.</summary>
    /// <returns>The largest number of points to show, or <see cref="int.MaxValue"/> when there is no limit.</returns>
    private int GetPointLimit()
    {
        // A signal or data logger chart that keeps its oldest points applies the series limit apart from the chart limit.
        var series = (PlotType is PlotType.Signal or PlotType.DataLogger && KeepsOldestPoints ? null : _settings.MaxPoints) ?? int.MaxValue;
        return _chart.UseFixedNumberOfPoints ? Math.Min(series, Math.Max(1, _chart.NumberPointsPlotted)) : series;
    }

    /// <summary>Gets the number of samples that a streamer series shows.</summary>
    /// <returns>The limit of the series, or the chart's number of points when it has none. It is at least one.</returns>
    private int GetStreamerCapacity() => _settings.MaxPoints ?? Math.Max(1, _chart.NumberPointsPlotted);

    /// <summary>Applies visibility, color, line, marker, legend and streamer settings to the item drawn by the series UI element.</summary>
    /// <param name="style">The style to apply.</param>
    /// <exception cref="ArgumentOutOfRangeException">The streamer view mode is not a known value.</exception>
    private void ApplyUiStyle(ReactivePlotSeriesStyle style)
    {
        // Every series UI element draws its item in its constructor, but its owner can set the item to null.
        if (_state.Ui!.GetPlottable() is not { } plottable)
        {
            return;
        }

        plottable.IsVisible = style.LineMode != PlotLineMode.Hidden;
        var color = ColorNames.Resolve(style.Color!);
        var line = (IHasLine)plottable;
        line.LineStyle.Width = style.LineMode == PlotLineMode.MarkersOnly ? 0 : style.LineWidth;
        line.LineStyle.Color = color;

        var marker = (IHasMarker)plottable;
        marker.MarkerStyle.Size = style.LineMode == PlotLineMode.LineOnly ? 0 : style.MarkerSize;
        marker.MarkerStyle.FillColor = color;
        marker.MarkerStyle.LineColor = color;

        ApplyStreamerSettings();

        SetLegendText(plottable, _settings.SeriesLabel, style.ShowInLegend);
    }

    /// <summary>Applies the sample period, buffer size and view mode to a streamer series. Changing the buffer size empties the buffer.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The streamer view mode is not a known value.</exception>
    private void ApplyStreamerSettings()
    {
        if (_state.Ui is not StreamerUI { PlotLine: { } streamer })
        {
            return;
        }

        var capacity = GetStreamerCapacity();
        if (streamer.Data.Length != capacity)
        {
            streamer.Data = new(new double[capacity]);
        }

        streamer.Period = _settings.SamplePeriod;

        var mode = _settings.StreamerViewMode;
        if (_state.StreamerView is { } view && _state.StreamerViewMode == mode && ReferenceEquals(view, streamer.Renderer))
        {
            return;
        }

        ShowStreamerView(streamer, mode);
        _state = _state with { StreamerView = streamer.Renderer, StreamerViewMode = mode };
    }

    /// <summary>Sends an update to the signal series, creating its UI element when needed.</summary>
    /// <param name="update">The incoming update.</param>
    private void ApplySignal(ReactivePlotUpdate update)
    {
        EnsureSignalUi(update.XAxisKind);

        // The points go in directly: the signal source queues them, and a clear or a trim would overtake them.
        ((SignalUI)_state.Ui!).ShowBound(update.Y, update.X, update.MaxPoints, KeepsOldestPoints);
    }

    /// <summary>Sends the Y values and the point limit to the data logger series.</summary>
    /// <param name="update">The incoming update.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ApplyDataLogger(ReactivePlotUpdate update) =>
        ((DataLoggerUI)_state.Ui!).ShowBound(update.Y, update.MaxPoints, GetPointLimit(), KeepsOldestPoints);

    /// <summary>Sends the update values to the streamer series.</summary>
    /// <param name="update">The incoming update.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ApplyStreamer(ReactivePlotUpdate update) =>
        ((StreamerUI)_state.Ui!).ShowBound(update.Y, update.X);

    /// <summary>Adds the current UI element to the chart, watches its settings and assigns its Y axis.</summary>
    private void AddUi()
    {
        // The list may take the element later, so the element is held here rather than read from the state then.
        var ui = _state.Ui!;
        _chart.ListChanges.Run(() => _chart.PlotLinesCollectionUI.Add(ui));
        ui.ChartSettings.PropertyChanged += UiSettingsChanged;
        _chart.UpdateChartObjectsCollection();
        AssignAxis(Key.Axis);
    }

    /// <summary>Creates the signal UI element, or replaces it when the X-axis kind changes.</summary>
    /// <param name="axisKind">The way the X values are read.</param>
    private void EnsureSignalUi(PlotXAxisKind axisKind)
    {
        if (_state.Ui is SignalUI && _state.SignalXAxisKind == axisKind)
        {
            return;
        }

        CreateSignalUi(axisKind);
    }

    /// <summary>Creates the signal UI element in place of the one that is there.</summary>
    /// <param name="axisKind">The way the X values are read.</param>
    private void CreateSignalUi(PlotXAxisKind axisKind)
    {
        if (_state.Ui is not null)
        {
            var old = _state.Ui;
            old.ChartSettings.PropertyChanged -= UiSettingsChanged;
            _chart.ListChanges.Run(() => _chart.PlotLinesCollectionUI.Remove(old));
            old.RemoveFromPlot(Surface.Plot);
            old.Dispose();
            _state = _state with { Ui = null };
            _chart.UpdateChartObjectsCollection();
        }

        _state = _state with { SignalXAxisKind = axisKind };
        var fixedPoints = _chart.WhenAnyValue(static x => x.UseFixedNumberOfPoints);
        var numberPointsPlotted = _chart.WhenAnyValue(static x => x.NumberPointsPlotted);
        var ui = new SignalUI(
            Surface,
            _signalSubject!,
            _chart.MouseCoordinatesObservable,
            _color,
            new SignalUIOptions { FixedPoints = fixedPoints, NumberPointsPlotted = numberPointsPlotted, Ticks = axisKind == PlotXAxisKind.Ticks });
        _state = _state with { Ui = ui };
        AddUi();
    }

    /// <summary>Adds the points of an append or replace update to the kept points and drops the oldest ones above the series limit.</summary>
    /// <param name="update">The incoming update.</param>
    /// <returns>The number of kept points to show: as many of the newest as the point limit allows.</returns>
    private int PrepareSnapshotUpdate(ReactivePlotUpdate update)
    {
        if (update.Kind == ReactivePlotUpdateKind.Replace || _state.IncomingSnapshot)
        {
            _retainedX.Clear();
            _retainedY.Clear();
        }

        _retainedX.AddRange(update.X);
        _retainedY.AddRange(update.Y);
        var maxPoints = update.MaxPoints ?? int.MaxValue;
        var excess = SeriesSamples.ExcessCount(_retainedX.Count, maxPoints);
        _retainedX.RemoveRange(0, excess);
        _retainedY.RemoveRange(0, excess);

        return Math.Min(_retainedX.Count, GetPointLimit());
    }

    /// <summary>Adds an update to the kept points and copies the ones to show, in the arrays of the last update when it showed as many.</summary>
    /// <param name="update">The incoming update.</param>
    /// <returns>The arrays, which hold the points at their places on the chart.</returns>
    private ReactivePlotArrays FillArrays(ReactivePlotUpdate update)
    {
        var count = PrepareSnapshotUpdate(update);
        if (_state.Arrays is not { } arrays || arrays.X.Length != count)
        {
            arrays = new(new double[count], new double[count], null);
            _state = _state with { Arrays = arrays };
        }

        _retainedX.CopyTo(_retainedX.Count - count, arrays.X, 0, count);
        _retainedY.CopyTo(_retainedY.Count - count, arrays.Y, 0, count);
        ConvertInPlace(arrays.X, update.XAxisKind);
        return arrays;
    }

    /// <summary>Creates the signal XY UI element on first use, or shows the new points on later updates.</summary>
    /// <param name="update">The incoming update.</param>
    private void ApplySignalXy(ReactivePlotUpdate update)
    {
        var points = FillArrays(update);
        if (_state.Ui is not SignalXY_UI signalXy)
        {
            var key = update.Key;
            var ui = new SignalXY_UI(
                Surface,
                new PlotSeriesPoints(key.Name, points.X, points.Y, key.Axis),
                _color,
                coordinatesObs: _chart.MouseCoordinatesObservable);
            _state = _state with { Ui = ui };
            AddUi();
            return;
        }

        // A source that reads these arrays shows the new points the next time it is drawn.
        var source = points.Source;
        if (source is null)
        {
            source = new(points.X, points.Y);
            _state = _state with { Arrays = points with { Source = source } };
        }

        signalXy.PlotLine!.Data = source;
    }

    /// <summary>Removes the kept and drawn data of the series and redraws the chart.</summary>
    /// <param name="update">The update that asked for the clear. Its key names the Y axis.</param>
    private void ApplyClear(ReactivePlotUpdate update)
    {
        _retainedX.Clear();
        _retainedY.Clear();
        _shownPoints.Clear();

        ClearUi();
        RemoveSnapshotPlottable();

        AssignAxis(update.Key.Axis);
        RefreshSurface();
    }

    /// <summary>Removes the data from the current UI element, if there is one.</summary>
    private void ClearUi()
    {
        switch (_state.Ui)
        {
            case SignalXY_UI signalXy:
            {
                ClearSignalXy(signalXy);
                break;
            }

            case ScatterUI scatter:
            {
                scatter.InsertData([], []);
                break;
            }

            case SignalUI signal:
            {
                signal.ClearData();
                break;
            }

            case DataLoggerUI dataLogger:
            {
                dataLogger.PlotLine!.Data.Coordinates.Clear();
                break;
            }

            case StreamerUI streamer:
            {
                ClearStreamer(streamer);
                break;
            }
        }
    }

    /// <summary>Attaches the series to a Y axis and to the chart X axis. The first assignment also makes the Y axis visible.</summary>
    /// <param name="axis">The zero-based Y axis index. An index outside the Y axis list is ignored.</param>
    private void AssignAxis(int axis)
    {
        if (axis < 0 || axis >= _chart.YAxisList.Count)
        {
            return;
        }

        var verticalAxis = _chart.YAxisList[axis];
        if (!_state.AxisAssigned)
        {
            verticalAxis.IsVisible = true;
            _state = _state with { AxisAssigned = true };
        }

        if (_state.Ui is not null)
        {
            _state.Ui.ChartSettings.Marker!.Axes.YAxis = verticalAxis;
            _state.Ui.ChartSettings.MarkerText!.Axes.YAxis = verticalAxis;
            _state.Ui.ChartSettings.Crosshair!.Axes.YAxis = verticalAxis;
        }

        var plottable = _state.Ui?.GetPlottable() ?? _state.SnapshotPlottable;

        if (plottable is null)
        {
            return;
        }

        plottable.Axes.YAxis = verticalAxis;
        plottable.Axes.XAxis = _chart.XAxis1;
    }

    /// <summary>Removes the current snapshot drawing from the plot, if there is one.</summary>
    private void RemoveSnapshotPlottable()
    {
        if (_state.SnapshotPlottable is null)
        {
            return;
        }

        Surface.Plot.Remove(_state.SnapshotPlottable);
        _state = _state with { SnapshotPlottable = null };
    }

    /// <summary>Adds the UI element to the chart when the plot type created one.</summary>
    private void AddUiIfPresent()
    {
        if (_state.Ui is null)
        {
            return;
        }

        AddUi();
    }
}
