// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using FunctionPlot = CrissCross.Plot.Plottables.FunctionPlot;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>FunctionPlot</c>.</summary>
public sealed partial class FunctionPlotPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<FunctionPlot>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>FunctionPlot</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(FunctionPlot o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "FunctionPlot.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "FunctionPlot.LegendText", values.Text, x => o.LegendText = x, () => o.LegendText);
        Expect(problems, "FunctionPlot.LineWidth", AsSingle(values), x => o.LineWidth = x, () => o.LineWidth);
        Reach(problems, "FunctionPlot.LineWidth", AsSingle(values), () => o.LineStyle.Width);
        Expect(problems, "FunctionPlot.LinePattern", Pattern(values), x => o.LinePattern = x, () => o.LinePattern);
        Reach(problems, "FunctionPlot.LinePattern", Pattern(values), () => o.LineStyle.Pattern);
        Expect(problems, "FunctionPlot.LineColor", Tint(values), x => o.LineColor = x, () => o.LineColor);
        Reach(problems, "FunctionPlot.LineColor", Tint(values), () => o.LineStyle.Color);
        Expect(problems, "FunctionPlot.MinX", AsNumber(values), x => o.MinX = x, () => o.MinX);
        Expect(problems, "FunctionPlot.MaxX", AsNumber(values), x => o.MaxX = x, () => o.MaxX);
    }
}
