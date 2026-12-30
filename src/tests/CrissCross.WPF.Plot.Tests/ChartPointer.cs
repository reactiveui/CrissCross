// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using CrissCross.Plot;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Uses a live chart as a person does: through its events and its settings popup.</summary>
/// <remarks>A test cannot move the pointer, so it moves the plot under the pointer instead.</remarks>
internal static class ChartPointer
{
    /// <summary>The width and height of the unseen window, in pixels.</summary>
    private const int HostSide = 100;

    /// <summary>Gives a chart that has no window one that is never shown, without which a popup of it is not made.</summary>
    /// <param name="chart">The chart.</param>
    /// <returns>The window source to dispose, or null if the chart is already in a window.</returns>
    internal static HwndSource? HostUnseen(LiveChart chart) =>
        PresentationSource.FromVisual(chart) is null
            ? new HwndSource(new HwndSourceParameters(nameof(ChartPointer)) { WindowStyle = 0, Width = HostSide, Height = HostSide }) { RootVisual = chart }
            : null;

    /// <summary>Finds the open settings popup of a chart.</summary>
    /// <param name="chart">The chart.</param>
    /// <returns>The popup, or null if none is open.</returns>
    internal static Popup? FindSettingsPopup(LiveChart chart)
    {
        foreach (PresentationSource source in PresentationSource.CurrentSources)
        {
            if (source.CheckAccess()
                && source.RootVisual is FrameworkElement { Parent: Popup { IsOpen: true } popup }
                && ReferenceEquals(popup.PlacementTarget, chart.PlotSettings))
            {
                return popup;
            }
        }

        return null;
    }

    /// <summary>Switches a chart between following its data and being explored, with the action of its settings.</summary>
    /// <param name="chart">The chart, whose settings popup is closed.</param>
    /// <exception cref="InvalidOperationException">The settings did not open, or have no such action.</exception>
    internal static void ToggleLock(LiveChart chart)
    {
        using var host = HostUnseen(chart);
        Click(chart.PlotSettings);
        var popup = FindSettingsPopup(chart) ?? throw new InvalidOperationException("The plot settings popup is not open.");
        var action = FindAction(popup.Child, "Follow / explore data") ?? throw new InvalidOperationException("The plot settings have no lock action.");
        Click(action);
        popup.IsOpen = false;
    }

    /// <summary>Gets the pixel of the plot that the pointer is over.</summary>
    /// <param name="chart">The chart.</param>
    /// <returns>The pixel.</returns>
    internal static Pixel MousePixel(LiveChart chart)
    {
        var position = Mouse.GetPosition(chart.MainChartGrid);
        var dpi = VisualTreeHelper.GetDpi(chart.MainChartGrid);
        return new(position.X * dpi.DpiScaleX, position.Y * dpi.DpiScaleY);
    }

    /// <summary>Shifts the axes of a drawn chart so that a place is under the pointer.</summary>
    /// <param name="chart">The chart.</param>
    /// <param name="place">The place.</param>
    internal static void PutUnderPointer(LiveChart chart, Coordinates place)
    {
        var model = chart.ViewModel!;
        var plot = model.WpfPlot1vm!.Plot;
        var across = model.XAxis1;
        var up = model.YAxisList[0];
        plot.Axes.ContinuouslyAutoscale = false;
        var now = plot.GetCoordinates(MousePixel(chart), across, up);
        plot.Axes.SetLimitsX(across.Min + place.X - now.X, across.Max + place.X - now.X, across);
        plot.Axes.SetLimitsY(up.Min + place.Y - now.Y, up.Max + place.Y - now.Y, up);
    }

    /// <summary>Presses the left button where the pointer is.</summary>
    /// <param name="chart">The chart.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void Press(LiveChart chart) =>
        chart.MainChartGrid.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left) { RoutedEvent = UIElement.PreviewMouseDownEvent });

    /// <summary>Reports that the pointer moved.</summary>
    /// <param name="chart">The chart.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void Move(LiveChart chart) =>
        chart.MainChartGrid.RaiseEvent(new MouseEventArgs(Mouse.PrimaryDevice, 0) { RoutedEvent = Mouse.MouseMoveEvent });

    /// <summary>Releases the left button.</summary>
    /// <param name="chart">The chart.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void Release(LiveChart chart) =>
        chart.MainChartGrid.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left) { RoutedEvent = Mouse.MouseUpEvent });

    /// <summary>Clicks a button.</summary>
    /// <param name="button">The button.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Click(ButtonBase button) => button.RaiseEvent(new(ButtonBase.ClickEvent));

    /// <summary>Finds an action of the settings.</summary>
    /// <param name="root">Where to look.</param>
    /// <param name="name">The name of the action.</param>
    /// <returns>The action, or null.</returns>
    private static ButtonBase? FindAction(DependencyObject root, string name)
    {
        if (root is ButtonBase button && AutomationProperties.GetName(button) == name)
        {
            return button;
        }

        foreach (var child in LogicalTreeHelper.GetChildren(root))
        {
            if (child is DependencyObject part && FindAction(part, name) is { } found)
            {
                return found;
            }
        }

        return null;
    }
}
