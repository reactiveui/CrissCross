// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Rendering.RenderActions;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>ContinuouslyAutoscale</c>.</summary>
public sealed class ContinuouslyAutoscalePropertyTests
{
    /// <summary>Checks <c>Render</c> runs the continuous scaling action only while it is switched on.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_DoesItsStep()
    {
        var checks = RenderActionChecks.Holds(static scene =>
        {
            using var plot = new Plot();
            var runs = 0;
            plot.Axes.ContinuousAutoscaleAction = _ => runs++;
            _ = RenderActionChecks.Draw(plot, scene.Side, new ContinuouslyAutoscale());
            var off = runs;
            plot.Axes.ContinuouslyAutoscale = true;
            _ = RenderActionChecks.Draw(plot, scene.Side, new ContinuouslyAutoscale());
            return off == 0 && runs == 1;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
