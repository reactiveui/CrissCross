// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Rendering.RenderActions;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>RenderBorders</c>.</summary>
public sealed class RenderBordersPropertyTests
{
    /// <summary>Checks <c>Render</c> draws the borders that have a width, and otherwise leaves the canvas alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_DrawsOnlyWhatIsThere()
    {
        var checks = RenderActionChecks.Holds(static scene => RenderActionChecks.DrawsOnlyWith(
            new RenderBorders(),
            static (plot, scene, present) =>
            {
                plot.FigureBorder.Width = present ? scene.Amount : 0;
                plot.FigureBorder.Color = Colors.Green;
                plot.DataBorder.Width = 0;
            },
            in scene));
        await Assert.That(checks).IsGreaterThan(0);
    }
}
