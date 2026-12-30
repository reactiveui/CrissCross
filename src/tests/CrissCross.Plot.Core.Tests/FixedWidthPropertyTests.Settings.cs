// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using static CrissCross.Plot.Core.Tests.SettingExpect;
using FixedWidth = CrissCross.Plot.AxisLimitManagers.FixedWidth;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>FixedWidth</c>.</summary>
public sealed partial class FixedWidthPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<FixedWidth>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>FixedWidth</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ApplySettings(FixedWidth o, in SettingValues values, List<string> problems) =>
        Expect(problems, "FixedWidth.ExpandFractionY", AsNumber(values), x => o.ExpandFractionY = x, () => o.ExpandFractionY);
}
