// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using Coxcomb = CrissCross.Plot.Plottables.Coxcomb;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>Coxcomb</c>.</summary>
public sealed partial class CoxcombPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<Coxcomb>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>Coxcomb</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(Coxcomb o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "Coxcomb.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "Coxcomb.LineColor", Tint(values), x => o.LineColor = x, () => o.LineColor);
        Reach(problems, "Coxcomb.LineColor", Tint(values), () => o.LineStyle.Color);
        Expect(problems, "Coxcomb.LinePattern", Pattern(values), x => o.LinePattern = x, () => o.LinePattern);
        Reach(problems, "Coxcomb.LinePattern", Pattern(values), () => o.LineStyle.Pattern);
        Expect(problems, "Coxcomb.LineWidth", AsSingle(values), x => o.LineWidth = x, () => o.LineWidth);
        Reach(problems, "Coxcomb.LineWidth", AsSingle(values), () => o.LineStyle.Width);
        Expect(problems, "Coxcomb.Padding", AsNumber(values), x => o.Padding = x, () => o.Padding);
        Expect(problems, "Coxcomb.SliceLabelDistance", AsNumber(values), x => o.SliceLabelDistance = x, () => o.SliceLabelDistance);
        Expect(problems, "Coxcomb.ManageAxisLimits", values.Flag, x => o.ManageAxisLimits = x, () => o.ManageAxisLimits);
    }
}
