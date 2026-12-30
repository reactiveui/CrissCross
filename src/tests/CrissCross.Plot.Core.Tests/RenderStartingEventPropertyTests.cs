// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Rendering.RenderActions;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>RenderStartingEvent</c>.</summary>
public sealed class RenderStartingEventPropertyTests
{
    /// <summary>Checks <c>Render</c> hands the drawing to whoever watches it start.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_DoesItsStep()
    {
        var checks = RenderActionChecks.Holds(static scene =>
        {
            using var plot = new Plot();
            var seen = 0;
            plot.RenderManager.RenderStarting += (_, pack) => seen = (int)pack.FigureRect.Width;
            _ = RenderActionChecks.Draw(plot, scene.Side, new RenderStartingEvent());
            return seen == scene.Side;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
