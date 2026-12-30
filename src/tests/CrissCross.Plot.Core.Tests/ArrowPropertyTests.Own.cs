// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Arrow</c>.</summary>
public sealed partial class ArrowPropertyTests
{
    /// <summary>Checks the base bounds the limits and moving it redraws the arrow.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Base_IsWhereTheArrowStarts()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, Five], static input =>
        {
            using var plot = new Plot();
            var arrow = new Arrow { Base = new(-input, -input), Tip = new(input, input), ArrowFillColor = Colors.Black };
            _ = plot.Add.Plottable(arrow);
            plot.Axes.SetLimits(-Ten, Ten, -Ten, Ten);
            var limits = arrow.GetAxisLimits();
            var before = OwnCases.Bytes(plot);
            arrow.Base = new(-input, input);
            return Exactly.Same(limits.Left, -input) && Exactly.Same(limits.Bottom, -input) && !OwnCases.Bytes(plot).AsSpan().SequenceEqual(before);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
