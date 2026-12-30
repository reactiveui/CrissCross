// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using ZoomRectangle = CrissCross.Plot.Plottables.ZoomRectangle;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>ZoomRectangle</c>.</summary>
public sealed partial class ZoomRectanglePropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<ZoomRectangle>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>ZoomRectangle</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(ZoomRectangle o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "ZoomRectangle.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "ZoomRectangle.HorizontalSpan", values.Flag, x => o.HorizontalSpan = x, () => o.HorizontalSpan);
        Expect(problems, "ZoomRectangle.VerticalSpan", values.Flag, x => o.VerticalSpan = x, () => o.VerticalSpan);
    }
}
