// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>InteractiveVerticalLine</c>.</summary>
public sealed partial class InteractiveVerticalLinePropertyTests
{
    /// <summary>Checks the label on the axis is drawn last only when there is text to draw.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RenderLast_PaintsTheAxisLabel() =>
        await Assert.That(RenderActionChecks.Holds(static scene =>
        {
            using var plot = new Plot();
            var item = new CrissCross.Plot.Plottables.Interactive.InteractiveVerticalLine { X = scene.Amount };
            _ = plot.Add.Plottable(item);
            item.LabelText = scene.Amount % MemberCases.Two == 0 ? "label" : string.Empty;
            var blank = RenderActionChecks.Painted(plot, scene.Side, null);
            var drawn = RenderActionChecks.Painted(plot, scene.Side, item.RenderLast);
            return drawn.AsSpan().SequenceEqual(blank) != item.LabelText.Length > 0;
        })).IsGreaterThan(0);
}
