// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using ScatterSourceCoordinatesArray = CrissCross.Plot.DataSources.ScatterSourceCoordinatesArray;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>ScatterSourceCoordinatesArray</c>.</summary>
public sealed partial class ScatterSourceCoordinatesArrayPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<ScatterSourceCoordinatesArray>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>ScatterSourceCoordinatesArray</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(ScatterSourceCoordinatesArray o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "ScatterSourceCoordinatesArray.MinRenderIndex", values.Whole, x => o.MinRenderIndex = x, () => o.MinRenderIndex);
        Expect(problems, "ScatterSourceCoordinatesArray.MaxRenderIndex", values.Whole, x => o.MaxRenderIndex = x, () => o.MaxRenderIndex);
    }
}
