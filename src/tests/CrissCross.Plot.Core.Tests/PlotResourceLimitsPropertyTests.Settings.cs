// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>PlotResourceLimits</c>.</summary>
public sealed partial class PlotResourceLimitsPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<PlotResourceLimits>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>PlotResourceLimits</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(PlotResourceLimits o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "PlotResourceLimits.MaximumHistogramBins", values.Whole, x => Deprecated.SetPlotResourceLimitsMaximumHistogramBins(o, x), () => o.MaximumHistogramBins);
        Expect(problems, "PlotResourceLimits.MaximumContourLevels", values.Whole, x => Deprecated.SetPlotResourceLimitsMaximumContourLevels(o, x), () => o.MaximumContourLevels);
        Expect(problems, "PlotResourceLimits.MaximumRangeValues", values.Whole, x => Deprecated.SetPlotResourceLimitsMaximumRangeValues(o, x), () => o.MaximumRangeValues);
        Expect(problems, "PlotResourceLimits.MaximumMinorTicks", values.Whole, x => Deprecated.SetPlotResourceLimitsMaximumMinorTicks(o, x), () => o.MaximumMinorTicks);
        Expect(problems, "PlotResourceLimits.MaximumImagePixels", values.Whole, x => Deprecated.SetPlotResourceLimitsMaximumImagePixels(o, x), () => o.MaximumImagePixels);
        Expect(problems, "PlotResourceLimits.MaximumCachedTypefaces", values.Whole, x => Deprecated.SetPlotResourceLimitsMaximumCachedTypefaces(o, x), () => o.MaximumCachedTypefaces);
    }
}
