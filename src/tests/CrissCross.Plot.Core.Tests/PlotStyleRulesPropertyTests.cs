// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks applying and comparing plot styles over generated colors.</summary>
public sealed class PlotStyleRulesPropertyTests
{
    /// <summary>Verifies a comparison names a color exactly where the two styles differ.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WhereDifferent_NamesOnlyTheDifferences()
    {
        var color = Gen.OneOf(Gen.Const((Color?)null), Gen.Const((Color?)Colors.Red), Gen.Const((Color?)Colors.Blue));

        var checks = PropertyCheck.Holds(Gen.Select(color, color, Drawn.Of), static input =>
        {
            var (mine, theirs) = input;
            PlotStyle style = new() { FigureBackgroundColor = mine, LegendOutlineColor = mine };
            PlotStyle other = new() { FigureBackgroundColor = theirs, LegendOutlineColor = theirs };

            var changed = PlotStyleRules.WhereDifferent(style, other);

            var expected = mine == theirs ? null : mine;
            return changed.FigureBackgroundColor == expected && changed.LegendOutlineColor == expected && changed.DataBackgroundColor is null;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Verifies applied colors reach the legend of the plot.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Apply_AnyColor_ReachesTheLegend()
    {
        var channel = Gen.Byte;

        var checks = PropertyCheck.Holds(Gen.Select(channel, channel, channel, Drawn.Of), static input =>
        {
            Color color = new(input.First, input.Second, input.Third);
            using var plot = new Plot();

            PlotStyleRules.Apply(new PlotStyle { LegendBackgroundColor = color, LegendFontColor = color, LegendOutlineColor = color }, plot);

            return plot.Legend.BackgroundColor == color && plot.Legend.FontColor == color && plot.Legend.OutlineColor == color;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
