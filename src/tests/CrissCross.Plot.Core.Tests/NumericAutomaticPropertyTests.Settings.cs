// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using NumericAutomatic = CrissCross.Plot.TickGenerators.NumericAutomatic;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>NumericAutomatic</c>.</summary>
public sealed partial class NumericAutomaticPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<NumericAutomatic>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>NumericAutomatic</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(NumericAutomatic o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "NumericAutomatic.TargetTickCount", (int?)values.Whole, x => o.TargetTickCount = x, () => o.TargetTickCount);
        Expect(problems, "NumericAutomatic.MaxTickCount", values.Whole, x => o.MaxTickCount = x, () => o.MaxTickCount);
        Expect(problems, "NumericAutomatic.IntegerTicksOnly", values.Flag, x => o.IntegerTicksOnly = x, () => o.IntegerTicksOnly);
        Expect(problems, "NumericAutomatic.MinimumTickSpacing", AsSingle(values), x => o.MinimumTickSpacing = x, () => o.MinimumTickSpacing);
        Expect(problems, "NumericAutomatic.TickDensity", AsNumber(values), x => o.TickDensity = x, () => o.TickDensity);
    }
}
