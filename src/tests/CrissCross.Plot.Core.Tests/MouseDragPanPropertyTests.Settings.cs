// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using MouseDragPan = CrissCross.Plot.Interactivity.UserActionResponses.MouseDragPan;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>MouseDragPan</c>.</summary>
public sealed partial class MouseDragPanPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<MouseDragPan>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>MouseDragPan</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(MouseDragPan o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "MouseDragPan.LockY", values.Flag, x => o.LockY = x, () => o.LockY);
        Expect(problems, "MouseDragPan.LockX", values.Flag, x => o.LockX = x, () => o.LockX);
        Expect(problems, "MouseDragPan.ChangeOpposingAxesTogether", values.Flag, x => o.ChangeOpposingAxesTogether = x, () => o.ChangeOpposingAxesTogether);
    }
}
