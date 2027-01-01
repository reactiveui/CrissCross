// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Buffers;

namespace CrissCross.Plot.Rendering.RenderActions;

/// <summary>Renders the visible plottables in the data area.</summary>
public class RenderPlottables : IRenderAction
{
    /// <inheritdoc/>
    public void Render(RenderPack rp)
    {
        // An item can change the list or hide another item while it is drawn, so the ones to draw are chosen first.
        var plottables = rp.Plot.PlottableList;
        var visible = ArrayPool<IPlottable>.Shared.Rent(plottables.Count);
        var count = 0;
        try
        {
            foreach (var plottable in plottables)
            {
                if (!plottable.IsVisible)
                {
                    continue;
                }

                visible[count] = plottable;
                count++;
            }

            foreach (var plottable in visible.AsSpan(0, count))
            {
                RenderPlottable(rp, plottable);
            }
        }
        finally
        {
            ArrayPool<IPlottable>.Shared.Return(visible, clearArray: true);
        }
    }

    /// <summary>Draws one item.</summary>
    /// <param name="rp">The render context.</param>
    /// <param name="plottable">The item.</param>
    private static void RenderPlottable(RenderPack rp, IPlottable plottable)
    {
        plottable.Axes.DataRect = rp.DataRect;

        rp.CanvasState.Save();

        if (plottable is IPlottableGL plottableGL)
        {
            plottableGL.Render(rp);
        }
        else
        {
            rp.CanvasState.Clip(rp.DataRect);
            plottable.Render(rp);
        }

        rp.CanvasState.DisableClipping();
    }
}
