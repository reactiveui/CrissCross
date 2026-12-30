// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using InteractiveHorizontalLineSegment = CrissCross.Plot.Plottables.Interactive.InteractiveHorizontalLineSegment;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>InteractiveHorizontalLineSegment</c>.</summary>
public sealed partial class InteractiveHorizontalLineSegmentPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<InteractiveHorizontalLineSegment>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>InteractiveHorizontalLineSegment</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(InteractiveHorizontalLineSegment o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "InteractiveHorizontalLineSegment.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "InteractiveHorizontalLineSegment.HandleLength", AsSingle(values), x => o.HandleLength = x, () => o.HandleLength);
        Expect(problems, "InteractiveHorizontalLineSegment.Y", AsNumber(values), x => o.Y = x, () => o.Y);
        Expect(problems, "InteractiveHorizontalLineSegment.X1", AsNumber(values), x => o.X1 = x, () => o.X1);
        Expect(problems, "InteractiveHorizontalLineSegment.X2", AsNumber(values), x => o.X2 = x, () => o.X2);
    }
}
