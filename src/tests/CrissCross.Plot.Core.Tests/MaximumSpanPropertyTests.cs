// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisRules;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.LimitCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>MaximumSpan</c>.</summary>
public sealed partial class MaximumSpanPropertyTests
{
    /// <summary>Checks spans are cut or stretched about their middle, in the direction they run.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SpanRules_ResizeAboutTheMiddle()
    {
        var inputs = Gen.Select(LimitCases.SampleEnds, LimitCases.SampleEnds, Gen.Int[1, LimitCases.Far], Gen.Int[1, LimitCases.Far], Gen.Bool, Drawn.Of);
        var checks = PropertyCheck.HoldsForSlowRule(inputs, static input =>
        {
            var (across, up, widest, tallest, least) = input;
            using var plot = new Plot();
            plot.Axes.SetLimits(across.First, across.Second, up.First, up.Second);
            plot.Axes.Rules.Add(least
                ? new MinimumSpan(plot.Axes.Bottom, plot.Axes.Left, widest, tallest)
                : new MaximumSpan(plot.Axes.Bottom, plot.Axes.Left, widest, tallest));
            _ = plot.GetImage(LimitCases.Width, LimitCases.Height);
            var (left, right) = Spanned(across.First, across.Second, widest, least);
            var (bottom, top) = Spanned(up.First, up.Second, tallest, least);
            return Are(plot.Axes.GetLimits(), left, right, bottom, top);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
