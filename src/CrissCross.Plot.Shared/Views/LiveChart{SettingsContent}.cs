// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !PLOT_MAUI
using System.Globalization;
#if PLOT_AVALONIA
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
#if REACTIVELIST_REACTIVE
using AppBarIcons = CrissCross.Reactive.Avalonia.UI.Controls.SymbolRegular;
#else
using AppBarIcons = CrissCross.Avalonia.UI.Controls.SymbolRegular;
#endif
#elif PLOT_WINUI
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
#if REACTIVELIST_REACTIVE
using AppBarIcons = CrissCross.Reactive.WinUI.UI.Controls.AppBarIcons;
#else
using AppBarIcons = CrissCross.WinUI.UI.Controls.AppBarIcons;
#endif
#else
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
#if REACTIVELIST_REACTIVE
using AppBarIcons = CrissCross.Reactive.WPF.UI.Controls.AppBarIcons;
#else
using AppBarIcons = CrissCross.WPF.UI.Controls.AppBarIcons;
#endif
#endif
using IYAxis = CrissCross.Plot.IYAxis;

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

/// <summary>The contents of the plot settings popup of the live chart control.</summary>
public partial class LiveChart
{
    /// <summary>The padding around the popup content, in device-independent pixels.</summary>
    private const double PopupPadding = 16;

    /// <summary>The width of the popup content, in device-independent pixels.</summary>
    private const double PopupWidth = 420;

    /// <summary>The height of the color swatch and color picker, in device-independent pixels.</summary>
    private const double ColorPickerHeight = 32;

    /// <summary>The smallest value allowed for the popup's maximum height, in device-independent pixels.</summary>
    private const double MinimumPopupHeight = 220;

    /// <summary>The part of the chart height kept free for the toolbar when sizing the popup.</summary>
    private const double PopupHeightInset = 100;

    /// <summary>The space between settings sections.</summary>
    private const double SectionSpacing = 10;

    /// <summary>The space around numeric inputs and beside action buttons.</summary>
    private const double InputSpacing = 6;

    /// <summary>The space below labels.</summary>
    private const double LabelSpacing = 2;

    /// <summary>The space below descriptions.</summary>
    private const double DescriptionSpacing = 4;

    /// <summary>The value of the red and green channels of the popup background color.</summary>
    private const byte PopupBackgroundRedGreen = 37;

    /// <summary>The value of the blue channel of the popup background color.</summary>
    private const byte PopupBackgroundBlue = 38;

    /// <summary>The label of the settings that show data coordinates at the pointer.</summary>
    private const string PointerValuesLabel = "Pointer values";

    /// <summary>The popup action buttons whose icons show the current state, each with the function that picks its icon.</summary>
    private readonly List<SettingsActionButton> _settingsActions = [];

    /// <summary>The values that change while the object is in use.</summary>
    private LiveChartState _state = new()
    {
        BatchWindowMilliseconds = ReactivePlotBindingOptions.Default.BatchWindowMilliseconds,
        MaximumBatchSize = ReactivePlotBindingOptions.Default.MaxBatchSize,
        OverflowStrategy = ReactivePlotBindingOptions.Default.OverflowStrategy,
        ErrorMode = ReactivePlotBindingOptions.Default.ErrorMode,
        First = true,
    };

    /// <summary>Gets all values of an enumeration to offer as choices in a setting.</summary>
    /// <typeparam name="T">The enumeration type.</typeparam>
    /// <returns>An array of the values that the enumeration defines.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static T[] GetSettingsChoices<T>()
        where T : struct, Enum =>
        Enum.GetValues<T>();

#if !PLOT_WINUI
    /// <summary>Gets the vertical axis chosen in the list that <c>CreateAxisPicker</c> makes.</summary>
    /// <param name="picker">The list.</param>
    /// <returns>The axis, or <see langword="null"/> when none is chosen.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static IYAxis? SelectedAxis(ComboBox picker) => picker.SelectedItem as IYAxis;

    /// <summary>Makes a list that chooses one of some values.</summary>
    /// <typeparam name="T">The type of the values.</typeparam>
    /// <param name="choices">The values.</param>
    /// <param name="selected">The value chosen at first.</param>
    /// <returns>The list.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static ComboBox CreateChoicePicker<T>(T[] choices, T selected)
        where T : struct, Enum =>
        new() { ItemsSource = choices, SelectedItem = selected };

    /// <summary>Gets the value chosen in a list that <see cref="CreateChoicePicker{T}"/> made.</summary>
    /// <typeparam name="T">The type of the values.</typeparam>
    /// <param name="picker">The list.</param>
    /// <returns>The value.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static T SelectedChoice<T>(ComboBox picker)
        where T : struct, Enum =>
        (T)picker.SelectedItem!;
#endif

    /// <summary>Adds the appearance, streaming and point limit editors that the series' plot type supports.</summary>
    /// <param name="series">The panel that holds the editors for this series.</param>
    /// <param name="settings">The settings of the reactive data series.</param>
    private static void AddReactiveAppearanceEditors(Panel series, ReactivePlotSeriesSettings settings)
    {
        AddBoundEditor(series, "Series name", "The label shown in the series selector and plot legend; the feed identity remains stable.", settings, nameof(ReactivePlotSeriesSettings.SeriesLabel));
        AddBoundColorPicker(series, settings);
        if (settings.PlotType != PlotType.Bar)
        {
            AddBoundEditor(series, "Line width", "Stroke thickness in pixels. Zero hides connecting lines.", settings, nameof(ReactivePlotSeriesSettings.LineWidth));
        }

        if (settings.PlotType == PlotType.Streamer)
        {
            AddBoundChoice(
                series,
                "Streaming display",
                "Scroll the sample window left or right, or overwrite a fixed window with a sweep moving left or right.",
                settings,
                nameof(ReactivePlotSeriesSettings.StreamerViewMode),
                GetSettingsChoices<StreamerViewMode>());
            AddBoundEditor(series, "Sample interval", "Positive numeric X-axis distance between streamed samples.", settings, nameof(ReactivePlotSeriesSettings.SamplePeriod));
        }

        if (settings.PlotType != PlotType.Bar)
        {
            AddBoundEditor(series, "Marker size", "Size of point symbols in pixels. Zero hides point symbols.", settings, nameof(ReactivePlotSeriesSettings.MarkerSize));
            AddBoundChoice(
                series,
                "Line and points",
                "Connect samples, show individual points, combine both, or hide both.",
                settings,
                nameof(ReactivePlotSeriesSettings.LineMode),
                GetSettingsChoices<PlotLineMode>());
        }

        if (settings.PlotType == PlotType.Area)
        {
            AddBoundChoice(
                series,
                "Baseline mode",
                "Fill the area down to zero or a custom Y reference, or turn off the fill.",
                settings,
                nameof(ReactivePlotSeriesSettings.BaselineMode),
                GetSettingsChoices<PlotBaselineMode>());
            AddBoundEditor(series, "Custom baseline", "The reference Y value used when the baseline mode is Custom.", settings, nameof(ReactivePlotSeriesSettings.Baseline));
        }

        AddBoundEditor(
            series,
            "Retained points",
            "Maximum retained samples. Empty uses source retention. Resizing a streamer clears its sample buffer.",
            settings,
            nameof(ReactivePlotSeriesSettings.MaxPoints));
    }

    /// <summary>Refreshes stateful action icons without rebuilding the popup.</summary>
    private void UpdateSettingsActionIcons()
    {
        foreach (var (button, icon) in _settingsActions)
        {
            button.Icon = icon();
        }
    }

    /// <summary>Adds a collapsible group of editors for each reactive data series, then for each other series.</summary>
    /// <param name="panel">The panel that receives the groups.</param>
    private void AddSeriesEditors(Panel panel)
    {
        foreach (var settings in ViewModel!.SeriesSettings)
        {
            var series = new StackPanel();
            AddDescription(series, settings.PlotType.ToString(), "Appearance and retention settings apply to this feed and persist as new data arrives.");
            AddBoundToggle(series, "Visible", "Display this series. Hiding it does not pause incoming data.", settings, nameof(ReactivePlotSeriesSettings.IsVisible));
            AddBoundToggle(
                series,
                "Pause feed",
                "Freeze this series until resumed. Snapshot feeds may then display their retained history.",
                settings,
                nameof(ReactivePlotSeriesSettings.IsPaused));
            if (settings.PlotType is PlotType.Signal or PlotType.SignalXY)
            {
                AddBoundToggle(
                    series,
                    PointerValuesLabel,
                    "Show the nearest sample and its coordinates as the pointer moves.",
                    settings,
                    nameof(ReactivePlotSeriesSettings.IsCrossHairVisible));
            }

            AddBoundToggle(series, "Include in plot legend", "Include the series name in the legend drawn inside the plot.", settings, nameof(ReactivePlotSeriesSettings.ShowInLegend));
            AddReactiveAppearanceEditors(series, settings);
            Append(panel, new Expander { Header = settings.SeriesName, Content = series, Margin = new(0, SectionSpacing, 0, 0) });
        }

        AddLegacySeriesEditors(panel);
    }

    /// <summary>Checks whether a series name belongs to a reactive series, which has its own editors.</summary>
    /// <param name="name">The series name to compare with each reactive series label.</param>
    /// <returns><see langword="true"/> if a reactive series has that label; otherwise, <see langword="false"/>.</returns>
    private bool IsReactiveSeries(string? name)
    {
        foreach (var settings in ViewModel!.SeriesSettings)
        {
            if (settings.SeriesLabel == name)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Adds editors for legacy series, which are plot series that have no reactive series settings.</summary>
    /// <param name="panel">The panel that receives the editors.</param>
    private void AddLegacySeriesEditors(Panel panel)
    {
        foreach (var line in ViewModel!.PlotLinesCollectionUI)
        {
            var series = new StackPanel();
            var settings = line.ChartSettings;
            if (IsReactiveSeries(settings.ItemName))
            {
                continue;
            }

            AddBoundToggle(series, "Visible", "Display or hide the series while continuing to receive its data.", settings, nameof(ChartObjects.IsChecked));
            if (line is not SignalXY_UI)
            {
                AddBoundToggle(series, "Pause feed", "Stop accepting new samples until resumed; skipped samples are not replayed.", settings, nameof(ChartObjects.IsPaused));
            }

            if (line is SignalUI or SignalXY_UI)
            {
                AddBoundToggle(series, PointerValuesLabel, "Show nearest-point marker, crosshair, and coordinates for this series.", settings, nameof(ChartObjects.IsCrossHairVisible));
            }

            AddBoundEditor(series, "Series name", "The name shown in the series selector.", settings, nameof(ChartObjects.ItemName));
            AddBoundColorPicker(series, settings);
            AddBoundEditor(series, "Line width", "Thickness of connecting lines in pixels.", settings, nameof(ChartObjects.LineWidth));
            Append(panel, new Expander { Header = settings.ItemName, Content = series, Margin = new(0, SectionSpacing, 0, 0) });
        }
    }

    /// <summary>Adds the plot action buttons, such as following data, fitting axes, appearance and annotations.</summary>
    /// <param name="panel">The panel that receives the buttons.</param>
    private void AddPlotActions(Panel panel)
    {
        AddAction(
            panel,
            "Follow / explore data",
            "Toggle mouse pan and zoom. Following data continuously fits the axes to incoming samples.",
            () => SetFollowing(!_state.Locked),
            FollowIcon);
        AddAction(
            panel,
            PointerValuesLabel,
            "Toggle nearest-point markers and coordinates for signal feeds.",
            ExecuteMarkerOnOff,
            PointerValuesIcon);
        AddAction(
            panel,
            "Fit axes now",
            "Fit all axes to visible data once, preserving the current follow or exploration mode.",
            () =>
        {
            SettingsPlot.Plot.Axes.AutoScale();
            SettingsPlot.Refresh();
        },
            FitIcon);
        AddAppearanceActions(panel);
        AddAnnotationActions(panel);
    }

    /// <summary>Adds buttons for the theme, plot legend, grid lines, series selector and Y-axis visibility.</summary>
    /// <param name="panel">The panel that receives the buttons.</param>
    private void AddAppearanceActions(Panel panel)
    {
        AddAction(
            panel,
            "Light / dark plot",
            "Switch plot background, grid, axis, and legend colors between light and dark themes.",
            () => ViewModel!.ApplyTheme(ViewModel.CurrentTheme == ReactivePlotTheme.Dark ? ReactivePlotTheme.Light : ReactivePlotTheme.Dark),
            ThemeIcon);
        AddAction(
            panel,
            "Plot legend",
            "Show or hide the legend drawn inside the plot. Series can be excluded separately.",
            () =>
        {
            SettingsPlot.Plot.Legend.IsVisible = !SettingsPlot.Plot.Legend.IsVisible;
            SettingsPlot.Refresh();
        },
            LegendIcon);
        AddAction(
            panel,
            "Grid lines",
            "Show or hide the major horizontal and vertical grid lines behind the data.",
            () =>
        {
            var grid = SettingsPlot.Plot.Grid;
            var show = grid.XAxisStyle.MajorLineStyle.Width == 0;
            grid.XAxisStyle.MajorLineStyle.Width = show ? 1 : 0;
            grid.YAxisStyle.MajorLineStyle.Width = show ? 1 : 0;
            SettingsPlot.Refresh();
        },
            GridIcon);
        AddAction(
            panel,
            "Series selector",
            "Show or hide the external series selector without affecting the legend inside the plot.",
            () =>
        {
            var show = !IsSeriesSelectorShown;
            ShowSeriesSelector(show && LegendPosition == LegendPosition.Top, show && LegendPosition == LegendPosition.Right);
        },
            SeriesSelectorIcon);
        AddAction(
            panel,
            "Y-axis visibility",
            "Show or hide all configured vertical axes; data remains visible.",
            () =>
        {
            var show = !HasVisibleYAxis();
            foreach (var axis in ViewModel!.YAxisList)
            {
                axis.IsVisible = show;
            }

            SettingsPlot.Refresh();
        },
            YAxisIcon);
    }

    /// <summary>Adds buttons that add a crosshair and clear coordinate labels and crosshairs.</summary>
    /// <param name="panel">The panel that receives the buttons.</param>
    private void AddAnnotationActions(Panel panel)
    {
        AddAction(
            panel,
            "Add crosshair",
            "Add a crosshair that follows the pointer on the primary axes. Clear annotations removes added crosshairs.",
            () => ViewModel!.AddCrosshair(),
            AddCrosshairIcon);
        AddAction(
            panel,
            "Clear annotations",
            "Remove Ctrl+click coordinate labels and added pointer crosshairs without deleting feed data.",
            () =>
        {
            ViewModel!.ClearLabels();
            ViewModel.ClearAxisCrosshairs();
        },
            ClearIcon);
    }

    /// <summary>Checks whether any of the chart's configured Y axes is visible.</summary>
    /// <returns><see langword="true"/> if at least one Y axis is visible; otherwise, <see langword="false"/>.</returns>
    private bool HasVisibleYAxis()
    {
        foreach (var axis in ViewModel!.YAxisList)
        {
            if (axis.IsVisible)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Adds editors that affect the whole plot: title, series selector, point limit, axis ranges and feed delivery.</summary>
    /// <param name="panel">The panel that receives the editors.</param>
    private void AddPlotEditors(Panel panel)
    {
        AddBoundEditor(panel, "Title", "Text displayed above the chart. A single space hides the title.", this, nameof(TitleContent));
        AddBoundChoice(
            panel,
            "Series selector position",
            "Place the external feed visibility selector above or beside the chart. Left hides the current selector.",
            this,
            nameof(LegendPosition),
            GetSettingsChoices<LegendPosition>());
        AddBoundToggle(panel, "Limit displayed points", "Display the most recent samples instead of the full retained history.", this, nameof(UseFixedNumberOfPoints));
        AddBoundEditor(panel, "Displayed point count", "Number of recent samples shown when the point limit is enabled; must be positive.", this, nameof(NumberPointsPlotted));
        AddAxisEditors(panel);
        AddBindingEditors(panel);
    }

    /// <summary>Adds a collapsible group where the user sets a fixed X range and a fixed range for one Y axis.</summary>
    /// <param name="panel">The panel that receives the group.</param>
    private void AddAxisEditors(Panel panel)
    {
        var content = new StackPanel();
        AddDescription(content, "Manual axis ranges", "Apply a fixed range and enable exploration. Date/time X limits use OLE Automation day values, matching the plot coordinates.");
        var left = AddValueInput(content, "X minimum", ViewModel!.XAxis1.Min);
        var right = AddValueInput(content, "X maximum", ViewModel.XAxis1.Max);
        var axis = CreateAxisPicker(ViewModel.YAxisList);
        Append(content, axis);
        var bottom = AddValueInput(content, "Y minimum", 0);
        var top = AddValueInput(content, "Y maximum", 0);
        axis.SelectionChanged += (_, _) =>
        {
            if (SelectedAxis(axis) is not { } selected)
            {
                return;
            }

            bottom.Text = selected.Min.ToString(CultureInfo.CurrentCulture);
            top.Text = selected.Max.ToString(CultureInfo.CurrentCulture);
        };
        axis.SelectedIndex = 0;
        var error = new TextBlock { Foreground = Brushes.OrangeRed, TextWrapping = TextWrapping.Wrap };
        AddAction(
            content,
            "Apply fixed ranges",
            "Set the X range and selected Y-axis range. Automatic following stops until Follow data is selected.",
            () =>
        {
            var hasHorizontal = ChartInputValidation.TryParseRange(left.Text, right.Text, CultureInfo.CurrentCulture, out var horizontal);
            var hasVertical = ChartInputValidation.TryParseRange(bottom.Text, top.Text, CultureInfo.CurrentCulture, out var vertical);
            if (!hasHorizontal || !hasVertical || SelectedAxis(axis) is not { } selected)
            {
                error.Text = "Enter finite numbers with each minimum smaller than its maximum, and select a Y axis.";
                return;
            }

            error.Text = string.Empty;
            SetFollowing(false);
            SettingsPlot.Plot.Axes.SetLimitsX(horizontal.Min, horizontal.Max, ViewModel.XAxis1);
            SettingsPlot.Plot.Axes.SetLimitsY(vertical.Min, vertical.Max, selected);
            SettingsPlot.Refresh();
        },
            ApplyRangeIcon);
        Append(content, error);
        Append(panel, new Expander { Header = "Axis ranges", Content = content, Margin = new(0, SectionSpacing, 0, 0) });
    }

    /// <summary>Adds a group for batching, overflow and invalid update settings. It adds nothing when the chart has no reactive plot sources.</summary>
    /// <param name="panel">The panel that receives the group.</param>
    private void AddBindingEditors(Panel panel)
    {
        if (ReactivePlotSources is null)
        {
            return;
        }

        var content = new StackPanel();
        AddDescription(
            content,
            "Feed connection",
            $"State: {_state.ReactivePlotConnection?.CurrentState}. Applying reconnects feeds, clears history and resets series settings. Replay depends on the source.");
        AddDescription(
            content,
            "Batching",
            "Group updates for this many milliseconds, then dispatch them to the plot. Zero delivers updates immediately. The maximum batch size can deliver a batch before the time window ends.");
        var window = AddValueInput(content, "Batch window (milliseconds)", _state.BatchWindowMilliseconds);
        var count = AddValueInput(content, "Maximum batch size", _state.MaximumBatchSize);
        AddDescription(
            content,
            "Overflow policy",
            "DropOldest / KeepLatest retain recent data. DropNewest preserves older data. BlockSource behaves as DropOldest; it does not block producers.");
        var overflow = CreateChoicePicker(GetSettingsChoices<ReactivePlotOverflowStrategy>(), _state.OverflowStrategy);
        Append(content, overflow);
        AddDescription(
            content,
            "Invalid updates",
            "StopSeries stops a failed feed. ContinueWithRetry accepts further updates but cannot restart a terminated source. IgnoreInvalidUpdates skips invalid envelopes.");
        var errors = CreateChoicePicker(GetSettingsChoices<ReactivePlotErrorMode>(), _state.ErrorMode);
        Append(content, errors);
        var error = new TextBlock { Foreground = Brushes.OrangeRed, TextWrapping = TextWrapping.Wrap };
        AddAction(
            content,
            "Apply and reconnect feeds",
            "Reconnect using the selected delivery policies; clear history and reset per-series configuration.",
            () =>
        {
            if (!ChartInputValidation.TryParseBatch(window.Text, count.Text, CultureInfo.CurrentCulture, out var batch))
            {
                error.Text = "Use a nonnegative batch window no greater than 2147483647 milliseconds and a positive integer batch size.";
                return;
            }

            _state = _state with { BatchWindowMilliseconds = batch.Milliseconds, MaximumBatchSize = batch.Size };
            var nextOverflowStrategy = SelectedChoice<ReactivePlotOverflowStrategy>(overflow);
            _state = _state with { OverflowStrategy = nextOverflowStrategy };
            var nextErrorMode = SelectedChoice<ReactivePlotErrorMode>(errors);
            _state = _state with { ErrorMode = nextErrorMode };
            ChangeReactivePlotSources(ReactivePlotSources);
            _state.SettingsPopup!.IsOpen = false;
            OpenPlotSettings();
        },
            ReconnectIcon);
        Append(content, error);
        Append(panel, new Expander { Header = "Feed delivery and overflow", Content = content, Margin = new(0, SectionSpacing, 0, 0) });
    }

    /// <summary>The values that change while the object is in use.</summary>
    private readonly record struct LiveChartState
    {
        /// <summary>Gets the most recently created settings popup, which may be closed, or null before the first one.</summary>
        public Popup? SettingsPopup { get; init; }

        /// <summary>Gets the time, in milliseconds, over which incoming reactive updates are grouped into a batch. Zero is the default.</summary>
        public double BatchWindowMilliseconds { get; init; }

        /// <summary>Gets the maximum number of updates in one batch. The default is 1.</summary>
        public int MaximumBatchSize { get; init; }

        /// <summary>Gets the rule for choosing which data to keep when it exceeds its limit.</summary>
        public ReactivePlotOverflowStrategy OverflowStrategy { get; init; }

        /// <summary>Gets the rule for handling invalid reactive updates.</summary>
        public ReactivePlotErrorMode ErrorMode { get; init; }

        /// <summary>Gets the connection to the reactive plot sources, while there is one.</summary>
        public IReactivePlotConnection? ReactivePlotConnection { get; init; }

        /// <summary>Gets the subscription that shows and hides the crosshairs.</summary>
        public IDisposable? CrosshairDisposable { get; init; }

        /// <summary>Gets a value indicating whether the plot follows its data and ignores pan and zoom.</summary>
        public bool Locked { get; init; }

        /// <summary>Gets a value indicating whether the chart has yet to be set up.</summary>
        public bool First { get; init; }
    }
}
#endif
