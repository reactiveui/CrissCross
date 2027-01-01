// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using CrissCross.Plot;
using CrissCross.Plot.Plottables;
using Microsoft.Maui.Controls;
using ReactiveUI.Primitives.Concurrency;
#if REACTIVE_SHIM
using ReactiveUI.Primitives.Reactive.Concurrency;
#endif
using SkiaSharp.Views.Maui;

using Color = CrissCross.Plot.Color;
using Colors = CrissCross.Plot.Colors;
using Label = Microsoft.Maui.Controls.Label;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#else
namespace CrissCross.Maui.Plot;
#endif

/// <summary>Native MAUI live plotting with lifecycle-owned reactive sources and editable settings.</summary>
[System.Diagnostics.DebuggerDisplay("LiveChart: {ViewModel}")]
public sealed partial class LiveChart : ContentView, IDisposable
{
    /// <summary>The largest number of points or updates that a setting can ask for unless an app says otherwise.</summary>
    internal const int DefaultMaximumTypedCount = 1_000_000;

    /// <summary>The longest batch window that a setting can ask for unless an app says otherwise, which is one minute.</summary>
    internal const int DefaultMaximumTypedBatchWindowMilliseconds = 60_000;

    /// <summary>Native editor spacing.</summary>
    private const int EditorSpacing = 8;

    /// <summary>Native editor width.</summary>
    private const int EditorWidth = 300;

    /// <summary>Plot layout row.</summary>
    private const int PlotRow = 2;

    /// <summary>How each bindable input is applied. A source input owns subscriptions, and is applied again after a new attach.</summary>
    private static readonly Dictionary<string, BindableInput> Inputs = new(StringComparer.Ordinal)
    {
        [nameof(TitleContent)] = new(false, static chart => chart.UpdateTitle()),
        [nameof(LegendPosition)] = new(false, static chart => chart.UpdateLegend()),
        [nameof(NumberPointsPlotted)] = new(false, static chart => chart.ViewModel.NumberPointsPlotted = chart.NumberPointsPlotted),
        [nameof(UseFixedNumberOfPoints)] = new(false, static chart => chart.ViewModel.UseFixedNumberOfPoints = chart.UseFixedNumberOfPoints),
        [nameof(YAxisName)] = new(false, static chart => chart.UpdateAxes()),
        [nameof(ReactivePlotSources)] = new(true, static chart => chart.RefreshReactivePlotSources()),
        [nameof(SignalObservablesWithTimeStamp)] = new(true, static chart => chart.ChangeSignalObserver()),
        [nameof(DataLoggerObservablesWithPoints)] = new(true, static chart => chart.ChangeDataLoggerObserver()),
        [nameof(DataWithTimeStamp)] = new(true, static chart => chart.ChangeSignalData()),
        [nameof(SignalWithPoints)] = new(true, static chart => chart.ChangeSignalDataWithPoints()),
        [nameof(SignalsWithPoints)] = new(true, static chart => chart.ChangeSignalsDataWithPoints()),
        [nameof(SignalObservablesWithPoints)] = new(true, static chart => chart.ChangeSignalDataObserverWithPoints()),
        [nameof(ScatterObservablesWithTimeStamp)] = new(true, static chart => chart.ChangeScatterObserver()),
        [nameof(ScatterWithPoints)] = new(true, static chart => chart.ChangeScatterDataWithPoints()),
        [nameof(Observables)] = new(true, static chart => chart.BindLegacyValues()),
    };

    /// <summary>Stores the native title.</summary>
    private readonly Label _title = new();

    /// <summary>Stores the native settings editor.</summary>
    private readonly VerticalStackLayout _settings = new() { Spacing = EditorSpacing, Padding = 12 };

    /// <summary>Stores the reusable appearance editor.</summary>
    private readonly RightPropertiesView _rightProperties = new();

    /// <summary>Stores the editor scroll view.</summary>
    private readonly ScrollView _settingsScroll;

    /// <summary>The values that change while the object is in use.</summary>
    private LiveChartState _state = new() { NeedLock = true, NeedAutoScale = true, Batching = ReactivePlotBindingOptions.Default };

    /// <summary>Stores disposal state.</summary>
    private int _disposed;

    /// <summary>Initializes a new instance of the <see cref="LiveChart"/> class.</summary>
    public LiveChart()
    {
        var host = new Grid();
        ViewModel = new(host) { NumberPointsPlotted = NumberPointsPlotted };
        ControlMenu = ViewModel.ControlMenu;
        var toolbar = new HorizontalStackLayout { Spacing = EditorSpacing };
        var settingsButton = new Button { Text = "\u2699", AutomationId = "PlotSettings" };
        SemanticProperties.SetDescription(settingsButton, "Plot settings");
        ToolTipProperties.SetText(settingsButton, "Configure plot appearance, axes, interaction, and each attached data series.");
        settingsButton.Clicked += (sender, args) => OpenPlotSettings();
        toolbar.Add(settingsButton);
        AddButton(toolbar, "Lock", () =>
        {
            _state = _state with { NeedLock = !_state.NeedLock };
            ExecuteLockUnlock();
        });
        AddButton(toolbar, "Auto scale", () =>
        {
            _state = _state with { NeedAutoScale = !_state.NeedAutoScale };
            ExecuteManAutoScale();
        });
        AddButton(toolbar, "Pointer", () => SetPointerValues(!ViewModel.CrossHairEnabled));
        AddButton(toolbar, "Crosshair", ViewModel.AddCrosshair);
        AddButton(toolbar, "Label", () => _state = _state with { CoordinateMarkers = !_state.CoordinateMarkers });
        AddButton(toolbar, "Clear labels", ViewModel.ClearLabels);
        AddButton(toolbar, "Clear crosshairs", ViewModel.ClearAxisCrosshairs);
        _settingsScroll = new() { Content = _settings, IsVisible = false, WidthRequest = EditorWidth };
        var body = new Grid { ColumnDefinitions = { new(GridLength.Star), new(GridLength.Auto) } };
        body.Add(host);
        body.Add(_settingsScroll, 1);
        var layout = new Grid { RowDefinitions = { new(GridLength.Auto), new(GridLength.Auto), new(GridLength.Star) } };
        layout.Add(_title);
        layout.Add(new ScrollView { Content = toolbar, Orientation = ScrollOrientation.Horizontal }, 0, 1);
        layout.Add(body, 0, PlotRow);
        Content = layout;
        ViewModel.MauiPlot1vm!.Touch += PlotTouch;
        ViewModel.MauiPlot1vm.EnableTouchEvents = true;
        var tap = new TapGestureRecognizer();
        tap.Tapped += PlotTapped;
        ViewModel.MauiPlot1vm.GestureRecognizers.Add(tap);
        ViewModel.PropertyChanged += ModelChanged;
        ((INotifyCollectionChanged)ViewModel.SeriesSettings).CollectionChanged += SeriesChanged;
        Loaded += ChartLoaded;
        Unloaded += ChartUnloaded;
        ExecuteLockUnlock();
        ExecuteManAutoScale();
        ApplyTheme(ReactivePlotTheme.Dark);
    }

    /// <summary>Gets the owned chart view model.</summary>
    public LiveChartViewModel ViewModel
    {
        get;
    }

    /// <summary>Gets or sets whether the next legacy update is the first.</summary>
    public bool First
    {
        get;
        set;
    } = true;

    /// <summary>Gets the native series settings panel.</summary>
    public RightPropertiesView RightPropertiesPanel => _rightProperties;

    /// <summary>Gets the native chart title.</summary>
    public Label ChartTitleTextBlock => _title;

    /// <summary>Gets the active reactive connection.</summary>
    public IReactivePlotConnection? ReactivePlotConnection => _state.ReactivePlotConnection;

    /// <summary>Applies a plot and control theme.</summary>
    /// <param name="theme">The theme.</param>
    public void ApplyTheme(ReactivePlotTheme theme)
    {
        ArgumentExceptionHelper.ThrowIfNull(theme);
        ViewModel.ApplyTheme(theme);
        BackgroundColor = ToViewColor(theme.FigureBackground);
        _title.TextColor = ToViewColor(theme.LegendForeground);
        _settings.BackgroundColor = ToViewColor(theme.LegendBackground);
    }

    /// <summary>Reconnects the configured sources.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void BindReactivePlotSources() => RefreshReactivePlotSources();

    /// <summary>Shows the native chart and series editors.</summary>
    public void OpenPlotSettings()
    {
        _settingsScroll.IsVisible = !_settingsScroll.IsVisible;
        if (!_settingsScroll.IsVisible)
        {
            return;
        }

        RebuildSettings();
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
        {
            return;
        }

        Loaded -= ChartLoaded;
        Unloaded -= ChartUnloaded;
        ViewModel.MauiPlot1vm!.Touch -= PlotTouch;
        DisposeReactivePlotConnection();
        ViewModel.PropertyChanged -= ModelChanged;
        ((INotifyCollectionChanged)ViewModel.SeriesSettings).CollectionChanged -= SeriesChanged;
        _rightProperties.Dispose();
        ViewModel.Dispose();
        GC.SuppressFinalize(this);
    }

    /// <summary>Converts a position in device-independent units to canvas pixels.</summary>
    /// <param name="point">The position in the view.</param>
    /// <param name="width">The width of the view.</param>
    /// <param name="height">The height of the view.</param>
    /// <param name="canvas">The size of the canvas. A side that is not yet measured is not scaled.</param>
    /// <returns>The canvas pixel.</returns>
    internal static Pixel ToCanvasPixel(Point point, double width, double height, SkiaSharp.SKSize canvas)
    {
        var scaleX = width > 0 && canvas.Width > 0 ? canvas.Width / width : 1;
        var scaleY = height > 0 && canvas.Height > 0 ? canvas.Height / height : 1;
        return new(point.X * scaleX, point.Y * scaleY);
    }

    /// <summary>Turns a typed number into a count. Buffers of this size are made, so it has an upper limit.</summary>
    /// <param name="value">The typed number. It must be finite.</param>
    /// <param name="maximum">The largest count allowed. Less than 1 counts as 1.</param>
    /// <returns>A count from 1 to <paramref name="maximum"/>.</returns>
    internal static int ToCount(double value, int maximum) => (int)Math.Clamp(value, 1, Math.Max(1, maximum));

    /// <summary>Turns color text into a color for the controls around the plot.</summary>
    /// <param name="text">A color name or hexadecimal code.</param>
    /// <returns>The color, or gray when the text is not a color.</returns>
    internal static Microsoft.Maui.Graphics.Color ToViewColor(string text)
    {
        var color = ColorNames.Resolve(text);
        return Microsoft.Maui.Graphics.Color.FromRgba(color.R, color.G, color.B, color.A);
    }

    /// <summary>Adds a toolbar action.</summary>
    /// <param name="toolbar">The toolbar.</param>
    /// <param name="text">The caption.</param>
    /// <param name="action">The action.</param>
    private static void AddButton(HorizontalStackLayout toolbar, string text, Action action)
    {
        var button = new Button { Text = text };
        button.Clicked += (sender, args) => action();
        toolbar.Add(button);
    }

    /// <summary>Labels the tapped place while labelling is on.</summary>
    /// <param name="position">The tapped point within the plot, or null if the gesture gave none.</param>
    private void PlaceTapLabel(Point? position)
    {
        var plot = ViewModel.MauiPlot1vm!;
        if (!_state.CoordinateMarkers || position is not { } point)
        {
            return;
        }

        AddCoordinateMarker(ToCanvasPixel(point, plot.Width, plot.Height, plot.CanvasSize));
    }

    /// <summary>Marks a position on the chart, and labels it with its coordinates.</summary>
    /// <param name="pixel">The position.</param>
    private void AddCoordinateMarker(Pixel pixel)
    {
        var plot = ViewModel.MauiPlot1vm!.Plot;
        var verticalAxis = ViewModel.FirstYAxis;
        using (plot.EnterSync())
        {
            var position = plot.GetCoordinates(pixel, ViewModel.XAxis1, verticalAxis);
            var marker = plot.Add.Marker(position);
            var text = plot.Add.Text($"X: {GetPositionText(position.X)}\nY: {position.Y:F2}", position);
            marker.Axes.XAxis = ViewModel.XAxis1;
            marker.Axes.YAxis = verticalAxis;
            text.Axes.XAxis = ViewModel.XAxis1;
            text.Axes.YAxis = verticalAxis;
            ViewModel.LabelCollection.Add(new(marker, text));
        }

        ViewModel.MauiPlot1vm.Refresh();
    }

    /// <summary>Reconnects on native attachment.</summary>
    /// <param name="sender">The view.</param>
    /// <param name="args">The event.</param>
    private void ChartLoaded(object? sender, EventArgs args)
    {
        var isReattached = _state.Detached;
        _state = _state with { Detached = false };
        UpdateTitle();
        ViewModel.NumberPointsPlotted = NumberPointsPlotted;
        ViewModel.UseFixedNumberOfPoints = UseFixedNumberOfPoints;

        // The first load finds the chart as the inputs left it. Only a detached chart has lost its content.
        if (!isReattached)
        {
            return;
        }

        YAxisSetup();
        UpdateLegend();
        _state.RestoreSource?.Invoke();
    }

    /// <summary>Disconnects on native detachment.</summary>
    /// <param name="sender">The view.</param>
    /// <param name="args">The event.</param>
    private void ChartUnloaded(object? sender, EventArgs args)
    {
        _state = _state with { Detached = true };
        DisposeReactivePlotConnection();
        ViewModel.ClearContent();
    }

    /// <summary>Refreshes an open settings editor when series appear or disappear.</summary>
    /// <param name="sender">The series collection.</param>
    /// <param name="args">The collection event.</param>
    private void SeriesChanged(object? sender, NotifyCollectionChangedEventArgs args)
    {
        if (!_settingsScroll.IsVisible || _state.Detached || Volatile.Read(ref _disposed) != 0 || _state.SettingsRebuildPending)
        {
            return;
        }

        _state = _state with { SettingsRebuildPending = true };
        if (Dispatcher.Dispatch(() =>
        {
            _state = _state with { SettingsRebuildPending = false };
            RebuildSettings();
        }))
        {
            return;
        }

        _state = _state with { SettingsRebuildPending = false };
    }

    /// <summary>Rebuilds the current editor snapshot.</summary>
    private void RebuildSettings()
    {
        if (Volatile.Read(ref _disposed) != 0 || _state.Detached || !_settingsScroll.IsVisible)
        {
            return;
        }

        _settings.Children.Clear();
        AddTextEditor("Chart title", TitleContent, value => TitleContent = value);
        AddEnumEditor("Legend", LegendPosition, value => LegendPosition = value);
        AddToggle("Fixed point window", UseFixedNumberOfPoints, value => UseFixedNumberOfPoints = value);
        AddNumberEditor("Displayed points", NumberPointsPlotted, value => NumberPointsPlotted = ToCount(value, MaximumTypedCount));
        AddNumberEditor("Batch window (ms)", _state.Batching.BatchWindowMilliseconds, value =>
        {
            var nextBatchWindowMilliseconds = Math.Clamp(value, 0, Math.Max(0, MaximumTypedBatchWindowMilliseconds));
            TimeSpan? nextBatchWindow = nextBatchWindowMilliseconds > 0 ? TimeSpan.FromMilliseconds(nextBatchWindowMilliseconds) : null;
            _state = _state with { Batching = _state.Batching with { BatchWindow = nextBatchWindow } };
            RefreshReactivePlotSources();
        });
        AddNumberEditor("Maximum batch", _state.Batching.MaxBatchSize, value =>
        {
            var nextMaximumBatchSize = ToCount(value, MaximumTypedCount);
            _state = _state with { Batching = _state.Batching with { MaxBatchSize = nextMaximumBatchSize } };
            RefreshReactivePlotSources();
        });
        AddEnumEditor("Overflow", _state.Batching.OverflowStrategy, value =>
        {
            _state = _state with { Batching = _state.Batching with { OverflowStrategy = value } };
            RefreshReactivePlotSources();
        });
        AddEnumEditor("Errors", _state.Batching.ErrorMode, value =>
        {
            _state = _state with { Batching = _state.Batching with { ErrorMode = value } };
            RefreshReactivePlotSources();
        });
        AddSeriesEditors();
        AddLegacyEditors();
        _settings.Add(_rightProperties);
    }

    /// <summary>Adds retained series editors.</summary>
    private void AddSeriesEditors()
    {
        foreach (var series in ViewModel.SeriesSettings)
        {
            _settings.Add(new Label { Text = $"{series.SeriesLabel} ({series.PlotType})", FontAttributes = FontAttributes.Bold });
            AddTextEditor("Name", series.SeriesLabel, value => series.SeriesLabel = value);
            AddTextEditor("Color", series.Color, value =>
            {
                if (!ColorNames.IsColor(value))
                {
                    return;
                }

                series.Color = value;
            });
            AddToggle("Visible", series.IsVisible, value => series.IsVisible = value);
            AddToggle("Paused", series.IsPaused, value => series.IsPaused = value);
            AddToggle("Pointer values", series.IsCrossHairVisible, value => series.IsCrossHairVisible = value);
            AddToggle("Show in legend", series.ShowInLegend, value => series.ShowInLegend = value);
            AddNumberEditor("Line width", series.LineWidth, value => series.LineWidth = Math.Clamp(value, 0, float.MaxValue));
            AddNumberEditor("Marker size", series.MarkerSize, value => series.MarkerSize = Math.Clamp(value, 0, float.MaxValue));
            AddNumberEditor("Point limit (0 = unlimited)", series.MaxPoints ?? 0, value => series.MaxPoints = value >= 1 ? ToCount(value, MaximumTypedCount) : null);
            AddNumberEditor("Sample period", series.SamplePeriod, value => series.SamplePeriod = Math.Max(double.Epsilon, value));
            AddEnumEditor("Line mode", series.LineMode, value => series.LineMode = value);
            AddEnumEditor("Baseline mode", series.BaselineMode, value => series.BaselineMode = value);
            AddNumberEditor("Baseline", series.Baseline, value => series.Baseline = value);
            AddEnumEditor("Streamer view", series.StreamerViewMode, value => series.StreamerViewMode = value);
        }
    }

    /// <summary>Adds legacy item editors.</summary>
    private void AddLegacyEditors()
    {
        foreach (var item in ViewModel.ChartObjectsCollection)
        {
            var select = new Button { Text = $"Edit {item.ItemName}" };
            select.Clicked += (sender, args) => ViewModel.SelectedSetting = item;
            _settings.Add(select);
            _settings.Add(new Label { Text = item.ItemName ?? string.Empty, FontAttributes = FontAttributes.Bold });
            AddTextEditor("Name", item.ItemName ?? string.Empty, value => item.ItemName = value);
            AddTextEditor("Color", item.Color ?? "#377eb8", value =>
            {
                if (!ColorNames.IsColor(value))
                {
                    return;
                }

                item.Color = value;
            });
            AddToggle("Visible", item.IsChecked, value => item.IsChecked = value);
            AddToggle("Paused", item.IsPaused, value => item.IsPaused = value);
            AddToggle("Pointer values", item.IsCrossHairVisible, value => item.IsCrossHairVisible = value);
            AddNumberEditor("Line width", item.LineWidth, value => item.LineWidth = Math.Clamp(value, 0, float.MaxValue));
        }
    }

    /// <summary>Adds an editable string.</summary>
    /// <param name="label">The caption.</param>
    /// <param name="value">The value.</param>
    /// <param name="set">The setter.</param>
    private void AddTextEditor(string label, string value, Action<string> set)
    {
        _settings.Add(new Label { Text = label });
        var entry = new Entry { Text = value };
        entry.TextChanged += (sender, args) => set(args.NewTextValue);
        _settings.Add(entry);
    }

    /// <summary>Adds an editable number.</summary>
    /// <param name="label">The caption.</param>
    /// <param name="value">The value.</param>
    /// <param name="set">The setter.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void AddNumberEditor(string label, double value, Action<double> set) =>
        AddTextEditor(label, value.ToString(System.Globalization.CultureInfo.CurrentCulture), text =>
        {
            if (!ChartInputValidation.TryParseFinite(text, System.Globalization.CultureInfo.CurrentCulture, out var parsed))
            {
                return;
            }

            set(parsed);
        });

    /// <summary>Adds an editable boolean.</summary>
    /// <param name="label">The caption.</param>
    /// <param name="value">The value.</param>
    /// <param name="set">The setter.</param>
    private void AddToggle(string label, bool value, Action<bool> set)
    {
        var toggle = new CheckBox { IsChecked = value };
        SemanticProperties.SetDescription(toggle, label);
        toggle.CheckedChanged += (sender, args) => set(args.Value);
        var row = new HorizontalStackLayout { new Label { Text = label, VerticalOptions = LayoutOptions.Center } };
        row.Add(toggle);
        _settings.Add(row);
    }

    /// <summary>Adds an enum selector.</summary>
    /// <typeparam name="T">The enum.</typeparam>
    /// <param name="label">The caption.</param>
    /// <param name="value">The value.</param>
    /// <param name="set">The setter.</param>
    private void AddEnumEditor<T>(string label, T value, Action<T> set)
        where T : struct, Enum
    {
        var values = Enum.GetValues<T>();
        var picker = new Picker { Title = label, ItemsSource = values, SelectedItem = value };
        picker.SelectedIndexChanged += (sender, args) =>
        {
            if (picker.SelectedItem is not T selected)
            {
                return;
            }

            set(selected);
        };
        _settings.Add(picker);
    }

    /// <summary>Applies a changed bindable input.</summary>
    /// <param name="property">The input name.</param>
    private void InputChanged(string property)
    {
        // Some inputs are only read when they are needed, so a change to them does nothing.
        if (!Inputs.TryGetValue(property, out var input))
        {
            return;
        }

        if (input.IsSource)
        {
            DisposeReactivePlotConnection();
            _state = _state with { RestoreSource = () => input.Apply(this) };
        }

        if (_state.Detached || Volatile.Read(ref _disposed) != 0)
        {
            return;
        }

        input.Apply(this);
    }

    /// <summary>Applies title text.</summary>
    private void UpdateTitle()
    {
        _title.Text = TitleContent;
        ViewModel.Title = TitleContent;
    }

    /// <summary>Rebuilds source axes.</summary>
    private void UpdateAxes()
    {
        YAxisSetup();
        RefreshReactivePlotSources();
    }

    /// <summary>Adapts scalar legacy sources.</summary>
    private void BindLegacyValues()
    {
        if (Observables is null)
        {
            return;
        }

        List<IReactivePlotSource> sources = [];
        foreach (var source in Observables)
        {
            sources.Add(ReactivePlotSource.FromDataLoggerPoints(
                source.Select(static value => new CappedSeriesValues(value.Name, [value.Value], 0, DefaultPointsPlotted))));
        }

        ReactivePlotSources = sources;
    }

    /// <summary>Applies axis metadata.</summary>
    private void YAxisSetup()
    {
        if (!YAxisName.IsComplete)
        {
            return;
        }

        ViewModel.YAxesSetup(YAxisName);
    }

    /// <summary>Reconnects current sources.</summary>
    private void RefreshReactivePlotSources()
    {
        if (Volatile.Read(ref _disposed) != 0 || _state.Detached || ReactivePlotSources is null)
        {
            return;
        }

        ChangeReactivePlotSources(ReactivePlotSources);
        UpdateLegend();
    }

    /// <summary>Configures source X semantics.</summary>
    /// <param name="sources">The sources.</param>
    private void ConfigureReactivePlotXAxis(IEnumerable<IReactivePlotSource> sources)
    {
        var isDateTime = false;
        foreach (var source in sources)
        {
            isDateTime |= source.XAxisKind is PlotXAxisKind.OADate or PlotXAxisKind.Ticks;
        }

        if (isDateTime)
        {
            ViewModel.CreateAxisWithTimeStamp();
        }
        else
        {
            ViewModel.CreateAxisWithPoints();
        }
    }

    /// <summary>Applies legend positioning.</summary>
    private void UpdateLegend()
    {
        _ = ViewModel.MauiPlot1vm!.Plot.ShowLegend(LegendPosition == LegendPosition.Right ? Alignment.UpperRight : Alignment.UpperLeft);
        ViewModel.MauiPlot1vm.Refresh();
    }

    /// <summary>Applies navigation lock.</summary>
    private void ExecuteLockUnlock()
    {
        ViewModel.MauiPlot1vm!.UserInputProcessor.IsEnabled = !_state.NeedLock;
        ViewModel.MauiPlot1vm.Plot.Axes.ContinuouslyAutoscale = _state.NeedLock;
    }

    /// <summary>Applies automatic/manual scale.</summary>
    private void ExecuteManAutoScale()
    {
        // The X axis is read on each draw, because a change of data can replace it.
        ViewModel.MauiPlot1vm!.Plot.Axes.ContinuousAutoscaleAction = _state.NeedAutoScale
            ? LiveChartViewModel.AutoScaleAll()
            : render => render.Plot.Axes.AutoScaleX(ViewModel.XAxis1);
        if (!_state.NeedAutoScale)
        {
            ViewModel.ManualScaleY();
        }

        ViewModel.MauiPlot1vm.Refresh();
    }

    /// <summary>Applies pointer values.</summary>
    /// <param name="enabled">Whether values are enabled.</param>
    private void SetPointerValues(bool enabled)
    {
        ViewModel.CrossHairEnabled = enabled;
        foreach (var series in ViewModel.SeriesSettings)
        {
            series.IsCrossHairVisible = enabled;
        }

        ApplyCrosshairVisibility(enabled);
        ViewModel.MauiPlot1vm!.Refresh();
    }

    /// <summary>Drags native axis markers and publishes touch coordinates.</summary>
    /// <param name="sender">The plot.</param>
    /// <param name="args">The touch.</param>
    private void PlotTouch(object? sender, SKTouchEventArgs args)
    {
        var pixel = new Pixel(args.Location.X, args.Location.Y);
        var coordinate = ViewModel.MauiPlot1vm!.Plot.GetCoordinates(pixel, ViewModel.XAxis1, ViewModel.FirstYAxis);
        if (args.ActionType == SKTouchAction.Pressed)
        {
            var nextDragged = ViewModel.GetLineUnderMouse(pixel.X, pixel.Y);
            _state = _state with { Dragged = nextDragged };
            if (_state.Dragged is not null)
            {
                ViewModel.MauiPlot1vm.UserInputProcessor.Disable();
            }
        }

        if (args.ActionType is SKTouchAction.Released or SKTouchAction.Cancelled)
        {
            _state = _state with { Dragged = null };
            ExecuteLockUnlock();
        }

        if (_state.Dragged is null)
        {
            return;
        }

        using (ViewModel.MauiPlot1vm.Plot.EnterSync())
        {
            if (_state.Dragged is VerticalLine vertical)
            {
                vertical.Position = coordinate.X;
                vertical.Text = GetPositionText(coordinate.X);
            }

            if (_state.Dragged is HorizontalLine horizontal)
            {
                horizontal.Position = coordinate.Y;
                horizontal.Text = $"{coordinate.Y:F2}";
            }
        }

        args.Handled = true;
        ViewModel.MauiPlot1vm.Refresh();
    }

    /// <summary>Gets the text for a horizontal position.</summary>
    /// <param name="position">The position.</param>
    /// <returns>A time when the chart shows dates, or a number.</returns>
    private string GetPositionText(double position) => ViewModel.IsXAxisDateTime ? AxisDates.ToText(position, "T") : $"{position:F2}";

    /// <summary>Places coordinate labels using a native tap gesture.</summary>
    /// <param name="sender">The gesture.</param>
    /// <param name="args">The tap.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void PlotTapped(object? sender, TappedEventArgs args) => PlaceTapLabel(args.GetPosition(ViewModel.MauiPlot1vm!));

    /// <summary>Synchronizes the reusable selected-item editor.</summary>
    /// <param name="sender">The chart model.</param>
    /// <param name="args">The property event.</param>
    private void ModelChanged(object? sender, PropertyChangedEventArgs args)
    {
        if (args.PropertyName != nameof(LiveChartViewModel.SelectedSetting)
            || ViewModel.SelectedSetting is not { } item
            || _rightProperties.ViewModel is not { } editor)
        {
            return;
        }

        editor.SelectedSetting = item;
        editor.ItemName = item.ItemName;
        editor.LineWidth = item.LineWidth;
        editor.LineColor = item.Color;
        editor.ItemVisibility = item.Visibility;
    }

    /// <summary>The values that change while the object is in use.</summary>
    private readonly record struct LiveChartState
    {
        /// <summary>Gets owns active sources.</summary>
        public IReactivePlotConnection? ReactivePlotConnection { get; init; }

        /// <summary>Gets owns legacy crosshair observations.</summary>
        public IDisposable? CrosshairDisposable { get; init; }

        /// <summary>Gets stores the draggable axis line.</summary>
        public IAxisLine? Dragged { get; init; }

        /// <summary>Gets stores whether the chart is locked.</summary>
        public bool NeedLock { get; init; }

        /// <summary>Gets stores whether automatic scaling is active.</summary>
        public bool NeedAutoScale { get; init; }

        /// <summary>Gets the options whose batch window, batch size, overflow policy and error policy the settings panel edits.</summary>
        public ReactivePlotBindingOptions Batching { get; init; }

        /// <summary>Gets tracks native detachment.</summary>
        public bool Detached { get; init; }

        /// <summary>Gets shows the latest source again after the chart is attached again.</summary>
        public Action? RestoreSource { get; init; }

        /// <summary>Gets enables tap-created coordinate markers.</summary>
        public bool CoordinateMarkers { get; init; }

        /// <summary>Gets coalesces queued settings rebuilds during source replacement.</summary>
        public bool SettingsRebuildPending { get; init; }
    }
}
