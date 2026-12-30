// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using BarPlot = CrissCross.Plot.Plottables.BarPlot;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>BarPlot</c>.</summary>
public sealed partial class BarPlotPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<BarPlot>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>BarPlot</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(BarPlot o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "BarPlot.LegendText", values.Text, x => o.LegendText = x, () => o.LegendText);
        Expect(problems, "BarPlot.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "BarPlot.LabelsOnTop", values.Flag, x => o.LabelsOnTop = x, () => o.LabelsOnTop);
        Expect(problems, "BarPlot.ValueLabel", values.Text, x => o.ValueLabel = x, () => o.ValueLabel);
        Expect(problems, "BarPlot.Color", Tint(values), x => o.Color = x, () => o.Color);
        Expect(problems, "BarPlot.Horizontal", values.Flag, x => o.Horizontal = x, () => o.Horizontal);
    }
}
