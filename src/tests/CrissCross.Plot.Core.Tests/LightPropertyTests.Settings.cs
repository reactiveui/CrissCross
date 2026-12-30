// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using Light = CrissCross.Plot.PlotStyles.Light;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>Light</c>.</summary>
public sealed partial class LightPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<Light>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>Light</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(Light o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "Light.FigureBackgroundColor", (Color?)Tint(values), x => o.FigureBackgroundColor = x, () => o.FigureBackgroundColor);
        Expect(problems, "Light.DataBackgroundColor", (Color?)Tint(values), x => o.DataBackgroundColor = x, () => o.DataBackgroundColor);
        Expect(problems, "Light.AxisColor", (Color?)Tint(values), x => o.AxisColor = x, () => o.AxisColor);
        Expect(problems, "Light.GridMajorLineColor", (Color?)Tint(values), x => o.GridMajorLineColor = x, () => o.GridMajorLineColor);
        Expect(problems, "Light.LegendBackgroundColor", (Color?)Tint(values), x => o.LegendBackgroundColor = x, () => o.LegendBackgroundColor);
        Expect(problems, "Light.LegendFontColor", (Color?)Tint(values), x => o.LegendFontColor = x, () => o.LegendFontColor);
        Expect(problems, "Light.LegendOutlineColor", (Color?)Tint(values), x => o.LegendOutlineColor = x, () => o.LegendOutlineColor);
    }
}
