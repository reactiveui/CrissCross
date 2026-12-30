// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using MouseDragZoom = CrissCross.Plot.Interactivity.UserActionResponses.MouseDragZoom;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>MouseDragZoom</c>.</summary>
public sealed partial class MouseDragZoomPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<MouseDragZoom>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>MouseDragZoom</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(MouseDragZoom o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "MouseDragZoom.LockY", values.Flag, x => o.LockY = x, () => o.LockY);
        Expect(problems, "MouseDragZoom.LockX", values.Flag, x => o.LockX = x, () => o.LockX);
        Expect(problems, "MouseDragZoom.SensitivityX", AsNumber(values), x => o.SensitivityX = x, () => o.SensitivityX);
        Expect(problems, "MouseDragZoom.SensitivityY", AsNumber(values), x => o.SensitivityY = x, () => o.SensitivityY);
        Expect(problems, "MouseDragZoom.ChangeOpposingAxesTogether", values.Flag, x => o.ChangeOpposingAxesTogether = x, () => o.ChangeOpposingAxesTogether);
    }
}
