// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>TickModifierLabel</c>.</summary>
public sealed partial class TickModifierLabelPropertyTests
{
    /// <summary>Checks the label keeps its axis, and moving where its text goes redraws it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AxisAndGetTextPixel_PlaceTheText()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[Ten, Reach], static input =>
        {
            using var plot = new Plot();
            var label = new TickModifierLabel(plot.Axes.Bottom);
            _ = plot.Add.Plottable(label);
            plot.Axes.SetLimits(Reach * Reach * Reach, (Reach * Reach * Reach) + input, 0, 1);
            label.LabelStyle.Text = "+1";
            label.GetTextPixel = static rect => new(rect.Left + Ten, rect.Top + Ten);
            var before = OwnCases.Bytes(plot);
            label.GetTextPixel = rect => new(rect.Left + Ten + input, rect.Top + Ten + input);
            return ReferenceEquals(label.Axis, plot.Axes.Bottom) && !OwnCases.Bytes(plot).AsSpan().SequenceEqual(before);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
