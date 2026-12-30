// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using Radar = CrissCross.Plot.Plottables.Radar;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>Radar</c>.</summary>
public sealed partial class RadarPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<Radar>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>Radar</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(Radar o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "Radar.ManageAxisLimits", values.Flag, x => o.ManageAxisLimits = x, () => o.ManageAxisLimits);
        Expect(problems, "Radar.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "Radar.IsAxisAboveData", values.Flag, x => o.IsAxisAboveData = x, () => o.IsAxisAboveData);
    }
}
