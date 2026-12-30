// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Rendering.RenderActions;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>RenderLegends</c>.</summary>
public sealed class RenderLegendsPropertyTests
{
    /// <summary>Checks <c>Render</c> draws a legend of the named items, and otherwise leaves the canvas alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_DrawsOnlyWhatIsThere()
    {
        var checks = RenderActionChecks.Holds(static scene => RenderActionChecks.DrawsOnlyWith(
            new RenderLegends(),
            static (plot, scene, present) =>
            {
                plot.Add.Marker(scene.Amount, scene.Amount).LegendText = present ? "named" : string.Empty;
            },
            in scene));
        await Assert.That(checks).IsGreaterThan(0);
    }
}
