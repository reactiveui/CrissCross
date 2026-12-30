// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if PLOT_AVALONIA || PLOT_MAUI || PLOT_WINUI
using CrissCross.Plot;
using CrissCross.Plot.Plottables;

#if PLOT_MAUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#elif PLOT_MAUI
namespace CrissCross.Maui.Plot;
#elif PLOT_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.Plot;
#elif PLOT_WINUI
namespace CrissCross.WinUI.Plot;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#else
namespace CrissCross.Avalonia.Plot;
#endif

/// <summary>Gets the points that the pointer marker searches.</summary>
public partial class SignalUI
{
    /// <summary>Gets the points of the signal line. The line must have been created.</summary>
    /// <param name="line">The signal line.</param>
    /// <returns>The plotted points.</returns>
    private static List<Coordinates>? PointerPoints(DataLogger? line) => line!.Data.Coordinates;
}
#endif
