// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>SmithChartAxis</c>.</summary>
public sealed partial class SmithChartAxisPropertyTests
{
    /// <summary>Checks each new resistance circle takes a copy of the style.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RealLineStyle_IsGivenToNewResistanceCircles()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Tints, Gen.Int[1, Six], static (color, width) => new StyleCase(color, width)), static input =>
        {
            var chart = new SmithChartAxis();
            chart.RealLineStyle.Color = input.Color;
            chart.RealLineStyle.Width = input.Width;
            var tick = chart.AddRealTick(1);
            chart.RealLineStyle.Width = input.Width + 1;
            return tick.LineColor == input.Color && Exactly.Same(tick.LineWidth, input.Width);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A line color and width.</summary>
    /// <param name="Color">The color.</param>
    /// <param name="Width">The width.</param>
    private readonly record struct StyleCase(Color Color, int Width);
}
