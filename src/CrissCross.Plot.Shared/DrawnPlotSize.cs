// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using DrawnPlot = CrissCross.Plot.Plot;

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

/// <summary>The size a plot was last drawn at, which the chart menus give to a copied or saved picture.</summary>
internal static class DrawnPlotSize
{
    /// <summary>Why a plot that was never drawn cannot be saved.</summary>
    internal const string NotDrawnSaveError = "Image save failed: the plot has not been drawn yet";

    /// <summary>Gets the size the plot was last drawn at.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="width">The drawn width in whole pixels.</param>
    /// <param name="height">The drawn height in whole pixels.</param>
    /// <returns>False if the plot has not been drawn, so there is no picture of it.</returns>
    internal static bool TryGet(DrawnPlot plot, out int width, out int height)
    {
        var size = plot.RenderManager.LastRender.FigureRect.Size;
        width = (int)size.Width;
        height = (int)size.Height;
        return width > 0 && height > 0;
    }
}
