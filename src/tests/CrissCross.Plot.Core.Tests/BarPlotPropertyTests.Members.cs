// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>BarPlot</c>.</summary>
public sealed partial class BarPlotPropertyTests
{
    /// <summary>Checks only the labels of bars that ask to be on top are drawn last.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RenderLast_PaintsTheLabelsOnTop() =>
        await Assert.That(RenderActionChecks.Holds(static scene =>
        {
            using var plot = new Plot();
            var item = plot.Add.Bars([scene.Amount, scene.Amount + 1.0]);
            item.Bars[0].Label = "label";
            item.Bars[0].LabelOnTop = scene.Amount % MemberCases.Two == 0;
            var blank = RenderActionChecks.Painted(plot, scene.Side, null);
            var drawn = RenderActionChecks.Painted(plot, scene.Side, item.RenderLast);
            return drawn.AsSpan().SequenceEqual(blank) != item.Bars[0].LabelOnTop;
        })).IsGreaterThan(0);
}
