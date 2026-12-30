// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Rendering.RenderActions;
using static CrissCross.Plot.Core.Tests.PartCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>SyncGLPlottables</c>.</summary>
public sealed class SyncGLPlottablesPropertyTests
{
    /// <summary>Checks <c>Render</c> waits for the first graphics card item to finish.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_DoesItsStep()
    {
        var checks = RenderActionChecks.Holds(static scene =>
        {
            using var plot = new Plot();
            List<string> first = [];
            List<string> second = [];
            _ = plot.Add.Marker(scene.Amount, scene.Amount);
            plot.PlottableList.Add(new RecordingGraphics(null!, first));
            plot.PlottableList.Add(new RecordingGraphics(null!, second));
            for (var run = 0; run < scene.Amount; run++)
            {
                _ = RenderActionChecks.Draw(plot, scene.Side, new SyncGLPlottables());
            }

            return first.Count == scene.Amount && first.TrueForAll(static name => name == "GLFinish") && second.Count == 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
