// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisRules;
using CrissCross.Tests;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>SquareZoomOut</c>.</summary>
public sealed class SquareZoomOutPropertyTests
{
    /// <summary>Checks the rule leaves the axes alone before the layout, and after it gives a unit the same length both ways.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Apply_MakesTheUnitsSquare()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Views, static input =>
            OnLaidOutPlot(input, static (plot, pack) =>
            {
                var rule = new SquareZoomOut(plot.Axes.Bottom, plot.Axes.Left);
                var before = plot.Axes.GetLimits();
                rule.Apply(pack, true);
                var untouched = plot.Axes.GetLimits() == before;
                rule.Apply(pack, false);
                var after = plot.Axes.GetLimits();
                var across = Math.Abs(after.HorizontalSpan) / pack.DataRect.Width;
                var up = Math.Abs(after.VerticalSpan) / pack.DataRect.Height;
                return untouched && Math.Abs(across - up) < across / Reach
                    && Math.Abs(after.Rect.Center.X - before.Rect.Center.X) < Near && Math.Abs(after.Rect.Center.Y - before.Rect.Center.Y) < Near
                    && Math.Abs(after.HorizontalSpan) >= Math.Abs(before.HorizontalSpan) - Near && Math.Abs(after.VerticalSpan) >= Math.Abs(before.VerticalSpan) - Near;
            }));

        await Assert.That(checks).IsGreaterThan(0);
    }
}
