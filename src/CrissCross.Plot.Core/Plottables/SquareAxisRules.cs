// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Plottables;

/// <summary>Keeps the axes of a round plot square.</summary>
public static class SquareAxisRules
{
    /// <summary>Adds the rule that zooms out until both axes have the same scale, unless the plot has it already.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="axes">The axes of the round plot, read after the plot gives it its defaults.</param>
    public static void Add(Plot plot, IAxes axes)
    {
        ArgumentExceptionHelper.ThrowIfNull(plot);
        ArgumentExceptionHelper.ThrowIfNull(axes);

        foreach (var rule in plot.Axes.Rules)
        {
            if (rule is AxisRules.SquareZoomOut)
            {
                return;
            }
        }

        // The rule holds the axes, which the item may not have before the first render.
        plot.Axes.ReplaceNullAxesWithDefaults();
        AxisRules.SquareZoomOut squareRule = new(axes.XAxis, axes.YAxis);
        plot.Axes.Rules.Add(squareRule);
    }
}
