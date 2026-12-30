// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Rendering.RenderActions;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>CalculateLayout</c>.</summary>
public sealed class CalculateLayoutPropertyTests
{
    /// <summary>Checks <c>Render</c> puts the data area inside the figure.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_DoesItsStep()
    {
        var checks = RenderActionChecks.Holds(static scene =>
        {
            using var plot = new Plot();
            plot.Axes.Title.Label.Text = new('a', scene.Amount);
            using var surface = Drawing.CreateSurface(scene.Side, scene.Side);
            using RenderPack pack = new(plot, new(0, scene.Side, scene.Side, 0), surface.Canvas);
            new CalculateLayout().Render(pack);
            var area = pack.DataRect;
            return area.HasArea && area.Left >= 0 && area.Top > 0 && area.Right <= scene.Side && area.Bottom <= scene.Side;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
