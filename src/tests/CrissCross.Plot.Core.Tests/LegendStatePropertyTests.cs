// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="LegendState"/> through the legend that holds it.</summary>
public sealed class LegendStatePropertyTests
{
    /// <summary>The longest item name.</summary>
    private const int Longest = 20;

    /// <summary>Checks a longer name is remembered as a wider legend.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_RemembersTheSize()
    {
        var length = Gen.Int[1, Longest];
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(length, length, Drawn.Of), static run =>
        {
            using var plot = new Plot();
            var signal = plot.Add.Signal(new double[Longest]);
            var unset = new LegendState(plot.Legend.LastRenderSize);
            signal.LegendText = new('m', run.First);
            plot.RenderInMemory();
            var first = new LegendState(plot.Legend.LastRenderSize);
            signal.LegendText = new('m', run.Second);
            plot.RenderInMemory();
            var second = new LegendState(plot.Legend.LastRenderSize);
            return float.IsNaN(unset.LastRenderSize.Width)
                && first.LastRenderSize.Width.CompareTo(second.LastRenderSize.Width) == run.First.CompareTo(run.Second);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
