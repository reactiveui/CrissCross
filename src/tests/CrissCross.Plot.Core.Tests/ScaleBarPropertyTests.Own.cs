// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>ScaleBar</c>.</summary>
public sealed partial class ScaleBarPropertyTests
{
    /// <summary>Checks the upright label takes its own style.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task YLabelStyle_DrawsTheUprightLabel()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, Five], static input =>
        {
            using var plot = new Plot();
            var bar = plot.Add.ScaleBar(input, input);
            bar.YLabel = "high";
            plot.Axes.SetLimits(-Ten, Ten, -Ten, Ten);
            var first = OwnCases.Bytes(plot);
            bar.YLabelStyle.ForeColor = Colors.Red;
            return !OwnCases.Bytes(plot).AsSpan().SequenceEqual(first);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
