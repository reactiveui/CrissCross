// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Rendering.RenderActions;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>AutoScaleUnsetAxes</c>.</summary>
public sealed class AutoScaleUnsetAxesPropertyTests
{
    /// <summary>Checks <c>Render</c> fits unset axes to the shown items and leaves set ones alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_DoesItsStep()
    {
        var checks = RenderActionChecks.Holds(static scene =>
        {
            using var fitted = new Plot();
            using var kept = new Plot();
            using var empty = new Plot();
            _ = fitted.Add.Marker(scene.Side, scene.Amount);
            _ = kept.Add.Marker(scene.Side, scene.Amount);
            _ = empty.Add.Marker(scene.Side, scene.Amount);
            empty.PlottableList[0].IsVisible = false;
            AxisLimits unit = new(0, 1, 0, 1);
            kept.Axes.SetLimits(unit);
            foreach (var plot in (Plot[])[fitted, kept, empty])
            {
                plot.Axes.ReplaceNullAxesWithDefaults();
                using var surface = Drawing.CreateSurface(scene.Side, scene.Side);
                using RenderPack pack = new(plot, new(0, scene.Side, scene.Side, 0), surface.Canvas);
                new AutoScaleUnsetAxes().Render(pack);
            }

            var limits = fitted.Axes.GetLimits();
            return limits.Left < scene.Side && limits.Right > scene.Side && limits.Bottom < scene.Amount && limits.Top > scene.Amount
                && kept.Axes.GetLimits().Equals(unit)
                && empty.Axes.GetLimits().Equals(AxisLimits.Default);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
