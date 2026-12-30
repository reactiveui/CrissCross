// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using LockedHorizontal = CrissCross.Plot.AxisRules.LockedHorizontal;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>LockedHorizontal</c>.</summary>
public sealed partial class LockedHorizontalPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<LockedHorizontal>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>LockedHorizontal</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(LockedHorizontal o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "LockedHorizontal.XMin", AsNumber(values), x => o.XMin = x, () => o.XMin);
        Expect(problems, "LockedHorizontal.XMax", AsNumber(values), x => o.XMax = x, () => o.XMax);
    }
}
