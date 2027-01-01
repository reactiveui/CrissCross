// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Rendering.RenderActions;

/// <summary>Applies axis rules after calculating the layout.</summary>
public class ApplyAxisRulesAfterLayout : IRenderAction
{
    /// <inheritdoc/>
    public void Render(RenderPack rp)
    {
        foreach (var rule in rp.Plot.Axes.Rules)
        {
            rule.Apply(rp, beforeLayout: false);
        }
    }
}
