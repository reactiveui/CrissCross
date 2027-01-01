// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Rendering.RenderActions;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>RegenerateTicks</c>.</summary>
public sealed class RegenerateTicksPropertyTests
{
    /// <summary>The number of different axes.</summary>
    private const int Different = 5;

    /// <summary>The most axes looked at.</summary>
    private const int Most = 20;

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

    /// <summary>Checks an axis is new the first time only.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsNew_OnlyTheFirstTime()
    {
        var checks = PropertyCheck.Holds(Gen.Int[0, Different].Array[0, Most], static numbers =>
        {
            string? first = null;
            HashSet<string>? others = null;
            HashSet<int> seen = [];
            foreach (var number in numbers)
            {
                if (RegenerateTicks.IsNew($"axis {number}", ref first, ref others) != seen.Add(number))
                {
                    return false;
                }
            }

            return seen.Count > 1 || others is null;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
