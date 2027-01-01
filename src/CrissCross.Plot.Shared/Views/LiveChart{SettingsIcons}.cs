// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !PLOT_MAUI && !PLOT_AVALONIA
#if PLOT_WINUI
using Microsoft.UI.Xaml;
#else
using System.Windows;
#endif
#if PLOT_WINUI && REACTIVELIST_REACTIVE
using AppBarIcons = CrissCross.Reactive.WinUI.UI.Controls.AppBarIcons;
#elif PLOT_WINUI
using AppBarIcons = CrissCross.WinUI.UI.Controls.AppBarIcons;
#elif REACTIVELIST_REACTIVE
using AppBarIcons = CrissCross.Reactive.WPF.UI.Controls.AppBarIcons;
#else
using AppBarIcons = CrissCross.WPF.UI.Controls.AppBarIcons;
#endif

#if PLOT_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.Plot;
#elif PLOT_WINUI
namespace CrissCross.WinUI.Plot;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <content>The icons of the plot settings, and the series selectors that the settings show and hide. WPF and WinUI
/// share them, because both draw the same icon font.</content>
public partial class LiveChart
{
    /// <summary>Gets the icon of the button that fits the axes.</summary>
    private static Func<AppBarIcons>? FitIcon => null;

    /// <summary>Gets the icon of the button that adds a crosshair.</summary>
    private static Func<AppBarIcons>? AddCrosshairIcon => null;

    /// <summary>Gets the icon of the button that clears the annotations.</summary>
    private static Func<AppBarIcons>? ClearIcon => null;

    /// <summary>Gets the icon of the button that applies the fixed ranges.</summary>
    private static Func<AppBarIcons>? ApplyRangeIcon => null;

    /// <summary>Gets the icon of the button that reconnects the feeds.</summary>
    private static Func<AppBarIcons>? ReconnectIcon => null;

    /// <summary>Gets a value indicating whether the series selector outside the plot is shown.</summary>
    private bool IsSeriesSelectorShown => TopLegendViewer.Visibility == Visibility.Visible || RightLegendViewer.Visibility == Visibility.Visible;

    /// <summary>Chooses the icon of a settings action.</summary>
    /// <param name="label">The label of the action.</param>
    /// <returns>The icon, or the reconnect icon for any other label.</returns>
    internal static AppBarIcons ActionIcon(string label) =>
        label switch
        {
            "Follow / explore data" => AppBarIcons.Md_lock_open,
            PointerValuesLabel => AppBarIcons.Md_crosshairs,
            "Fit axes now" => AppBarIcons.Md_fit_to_screen,
            "Light / dark plot" => AppBarIcons.Md_palette,
            "Plot legend" or "Series selector" => AppBarIcons.Md_format_list_bulleted,
            "Grid lines" => AppBarIcons.Md_grid,
            "Y-axis visibility" => AppBarIcons.Md_axis_y_arrow,
            "Clear annotations" => AppBarIcons.Md_broom,
            "Add crosshair" => AppBarIcons.Md_plus,
            "Apply fixed ranges" => AppBarIcons.Md_axis,
            _ => AppBarIcons.Md_autorenew,
        };

    /// <summary>Shows or hides each of the two series selectors.</summary>
    /// <param name="top">Whether the selector above the plot is shown.</param>
    /// <param name="right">Whether the selector beside the plot is shown.</param>
    private void ShowSeriesSelector(bool top, bool right)
    {
        TopLegendViewer.Visibility = top ? Visibility.Visible : Visibility.Collapsed;
        RightLegendViewer.Visibility = right ? Visibility.Visible : Visibility.Collapsed;
    }

    /// <summary>Chooses the icon of the follow or explore button.</summary>
    /// <returns>The icon for the current state.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private AppBarIcons FollowIcon() => _state.Locked ? AppBarIcons.Md_lock : AppBarIcons.Md_lock_open;

    /// <summary>Chooses the icon of the pointer values button.</summary>
    /// <returns>The icon for the current state.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private AppBarIcons PointerValuesIcon() => ViewModel!.CrossHairEnabled ? AppBarIcons.Md_crosshairs : AppBarIcons.Md_crosshairs_off;

    /// <summary>Chooses the icon of the theme button.</summary>
    /// <returns>The icon for the current state.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private AppBarIcons ThemeIcon() => ViewModel!.CurrentTheme == ReactivePlotTheme.Dark ? AppBarIcons.Md_weather_night : AppBarIcons.Md_white_balance_sunny;

    /// <summary>Chooses the icon of the plot legend button.</summary>
    /// <returns>The icon for the current state.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private AppBarIcons LegendIcon() => SettingsPlot.Plot.Legend.IsVisible ? AppBarIcons.Md_format_list_bulleted : AppBarIcons.Md_eye_off;

    /// <summary>Chooses the icon of the grid lines button.</summary>
    /// <returns>The icon for the current state.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private AppBarIcons GridIcon() => SettingsPlot.Plot.Grid.XAxisStyle.MajorLineStyle.Width > 0 ? AppBarIcons.Md_grid : AppBarIcons.Md_grid_off;

    /// <summary>Chooses the icon of the series selector button.</summary>
    /// <returns>The icon for the current state.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private AppBarIcons SeriesSelectorIcon() => IsSeriesSelectorShown ? AppBarIcons.Md_eye : AppBarIcons.Md_eye_off;

    /// <summary>Chooses the icon of the Y-axis visibility button.</summary>
    /// <returns>The icon for the current state.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private AppBarIcons YAxisIcon() => HasVisibleYAxis() ? AppBarIcons.Md_axis_y_arrow : AppBarIcons.Md_eye_off;
}
#endif
