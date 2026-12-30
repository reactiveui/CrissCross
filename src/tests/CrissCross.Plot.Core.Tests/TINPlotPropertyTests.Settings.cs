// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using TINPlot = CrissCross.Plot.Plottables.TINPlot;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>TINPlot</c>.</summary>
public sealed partial class TINPlotPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<TINPlot>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>TINPlot</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(TINPlot o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "TINPlot.LegendText", values.Text, x => o.LegendText = x, () => o.LegendText);
        Expect(problems, "TINPlot.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "TINPlot.ContourLineInterval", AsNumber(values), x => o.ContourLineInterval = x, () => o.ContourLineInterval);
    }
}
