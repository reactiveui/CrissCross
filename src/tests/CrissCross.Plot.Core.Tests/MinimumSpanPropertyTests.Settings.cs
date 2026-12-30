// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using MinimumSpan = CrissCross.Plot.AxisRules.MinimumSpan;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>MinimumSpan</c>.</summary>
public sealed class MinimumSpanPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<MinimumSpan>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>MinimumSpan</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(MinimumSpan o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "MinimumSpan.XSpan", AsNumber(values), x => o.XSpan = x, () => o.XSpan);
        Expect(problems, "MinimumSpan.YSpan", AsNumber(values), x => o.YSpan = x, () => o.YSpan);
    }
}
