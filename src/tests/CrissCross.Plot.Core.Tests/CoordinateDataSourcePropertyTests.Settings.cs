// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using CoordinateDataSource = CrissCross.Plot.DataSources.CoordinateDataSource;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>CoordinateDataSource</c>.</summary>
public sealed partial class CoordinateDataSourcePropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<CoordinateDataSource>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>CoordinateDataSource</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(CoordinateDataSource o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "CoordinateDataSource.XOffset", AsNumber(values), x => o.XOffset = x, () => o.XOffset);
        Expect(problems, "CoordinateDataSource.YOffset", AsNumber(values), x => o.YOffset = x, () => o.YOffset);
        Expect(problems, "CoordinateDataSource.XScale", AsNumber(values), x => o.XScale = x, () => o.XScale);
        Expect(problems, "CoordinateDataSource.YScale", AsNumber(values), x => o.YScale = x, () => o.YScale);
        Expect(problems, "CoordinateDataSource.MinRenderIndex", values.Whole, x => o.MinRenderIndex = x, () => o.MinRenderIndex);
        Expect(problems, "CoordinateDataSource.MaxRenderIndex", values.Whole, x => o.MaxRenderIndex = x, () => o.MaxRenderIndex);
    }
}
