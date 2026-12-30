// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !PLOT_MAUI
using CrissCross.Plot;
using PlotColor = CrissCross.Plot.Color;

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

/// <summary>The appearance members for a series that can replace its plot item.</summary>
public partial class ChartObjects
{
    /// <summary>Keeps a plot item and the cursor elements in step with these settings.</summary>
    /// <typeparam name="T">The kind of plot item, which must have a line and a marker.</typeparam>
    /// <param name="plot">The plot control to refresh when the line width, color or visibility changes.</param>
    /// <param name="plotable">The plot item whose line width, line color and visibility follow these settings.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void AppearanceSubsriptions<T>(PlotHost plot, T plotable)
        where T : IHasLine, IHasMarker, IPlottable =>
        FollowAppearance(plot, () => plotable);

    /// <summary>Reads the color of a series. Names and hexadecimal codes are accepted.</summary>
    /// <param name="color">A color name, or a hexadecimal code with a leading "#".</param>
    /// <returns>The color, or gray when the text is not a color.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static PlotColor ParseSeriesColor(string color) => ColorNames.Resolve(color);

    /// <summary>Keeps the current plot item in step with these settings, for a series that replaces its plot item.</summary>
    /// <typeparam name="T">The kind of plot item.</typeparam>
    /// <param name="plot">The plot control to refresh.</param>
    /// <param name="plotable">Gets the plot item that is on the chart now.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal void FollowAppearance<T>(PlotHost plot, Func<T?> plotable)
        where T : IHasLine, IHasMarker, IPlottable =>
        Follow(
            plot,
            static _ => { },
            _ =>
            {
                // The owner of an element can take its drawn item away.
                if (plotable() is { } item)
                {
                    ApplyAppearance(item);
                }
            });

    /// <summary>Gives a plot item the line width, color and visibility of these settings.</summary>
    /// <typeparam name="T">The kind of plot item.</typeparam>
    /// <param name="plotable">The plot item.</param>
    internal void ApplyAppearance<T>(T plotable)
        where T : IHasLine, IHasMarker, IPlottable
    {
        var color = ColorNames.Resolve(Color);
        plotable.LineStyle.Width = (float)LineWidth;
        plotable.LineStyle.Color = color;
        plotable.MarkerStyle.FillColor = color;
        plotable.MarkerStyle.LineColor = color;
        plotable.IsVisible = Visibility != InvisibleState;
    }
}
#endif
