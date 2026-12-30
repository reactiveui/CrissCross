// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using ContourLines = CrissCross.Plot.Plottables.ContourLines;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>ContourLines</c>.</summary>
public sealed partial class ContourLinesPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<ContourLines>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>ContourLines</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(ContourLines o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "ContourLines.ContourLineCount", values.Whole, x => o.ContourLineCount = x, () => o.ContourLineCount);
        Expect(problems, "ContourLines.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "ContourLines.LineWidth", AsSingle(values), x => o.LineWidth = x, () => o.LineWidth);
        Reach(problems, "ContourLines.LineWidth", AsSingle(values), () => o.LineStyle.Width);
        Expect(problems, "ContourLines.LinePattern", Pattern(values), x => o.LinePattern = x, () => o.LinePattern);
        Reach(problems, "ContourLines.LinePattern", Pattern(values), () => o.LineStyle.Pattern);
        Expect(problems, "ContourLines.LineColor", Tint(values), x => o.LineColor = x, () => o.LineColor);
        Reach(problems, "ContourLines.LineColor", Tint(values), () => o.LineStyle.Color);
    }
}
