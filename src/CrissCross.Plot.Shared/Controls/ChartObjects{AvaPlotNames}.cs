// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if PLOT_AVALONIA || PLOT_MAUI || PLOT_WINUI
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

/// <summary>The members that name their plot control <c>avaPlot</c>.</summary>
public partial class ChartObjects
{
    /// <summary>Adds a hidden crosshair, marker and text label to the plot, used to highlight the point under the pointer.</summary>
    /// <param name="avaPlot">The plot control that receives the new elements. If it is <see langword="null"/>, nothing happens.</param>
    /// <param name="colorName">A system color name or a hexadecimal color code. An empty or unknown value gives gray.</param>
    /// <remarks>The new elements are hidden and replace <see cref="Crosshair"/>, <see cref="Marker"/> and <see cref="MarkerText"/>.</remarks>
    public void CreateCursorValues(PlotHost avaPlot, string colorName) => AddCursorValues(avaPlot, colorName);

    /// <summary>Keeps the crosshair, marker and marker text in step with these settings, and refreshes the plot after appearance changes.</summary>
    /// <param name="avaPlot">The plot control to refresh when appearance-related properties change.</param>
    /// <remarks>The current settings are applied at once. The subscriptions end when this object is disposed.</remarks>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void AppearanceSubsriptions(PlotHost avaPlot) => Follow(avaPlot, static _ => { }, static _ => { });
}
#endif
