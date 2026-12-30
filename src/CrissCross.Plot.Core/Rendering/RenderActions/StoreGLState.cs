// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Rendering.RenderActions;

/// <summary>Stores state for the first OpenGL plottable in the plot.</summary>
public class StoreGLState : IRenderAction
{
    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void Render(RenderPack rp) => FirstGL(rp.Plot.PlottableList)?.StoreGLState();

    /// <summary>Gets the OpenGL plottable that holds the shared state, which is the first one.</summary>
    /// <param name="plottables">The plottables of a plot.</param>
    /// <returns>The plottable, or <see langword="null"/> when none draws with OpenGL.</returns>
    internal static IPlottableGL? FirstGL(List<IPlottable> plottables)
    {
        foreach (var plottable in plottables)
        {
            if (plottable is IPlottableGL found)
            {
                return found;
            }
        }

        return null;
    }
}
