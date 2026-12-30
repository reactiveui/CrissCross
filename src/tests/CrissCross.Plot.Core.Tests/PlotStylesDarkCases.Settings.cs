// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using PlotStylesDark = CrissCross.Plot.PlotStyles.Dark;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>PlotStylesDark</c>.</summary>
internal static class PlotStylesDarkCases
{
    /// <summary>Sets every setting of <c>PlotStylesDark</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(PlotStylesDark o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "Dark.FigureBackgroundColor", (Color?)Tint(values), x => o.FigureBackgroundColor = x, () => o.FigureBackgroundColor);
        Expect(problems, "Dark.DataBackgroundColor", (Color?)Tint(values), x => o.DataBackgroundColor = x, () => o.DataBackgroundColor);
        Expect(problems, "Dark.AxisColor", (Color?)Tint(values), x => o.AxisColor = x, () => o.AxisColor);
        Expect(problems, "Dark.GridMajorLineColor", (Color?)Tint(values), x => o.GridMajorLineColor = x, () => o.GridMajorLineColor);
        Expect(problems, "Dark.LegendBackgroundColor", (Color?)Tint(values), x => o.LegendBackgroundColor = x, () => o.LegendBackgroundColor);
        Expect(problems, "Dark.LegendFontColor", (Color?)Tint(values), x => o.LegendFontColor = x, () => o.LegendFontColor);
        Expect(problems, "Dark.LegendOutlineColor", (Color?)Tint(values), x => o.LegendOutlineColor = x, () => o.LegendOutlineColor);
    }
}
