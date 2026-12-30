// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Rendering.RenderActions;

/// <summary>Synchronizes the first OpenGL plottable after a render.</summary>
public class SyncGLPlottables : IRenderAction
{
    /// <summary>Finishes the first OpenGL plottable in the plot.</summary>
    /// <param name="rp">The render pack containing the plot.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void Render(RenderPack rp) => StoreGLState.FirstGL(rp.Plot.PlottableList)?.GLFinish();
}
