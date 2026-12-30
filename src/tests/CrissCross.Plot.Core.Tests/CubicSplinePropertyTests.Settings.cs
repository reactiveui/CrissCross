// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using static CrissCross.Plot.Core.Tests.SettingExpect;
using CubicSpline = CrissCross.Plot.PathStrategies.CubicSpline;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>CubicSpline</c>.</summary>
public sealed partial class CubicSplinePropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<CubicSpline>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>CubicSpline</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ApplySettings(CubicSpline o, in SettingValues values, List<string> problems) =>
        Expect(problems, "CubicSpline.Tension", AsNumber(values), x => o.Tension = x, () => o.Tension);
}
