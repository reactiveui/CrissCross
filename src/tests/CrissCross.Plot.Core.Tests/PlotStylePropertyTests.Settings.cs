// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>PlotStyle</c>.</summary>
public sealed partial class PlotStylePropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<PlotStyle>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>PlotStyle</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(PlotStyle o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "PlotStyle.FigureBackgroundColor", (Color?)Tint(values), x => o.FigureBackgroundColor = x, () => o.FigureBackgroundColor);
        Expect(problems, "PlotStyle.DataBackgroundColor", (Color?)Tint(values), x => o.DataBackgroundColor = x, () => o.DataBackgroundColor);
        Expect(problems, "PlotStyle.AxisColor", (Color?)Tint(values), x => o.AxisColor = x, () => o.AxisColor);
        Expect(problems, "PlotStyle.GridMajorLineColor", (Color?)Tint(values), x => o.GridMajorLineColor = x, () => o.GridMajorLineColor);
        Expect(problems, "PlotStyle.LegendBackgroundColor", (Color?)Tint(values), x => o.LegendBackgroundColor = x, () => o.LegendBackgroundColor);
        Expect(problems, "PlotStyle.LegendFontColor", (Color?)Tint(values), x => o.LegendFontColor = x, () => o.LegendFontColor);
        Expect(problems, "PlotStyle.LegendOutlineColor", (Color?)Tint(values), x => o.LegendOutlineColor = x, () => o.LegendOutlineColor);
    }
}
