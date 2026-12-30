// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using DataStreamerSource = CrissCross.Plot.DataSources.DataStreamerSource;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>DataStreamerSource</c>.</summary>
public sealed partial class DataStreamerSourcePropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<DataStreamerSource>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>DataStreamerSource</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(DataStreamerSource o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "DataStreamerSource.CountTotalOnLastRender", values.Whole, x => o.CountTotalOnLastRender = x, () => o.CountTotalOnLastRender);
        Expect(problems, "DataStreamerSource.OffsetX", AsNumber(values), x => o.OffsetX = x, () => o.OffsetX);
        Expect(problems, "DataStreamerSource.OffsetY", AsNumber(values), x => o.OffsetY = x, () => o.OffsetY);
        Expect(problems, "DataStreamerSource.SamplePeriod", AsNumber(values), x => o.SamplePeriod = x, () => o.SamplePeriod);
    }
}
