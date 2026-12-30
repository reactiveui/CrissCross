// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Dark</c>.</summary>
public sealed partial class DarkPropertyTests
{
    /// <summary>Checks the result holds each color of this style that the other style does not share, and nothing else.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WhereDifferentFrom_KeepsOnlyWhatDiffers()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Tints, Gen.Bool, static (color, change) => new StyleCase(color, change)), static input =>
        {
            var style = new PlotStyles.Dark();
            var other = new PlotStyles.Dark();
            var color = input.Color == style.AxisColor ? Colors.Red : input.Color;
            if (input.Change)
            {
                other.AxisColor = color;
            }

            var difference = style.WhereDifferentFrom(other);
            return difference.AxisColor == (input.Change ? style.AxisColor : null) && difference.FigureBackgroundColor is null && difference.LegendFontColor is null;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A color and whether the other style takes it.</summary>
    /// <param name="Color">The color.</param>
    /// <param name="Change">Whether to change the other style.</param>
    private readonly record struct StyleCase(Color Color, bool Change);
}
