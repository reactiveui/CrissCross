// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using SmithChartAxis = CrissCross.Plot.Plottables.SmithChartAxis;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>SmithChartAxis</c>.</summary>
public sealed partial class SmithChartAxisPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<SmithChartAxis>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>SmithChartAxis</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(SmithChartAxis o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "SmithChartAxis.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "SmithChartAxis.ManageAxisLimits", values.Flag, x => o.ManageAxisLimits = x, () => o.ManageAxisLimits);
        Expect(problems, "SmithChartAxis.LabelPaddingFraction", AsNumber(values), x => o.LabelPaddingFraction = x, () => o.LabelPaddingFraction);
    }
}
