// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>AxisSpanUnderMouse</c>.</summary>
public sealed partial class AxisSpanUnderMousePropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<AxisSpanUnderMouse>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>AxisSpanUnderMouse</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(AxisSpanUnderMouse o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "AxisSpanUnderMouse.ResizeEdge1", values.Flag, x => o.ResizeEdge1 = x, () => o.ResizeEdge1);
        Expect(problems, "AxisSpanUnderMouse.ResizeEdge2", values.Flag, x => o.ResizeEdge2 = x, () => o.ResizeEdge2);
    }
}
