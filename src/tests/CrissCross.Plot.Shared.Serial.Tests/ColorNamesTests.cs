// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Checks how the color of a chart line is read from text.</summary>
public sealed partial class ColorNamesTests
{
    /// <summary>Checks a line stays visible when its color is not a color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task LineWithAWrongColor_IsGray()
    {
        using var line = new SignalXY_UI(new(), new PlotSeriesPoints("Speed", [1], [1], 0), "#FF0000");
        line.ChartSettings!.Color = "#ZZZZZZ";
        var color = line.PlotLine!.LineStyle.Color;

        await Assert.That(color).IsEqualTo(Color.FromHex(Gray));
    }
}
