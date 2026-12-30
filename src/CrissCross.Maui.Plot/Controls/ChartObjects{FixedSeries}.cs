// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using PlotColor = CrissCross.Plot.Color;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#else
namespace CrissCross.Maui.Plot;
#endif

/// <summary>The appearance members for a series that keeps one plot item.</summary>
public partial class ChartObjects
{
    /// <summary>Keeps the appearance and visibility of a plotted item, and of the cursor elements, in step with these settings.
    /// It applies changes to line width, color, visibility and the crosshair flag, until this object is disposed.</summary>
    /// <typeparam name="T">The type of the plotted item. It must have a line and a marker and be able to be plotted.</typeparam>
    /// <param name="plot">The plot control to refresh after a change to line width, color or visibility.</param>
    /// <param name="plotable">The plotted item that receives the line width, line color and visibility.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void AppearanceSubsriptions<T>(PlotHost plot, T plotable)
        where T : IHasLine, IHasMarker, IPlottable =>
        Follow(
            plot,
            x =>
            {
                var color = ColorNames.Resolve(x.Color);
                plotable!.LineStyle.Width = (float)x.Width;
                plotable!.LineStyle.Color = color;
                plotable!.MarkerStyle.FillColor = color;
                plotable!.MarkerStyle.LineColor = color;
            },
            x => plotable!.IsVisible = x.Visibility != InvisibleState);

    /// <summary>Reads the color of a series. Names and hexadecimal codes are accepted.</summary>
    /// <param name="color">A color name, or a hexadecimal code with or without a leading "#".</param>
    /// <returns>The color, or gray when the text is not a color.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static PlotColor ParseSeriesColor(string color) =>
        ColorNames.Resolve(ColorNames.IsColor(color) ? color : $"#{color}");
}
