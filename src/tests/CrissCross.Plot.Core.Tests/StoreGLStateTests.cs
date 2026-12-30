// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;
using CrissCross.Plot.Rendering.RenderActions;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks which plottable holds the OpenGL state of a plot.</summary>
public sealed class StoreGLStateTests
{
    /// <summary>Checks the first OpenGL plottable is picked, past those that do not draw with OpenGL.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FirstGL_PicksTheFirstOpenGLPlottable()
    {
        using var plot = new Plot();
        GLStandIn first = new();
        GLStandIn second = new();
        List<IPlottable> plottables = [plot.Add.Marker(0, 0), first, second];

        await Assert.That(StoreGLState.FirstGL(plottables)).IsSameReferenceAs(first);
    }

    /// <summary>Checks a plot without OpenGL plottables has none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FirstGL_WithoutOpenGL_GivesNothing()
    {
        using var plot = new Plot();
        List<IPlottable> plottables = [plot.Add.Marker(0, 0)];

        await Assert.That(StoreGLState.FirstGL(plottables)).IsNull();
        await Assert.That(StoreGLState.FirstGL([])).IsNull();
    }

    /// <summary>A plottable that claims to draw with OpenGL.</summary>
    internal sealed class GLStandIn : IPlottableGL
    {
        /// <summary>Gets no control, which choosing a plottable never asks for.</summary>
        public IPlotControl PlotControl => null!;

        /// <summary>Gets or sets a value indicating whether it is drawn.</summary>
        public bool IsVisible { get; set; } = true;

        /// <summary>Gets or sets its axes.</summary>
        public IAxes Axes { get; set; } = new Axes();

        /// <summary>Gets no legend entries.</summary>
        public IEnumerable<LegendItem> LegendItems => [];

        /// <summary>Gets no limits.</summary>
        /// <returns>The limits.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public AxisLimits GetAxisLimits() => AxisLimits.NoLimits;

        /// <summary>Draws nothing.</summary>
        /// <param name="rp">The drawing.</param>
        public void Render(RenderPack rp)
        {
            // Never drawn.
        }

        /// <summary>Has nothing to finish.</summary>
        public void GLFinish()
        {
            // No OpenGL context.
        }

        /// <summary>Has no state to store.</summary>
        public void StoreGLState()
        {
            // No OpenGL context.
        }

        /// <summary>Has no state to restore.</summary>
        public void RestoreGLState()
        {
            // No OpenGL context.
        }
    }
}
