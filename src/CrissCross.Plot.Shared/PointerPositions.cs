// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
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

/// <summary>Tells the listeners of a live chart where the pointer is on its axes.</summary>
internal static class PointerPositions
{
    /// <summary>Sends the plot coordinates of a pointer position to the listeners.</summary>
    /// <param name="plot">The plot under the pointer.</param>
    /// <param name="pixel">The position of the pointer on the plot.</param>
    /// <param name="across">The X axis of the coordinates.</param>
    /// <param name="up">The Y axis of the coordinates.</param>
    /// <param name="listeners">Where the coordinates are sent.</param>
    /// <returns>What a listener threw, or null. A listener that fails must not stop the chart.</returns>
    internal static Exception? Publish(DrawnPlot plot, Pixel pixel, IXAxis across, IYAxis up, IObserver<Coordinates> listeners)
    {
        var position = plot.GetCoordinates(pixel, across, up);
        try
        {
            listeners.OnNext(position);
            return null;
        }
        catch (Exception exception)
        {
            return exception;
        }
    }
}
