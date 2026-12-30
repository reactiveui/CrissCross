// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Plot.Rendering.RenderActions;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>RenderZoomRectangle</c>.</summary>
public sealed class RenderZoomRectanglePropertyTests
{
    /// <summary>Checks <c>Render</c> draws the zoom rectangle while it is shown, and otherwise leaves the canvas alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_DrawsOnlyWhatIsThere()
    {
        var checks = RenderActionChecks.Holds(static scene => RenderActionChecks.DrawsOnlyWith(
            new RenderZoomRectangle(),
            static (plot, scene, present) =>
            {
                plot.ZoomRectangle.MouseDown = new(scene.Amount, scene.Amount);
                plot.ZoomRectangle.MouseUp = new(scene.Side - scene.Amount, scene.Side - scene.Amount);
                ((ZoomRectangle)plot.ZoomRectangle).FillStyle.Color = Colors.Green;
                plot.ZoomRectangle.IsVisible = present;
            },
            in scene));
        await Assert.That(checks).IsGreaterThan(0);
    }
}
