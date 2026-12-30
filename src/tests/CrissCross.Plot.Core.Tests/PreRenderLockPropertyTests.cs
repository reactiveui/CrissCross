// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Rendering.RenderActions;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>PreRenderLock</c>.</summary>
public sealed class PreRenderLockPropertyTests
{
    /// <summary>Checks <c>Render</c> raises the lock event once for each run.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_DoesItsStep()
    {
        var checks = RenderActionChecks.Holds(static scene =>
        {
            using var plot = new Plot();
            var raised = 0;
            plot.RenderManager.PreRenderLock += (_, _) => raised++;
            for (var run = 0; run < scene.Amount; run++)
            {
                _ = RenderActionChecks.Draw(plot, scene.Side, new PreRenderLock());
            }

            return raised == scene.Amount;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
