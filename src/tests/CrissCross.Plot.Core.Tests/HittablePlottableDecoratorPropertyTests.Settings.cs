// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.SettingExpect;
using HittablePlottableDecorator = CrissCross.Plot.Plottables.HittablePlottableDecorator;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>HittablePlottableDecorator</c>.</summary>
public sealed partial class HittablePlottableDecoratorPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<HittablePlottableDecorator>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Checks a wrapper is its source in every way, and is hit on the source and not away from it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Wrapper_ActsAsItsSourceAndIsHitOnIt()
    {
        var checks = PropertyCheck.HoldsForSlowRule(
            Gen.Select(Gen.Int[1, DecoratorCases.Largest - 1], Gen.Int[1, DecoratorCases.Largest - 1], Gen.Int[1, DecoratorCases.MaximumReach], Drawn.Of),
            static input =>
        {
            var (x, y, reach) = input;
            using var plot = new Plot();
            var marker = plot.Add.Marker(x, y);
            _ = plot.PlottableList.Remove(marker);
            var wrapper = new HittablePlottableDecorator(marker);
            _ = plot.Add.Plottable(wrapper);
            plot.Axes.SetLimits(0, DecoratorCases.Largest, 0, DecoratorCases.Largest);
            var missesBeforeDrawing = !wrapper.IsHit(default, reach);
            _ = plot.GetImage(DecoratorCases.Size, DecoratorCases.Size);
            var on = plot.GetPixel(new(x, y));
            var away = plot.GetPixel(new(x > DecoratorCases.Largest / (1 + 1) ? 0 : DecoratorCases.Largest, y > DecoratorCases.Largest / (1 + 1) ? 0 : DecoratorCases.Largest));

            var hit = wrapper.IsHit(on, reach);
            var missed = !wrapper.IsHit(away, reach);
            var outside = !wrapper.IsHit(new(-DecoratorCases.Size, -DecoratorCases.Size), reach);
            LegendItem[] mine = [.. wrapper.LegendItems];
            LegendItem[] theirs = [.. marker.LegendItems];
            var same = wrapper.Source == marker
                && wrapper.Axes == marker.Axes
                && wrapper.GetAxisLimits().Equals(marker.GetAxisLimits())
                && mine.Length == theirs.Length;

            wrapper.IsVisible = false;
            var hidden = !marker.IsVisible && !wrapper.IsHit(on, reach);
            wrapper.IsVisible = true;
            var used = wrapper.Axes;
            var other = new Axes();
            wrapper.Axes = other;
            same &= marker.Axes == other;
            wrapper.Axes = used;
            wrapper.Dispose();
            _ = plot.GetImage(DecoratorCases.Size, DecoratorCases.Size);
            return missesBeforeDrawing && hit && missed && outside && same && hidden && !wrapper.IsHit(on, reach);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Sets every setting of <c>HittablePlottableDecorator</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ApplySettings(HittablePlottableDecorator o, in SettingValues values, List<string> problems) =>
        Expect(problems, "HittablePlottableDecorator.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
}
