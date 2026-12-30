// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Rendering.RenderActions;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>ExecutePlottableAxisManagers</c>.</summary>
public sealed class ExecutePlottableAxisManagersPropertyTests
{
    /// <summary>Checks <c>Render</c> lets only the items that manage the view move it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_DoesItsStep()
    {
        var checks = RenderActionChecks.Holds(static scene =>
        {
            using var managed = new Plot();
            using var free = new Plot();
            var logger = managed.Add.DataLogger();
            var idle = free.Add.DataLogger();
            logger.Add(scene.Side, scene.Amount);
            idle.Add(scene.Side, scene.Amount);
            idle.ManageAxisLimits = false;
            AxisLimits unit = new(0, 1, 0, 1);
            foreach (var plot in (Plot[])[managed, free])
            {
                plot.Axes.SetLimits(unit);
                _ = RenderActionChecks.Draw(plot, scene.Side, new ExecutePlottableAxisManagers());
            }

            var limits = managed.Axes.GetLimits();
            return limits.Left <= scene.Side && limits.Right >= scene.Side && free.Axes.GetLimits().Equals(unit);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
