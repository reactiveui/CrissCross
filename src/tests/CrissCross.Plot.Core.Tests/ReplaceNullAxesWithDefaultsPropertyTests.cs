// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Rendering.RenderActions;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>ReplaceNullAxesWithDefaults</c>.</summary>
public sealed class ReplaceNullAxesWithDefaultsPropertyTests
{
    /// <summary>Checks <c>Render</c> gives items without axes the bottom and left ones, and leaves chosen ones alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_DoesItsStep()
    {
        var checks = RenderActionChecks.Holds(static scene =>
        {
            using var plot = new Plot();
            var unset = plot.Add.Marker(0, 0);
            var chosen = plot.Add.Marker(scene.Amount, scene.Amount);
            var right = plot.Axes.Right;
            chosen.Axes.YAxis = right;
            using var surface = Drawing.CreateSurface(scene.Side, scene.Side);
            using RenderPack pack = new(plot, new(0, scene.Side, scene.Side, 0), surface.Canvas);
            new ReplaceNullAxesWithDefaults().Render(pack);
            return unset.Axes.XAxis == plot.Axes.Bottom && unset.Axes.YAxis == plot.Axes.Left
                && chosen.Axes.XAxis == plot.Axes.Bottom && chosen.Axes.YAxis == right;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
