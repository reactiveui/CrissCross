// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Tooltip</c>.</summary>
public sealed partial class TooltipPropertyTests
{
    /// <summary>Checks the limits run from the tip to the label, and the picture follows both.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TipLocationAndLabelLocation_BoundTheTooltip()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[-Five, Five], Gen.Int[1, Five], static (a, b) => new Coordinates(a, a + b)), static input =>
        {
            using var plot = new Plot();
            var tip = new Tooltip { TipLocation = new(input.X, input.X), LabelLocation = new(input.Y, input.Y), FillColor = Colors.Black };
            tip.LabelStyle.Text = "t";
            _ = plot.Add.Plottable(tip);
            plot.Axes.SetLimits(-Ten, Ten + Ten, -Ten, Ten + Ten);
            var limits = tip.GetAxisLimits();
            var before = plot.GetImage(PictureSide, PictureSide).GetImageBytes();
            tip.TipLocation = new(input.X - Two, input.X);
            var moved = plot.GetImage(PictureSide, PictureSide).GetImageBytes();
            tip.LabelLocation = new(input.Y + Two, input.Y);
            var labelled = plot.GetImage(PictureSide, PictureSide).GetImageBytes();
            return Exactly.Same(limits.Left, input.X) && Exactly.Same(limits.Top, input.Y) && !moved.AsSpan().SequenceEqual(before) && !labelled.AsSpan().SequenceEqual(moved);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
