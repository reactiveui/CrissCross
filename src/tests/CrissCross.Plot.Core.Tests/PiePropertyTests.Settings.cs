// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using Pie = CrissCross.Plot.Plottables.Pie;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>Pie</c>.</summary>
public sealed partial class PiePropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<Pie>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>Pie</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(Pie o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "Pie.Radius", AsNumber(values), x => o.Radius = x, () => o.Radius);
        Expect(problems, "Pie.ExplodeFraction", AsNumber(values), x => o.ExplodeFraction = x, () => o.ExplodeFraction);
        Expect(problems, "Pie.DonutFraction", AsNumber(values), x => o.DonutFraction = x, () => o.DonutFraction);
        Expect(problems, "Pie.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "Pie.LineColor", Tint(values), x => o.LineColor = x, () => o.LineColor);
        Reach(problems, "Pie.LineColor", Tint(values), () => o.LineStyle.Color);
        Expect(problems, "Pie.LinePattern", Pattern(values), x => o.LinePattern = x, () => o.LinePattern);
        Reach(problems, "Pie.LinePattern", Pattern(values), () => o.LineStyle.Pattern);
        Expect(problems, "Pie.LineWidth", AsSingle(values), x => o.LineWidth = x, () => o.LineWidth);
        Reach(problems, "Pie.LineWidth", AsSingle(values), () => o.LineStyle.Width);
        Expect(problems, "Pie.Padding", AsNumber(values), x => o.Padding = x, () => o.Padding);
        Expect(problems, "Pie.SliceLabelDistance", AsNumber(values), x => o.SliceLabelDistance = x, () => o.SliceLabelDistance);
        Expect(problems, "Pie.ManageAxisLimits", values.Flag, x => o.ManageAxisLimits = x, () => o.ManageAxisLimits);
    }
}
