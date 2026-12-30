// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using InteractiveVerticalLineSegment = CrissCross.Plot.Plottables.Interactive.InteractiveVerticalLineSegment;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>InteractiveVerticalLineSegment</c>.</summary>
public sealed partial class InteractiveVerticalLineSegmentPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<InteractiveVerticalLineSegment>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>InteractiveVerticalLineSegment</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(InteractiveVerticalLineSegment o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "InteractiveVerticalLineSegment.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "InteractiveVerticalLineSegment.HandleLength", AsSingle(values), x => o.HandleLength = x, () => o.HandleLength);
        Expect(problems, "InteractiveVerticalLineSegment.X", AsNumber(values), x => o.X = x, () => o.X);
        Expect(problems, "InteractiveVerticalLineSegment.Y1", AsNumber(values), x => o.Y1 = x, () => o.Y1);
        Expect(problems, "InteractiveVerticalLineSegment.Y2", AsNumber(values), x => o.Y2 = x, () => o.Y2);
    }
}
