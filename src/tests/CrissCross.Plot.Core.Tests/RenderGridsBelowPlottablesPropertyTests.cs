// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Rendering.RenderActions;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>RenderGridsBelowPlottables</c>.</summary>
public sealed class RenderGridsBelowPlottablesPropertyTests
{
    /// <summary>Checks <c>Render</c> draws the grids that lie under the items, and otherwise leaves the canvas alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_DrawsOnlyWhatIsThere()
    {
        var checks = RenderActionChecks.Holds(static scene => RenderActionChecks.DrawsOnlyWith(
            new RenderGridsBelowPlottables(),
            static (plot, scene, present) =>
            {
                plot.Grid.IsVisible = present;
            },
            in scene));
        await Assert.That(checks).IsGreaterThan(0);
    }
}
