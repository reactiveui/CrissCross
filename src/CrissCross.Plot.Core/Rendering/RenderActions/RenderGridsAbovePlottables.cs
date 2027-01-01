// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.Rendering.RenderActions;

/// <summary>Renders grids positioned above plottables.</summary>
public class RenderGridsAbovePlottables : IRenderAction
{
    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Render(RenderPack rp) => GridLayer.Render(rp, isBeneathPlottables: false);
}
