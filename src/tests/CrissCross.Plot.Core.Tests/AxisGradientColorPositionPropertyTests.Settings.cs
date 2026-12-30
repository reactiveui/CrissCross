// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>AxisGradientColorPosition</c>.</summary>
public sealed class AxisGradientColorPositionPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<AxisGradientColorPosition>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>AxisGradientColorPosition</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(AxisGradientColorPosition o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "AxisGradientColorPosition.Color", Tint(values), x => o.Color = x, () => o.Color);
        Expect(problems, "AxisGradientColorPosition.Position", AsNumber(values), x => o.Position = x, () => o.Position);
    }
}
