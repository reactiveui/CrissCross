// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml;
using PlotModel = CrissCross.Plot.Plot;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.Plot;
#else
namespace CrissCross.WinUI.Plot;
#endif

/// <summary>Shows a plot in a window of its own.</summary>
public static class WinUiPlotViewer
{
    /// <summary>The width of the window when none is given.</summary>
    private const int DefaultWidth = 600;

    /// <summary>The height of the window when none is given.</summary>
    private const int DefaultHeight = 400;

    /// <summary>Shows a plot in a new window with no title.</summary>
    /// <param name="plot">The plot.</param>
    /// <returns>The window.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Window Launch(PlotModel plot) => Launch(plot, string.Empty, DefaultWidth, DefaultHeight);

    /// <summary>Shows a plot in a new window.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="title">The title of the window.</param>
    /// <returns>The window.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Window Launch(PlotModel plot, string title) => Launch(plot, title, DefaultWidth, DefaultHeight);

    /// <summary>Shows a plot in a new window of a given size.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="title">The title of the window.</param>
    /// <param name="width">The width of the window, in pixels.</param>
    /// <param name="height">The height of the window, in pixels.</param>
    /// <returns>The window.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Window Launch(PlotModel plot, string title, int width, int height) =>
        Launch(plot, title, width, height, static window => window.Activate());

    /// <summary>Makes the window for a plot and hands it to the code that shows it.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="title">The title of the window.</param>
    /// <param name="width">The width of the window, in pixels.</param>
    /// <param name="height">The height of the window, in pixels.</param>
    /// <param name="show">Shows the window.</param>
    /// <returns>The window. The plot goes back to the control it came from when the window closes.</returns>
    internal static Window Launch(PlotModel plot, string title, int width, int height, Action<Window> show)
    {
        ArgumentExceptionHelper.ThrowIfNull(plot);
        var originalControl = plot.PlotControl;
        WinUiPlot viewer = new();
        viewer.Reset(plot);
        Window window = new() { Title = title, Content = viewer };
        window.AppWindow.Resize(new(width, height));
        window.Closed += (_, _) => plot.PlotControl = originalControl;
        show(window);
        return window;
    }
}
