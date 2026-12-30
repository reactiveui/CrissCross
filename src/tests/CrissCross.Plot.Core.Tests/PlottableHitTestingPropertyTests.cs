// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks finding items under generated pixels.</summary>
public sealed class PlottableHitTestingPropertyTests
{
    /// <summary>The number of parts each side of the data area is split into.</summary>
    private const int Parts = 100;

    /// <summary>Verifies a filled rectangle over the whole view is hit inside the data area and nowhere off the figure.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsHit_FilledView_HitsOnlyInside()
    {
        var inputs = Gen.Select(Gen.Int[1, Parts - 1], Gen.Int[1, Parts - 1], Drawn.Of);

        var checks = PropertyCheck.HoldsForSlowRule(inputs, static input =>
        {
            using var plot = new Plot();
            var filled = plot.Add.Rectangle(-1, 1, -1, 1);
            filled.FillColor = Colors.Red;
            HittablePlottableDecorator hittable = new(filled);
            _ = plot.Add.Plottable(hittable);
            plot.Axes.SetLimits(-1, 1, -1, 1);
            plot.RenderInMemory();
            var area = plot.LastRender.DataRect;
            Pixel inside = new(area.Left + (area.Width * input.First / Parts), area.Top + (area.Height * input.Second / Parts));
            Pixel outside = new(-area.Width, -area.Height);

            return hittable.IsHit(inside, 1) && !hittable.IsHit(outside, 1);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
