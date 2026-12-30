// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="ReactivePlotTheme"/>.</summary>
public sealed class ReactivePlotThemePropertyTests
{
    /// <summary>Checks a theme keeps each of its colors.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Theme_KeepsEveryColor()
    {
        PlotGenerators.Color.Array[6].Sample(static colors =>
        {
            var theme = new ReactivePlotTheme
            {
                FigureBackground = colors[0],
                DataBackground = colors[1],
                Axis = colors[2],
                Grid = colors[3],
                LegendBackground = colors[4],
                LegendForeground = colors[^1],
            };
            return theme.FigureBackground == colors[0] && theme.DataBackground == colors[1] && theme.Axis == colors[2]
                && theme.Grid == colors[3] && theme.LegendBackground == colors[4] && theme.LegendForeground == colors[^1]
                && theme == theme with { } && theme != theme with { Axis = "Transparent" };
        });

        await Assert.That(ReactivePlotTheme.Dark).IsEqualTo(new());
        await Assert.That(ReactivePlotTheme.Light.DataBackground).IsEqualTo("#FFFFFF");
        await Assert.That(ReactivePlotTheme.Light.Axis).IsNotEqualTo(ReactivePlotTheme.Dark.Axis);
    }
}
