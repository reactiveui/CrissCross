// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Rendering;

/// <summary>Draws the grids that are on one side of the plotted items.</summary>
internal static class GridLayer
{
    /// <summary>Draws the default grid and then the custom ones, without making a list of them.</summary>
    /// <param name="rp">The render context.</param>
    /// <param name="isBeneathPlottables">Whether to draw the grids beneath the plotted items, or those above.</param>
    internal static void Render(RenderPack rp, bool isBeneathPlottables)
    {
        var axes = rp.Plot.Axes;
        RenderOne(axes.DefaultGrid, rp, isBeneathPlottables);
        foreach (var grid in axes.CustomGrids)
        {
            RenderOne(grid, rp, isBeneathPlottables);
        }
    }

    /// <summary>Draws a grid if it is on the asked side.</summary>
    /// <param name="grid">The grid.</param>
    /// <param name="rp">The render context.</param>
    /// <param name="isBeneathPlottables">The asked side.</param>
    private static void RenderOne(IGrid grid, RenderPack rp, bool isBeneathPlottables)
    {
        if (grid.IsBeneathPlottables == isBeneathPlottables)
        {
            grid.Render(rp);
        }
    }
}
