// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using IsoLines = CrissCross.Plot.Plottables.IsoLines;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>IsoLines</c>.</summary>
public sealed partial class IsoLinesPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<IsoLines>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>IsoLines</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(IsoLines o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "IsoLines.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "IsoLines.RotateLabels", values.Flag, x => o.RotateLabels = x, () => o.RotateLabels);
        Expect(problems, "IsoLines.ExteriorTickLabels", values.Flag, x => o.ExteriorTickLabels = x, () => o.ExteriorTickLabels);
        Expect(problems, "IsoLines.LineWidth", AsSingle(values), x => o.LineWidth = x, () => o.LineWidth);
        Reach(problems, "IsoLines.LineWidth", AsSingle(values), () => o.LineStyle.Width);
        Expect(problems, "IsoLines.LinePattern", Pattern(values), x => o.LinePattern = x, () => o.LinePattern);
        Reach(problems, "IsoLines.LinePattern", Pattern(values), () => o.LineStyle.Pattern);
        Expect(problems, "IsoLines.LineColor", Tint(values), x => o.LineColor = x, () => o.LineColor);
        Reach(problems, "IsoLines.LineColor", Tint(values), () => o.LineStyle.Color);
    }
}
