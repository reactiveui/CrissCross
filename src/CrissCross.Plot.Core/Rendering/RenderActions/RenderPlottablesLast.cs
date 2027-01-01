// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Rendering.RenderActions;

/// <summary>Renders visible plottables that draw after the regular plot content.</summary>
public class RenderPlottablesLast : IRenderAction
{
    /// <inheritdoc/>
    public void Render(RenderPack rp)
    {
        List<IRenderLast>? visibleLastPlottables = null;
        foreach (var plottable in rp.Plot.PlottableList)
        {
            if (!plottable.IsVisible || plottable is not IRenderLast renderLast)
            {
                continue;
            }

            visibleLastPlottables ??= [];
            visibleLastPlottables.Add(renderLast);
        }

        if (visibleLastPlottables is null)
        {
            return;
        }

        foreach (var plottable in visibleLastPlottables)
        {
            plottable.RenderLast(rp);
        }
    }
}
