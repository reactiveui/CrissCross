// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Plot.TickGenerators;
using CrissCross.Tests;
using CsCheck;
using TickModifierLabel = CrissCross.Plot.Plottables.TickModifierLabel;
namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>TickModifierLabelState</c>.</summary>
public sealed class TickModifierLabelStatePropertyTests
{
    /// <summary>The largest power of ten between the outer ticks.</summary>
    private const int LargestPower = 9;

    /// <summary>The side of the drawing.</summary>
    private const int Side = 80;

    /// <summary>The number base of the powers.</summary>
    private const double Base = 10;

    /// <summary>Checks the drawn power is the one of the ticks last read.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task UpdateTickLabels_TakesThePowerOfTheSpan()
    {
        var power = Gen.Int[0, LargestPower];

        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(power, power, Drawn.Of), static run =>
        {
            var (first, second) = run;
            using var plot = new Plot();
            var drawn = -1;
            var label = new TickModifierLabel(plot.Axes.Bottom) { LabelFormatter = exponent => $"{drawn = exponent}" };
            using var surface = Drawing.CreateSurface(Side, Side);
            using RenderPack pack = new(plot, new(0, Side, Side, 0), surface.Canvas);
            foreach (var each in new[] { first, second })
            {
                NumericManual ticks = new([Tick.Major(0, "a"), Tick.Major(Math.Pow(Base, each), "b")]);
                using var paint = Paint.NewDisposablePaint();
                ticks.Regenerate(new(0, Math.Pow(Base, each)), Edge.Bottom, new(Side), paint, new());
                plot.Axes.Bottom.TickGenerator = ticks;
                label.UpdateTickLabels();
                label.Render(pack);
                if (new TickModifierLabelState(drawn) != new TickModifierLabelState(each))
                {
                    return false;
                }
            }

            return true;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
