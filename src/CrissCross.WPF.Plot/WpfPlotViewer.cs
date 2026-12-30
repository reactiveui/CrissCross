// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;
using System.Windows;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>Displays an existing plot in a modal WPF window.</summary>
public static class WpfPlotViewer
{
    /// <summary>The window width used when none is given.</summary>
    private const int DefaultWidth = 600;

    /// <summary>The window height used when none is given.</summary>
    private const int DefaultHeight = 400;

    /// <summary>Opens an untitled modal window for an existing plot.</summary>
    /// <param name="plot">The plot to display.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Launch(CrissCross.Plot.Plot plot) => Launch(plot, string.Empty, DefaultWidth, DefaultHeight);

    /// <summary>Opens a modal window for an existing plot.</summary>
    /// <param name="plot">The plot to display.</param>
    /// <param name="title">The window title.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Launch(CrissCross.Plot.Plot plot, string title) => Launch(plot, title, DefaultWidth, DefaultHeight);

    /// <summary>Opens a modal window for an existing plot.</summary>
    /// <param name="plot">The plot to display.</param>
    /// <param name="title">The window title.</param>
    /// <param name="width">The window width.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Launch(CrissCross.Plot.Plot plot, string title, int width) => Launch(plot, title, width, DefaultHeight);

    /// <summary>Opens a modal window for an existing plot.</summary>
    /// <param name="plot">The plot to display.</param>
    /// <param name="title">The window title.</param>
    /// <param name="width">The window width.</param>
    /// <param name="height">The window height.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Launch(CrissCross.Plot.Plot plot, string title, int width, int height) =>
        Launch(plot, title, width, height, static window => _ = window.ShowDialog());

    /// <summary>Puts a plot in a window, shows it, and then gives the plot back to its control.</summary>
    /// <param name="plot">The plot to display.</param>
    /// <param name="title">The window title.</param>
    /// <param name="width">The window width.</param>
    /// <param name="height">The window height.</param>
    /// <param name="show">Shows the window and returns when it closes.</param>
    internal static void Launch(CrissCross.Plot.Plot plot, string title, int width, int height, Action<Window> show)
    {
        ArgumentExceptionHelper.ThrowIfNull(plot);
        var originalControl = plot.PlotControl;
        WpfPlot wpfPlot = new();
        try
        {
            wpfPlot.Reset(plot);
            show(new() { WindowStartupLocation = WindowStartupLocation.CenterScreen, Width = width, Height = height, Title = title, Content = wpfPlot });
        }
        finally
        {
            plot.PlotControl = originalControl;
        }
    }
}
