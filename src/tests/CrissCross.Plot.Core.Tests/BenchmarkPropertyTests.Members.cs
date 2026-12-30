// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Benchmark</c>.</summary>
public sealed partial class BenchmarkPropertyTests
{
    /// <summary>Checks the timing is drawn only while the item is shown.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Render_PaintsTheTimingWhileShown() =>
        await Assert.That(RenderActionChecks.Holds(static scene =>
        {
            using var plot = new Plot();
            var item = new CrissCross.Plot.Plottables.Benchmark { IsVisible = scene.Amount % MemberCases.Two == 0 };
            _ = plot.Add.Plottable(item);
            var blank = RenderActionChecks.Painted(plot, scene.Side, null);
            var drawn = RenderActionChecks.Painted(plot, scene.Side, item.Render);
            return drawn.AsSpan().SequenceEqual(blank) != item.IsVisible && item.LabelStyle.Text.Length > 0 == item.IsVisible;
        })).IsGreaterThan(0);
}
