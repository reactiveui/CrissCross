// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Rendering.RenderActions;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>RegenerateTicks</c>.</summary>
public sealed class RegenerateTicksPropertyTests
{
    /// <summary>Checks <c>Render</c> gives the axes of items ticks inside their range.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_DoesItsStep()
    {
        var checks = RenderActionChecks.Holds(static scene =>
        {
            using var plot = new Plot();
            _ = plot.Add.Marker(scene.Amount, scene.Amount);
            plot.Axes.SetLimits(0, scene.Amount, 0, scene.Amount);
            plot.Axes.ReplaceNullAxesWithDefaults();
            using var surface = Drawing.CreateSurface(scene.Side, scene.Side);
            using RenderPack pack = new(plot, new(0, scene.Side, scene.Side, 0), surface.Canvas);
            pack.CalculateLayout();
            plot.Axes.SetLimits(scene.Side, scene.Side + scene.Amount, scene.Side, scene.Side + scene.Amount);
            new RegenerateTicks().Render(pack);
            var ticks = plot.Axes.Bottom.TickGenerator.Ticks;
            return ticks.Length > 0 && Array.TrueForAll(ticks, tick => tick.Position >= scene.Side && tick.Position <= scene.Side + scene.Amount);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
