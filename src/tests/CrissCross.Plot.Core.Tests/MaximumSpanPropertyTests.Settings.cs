// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using MaximumSpan = CrissCross.Plot.AxisRules.MaximumSpan;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>MaximumSpan</c>.</summary>
public sealed partial class MaximumSpanPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<MaximumSpan>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>MaximumSpan</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(MaximumSpan o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "MaximumSpan.XSpan", AsNumber(values), x => o.XSpan = x, () => o.XSpan);
        Expect(problems, "MaximumSpan.YSpan", AsNumber(values), x => o.YSpan = x, () => o.YSpan);
    }
}
