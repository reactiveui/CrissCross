// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using MouseWheelZoom = CrissCross.Plot.Interactivity.UserActionResponses.MouseWheelZoom;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>MouseWheelZoom</c>.</summary>
public sealed partial class MouseWheelZoomPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<MouseWheelZoom>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>MouseWheelZoom</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(MouseWheelZoom o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "MouseWheelZoom.ZoomAxisUnderMouse", values.Flag, x => o.ZoomAxisUnderMouse = x, () => o.ZoomAxisUnderMouse);
        Expect(problems, "MouseWheelZoom.LockParallelAxes", values.Flag, x => o.LockParallelAxes = x, () => o.LockParallelAxes);
        Expect(problems, "MouseWheelZoom.ZoomFraction", AsNumber(values), x => o.ZoomFraction = x, () => o.ZoomFraction);
    }
}
