// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using RealTick = CrissCross.Plot.Plottables.SmithChartAxis.RealTick;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>RealTick</c>.</summary>
public sealed partial class RealTickPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<RealTick>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>RealTick</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(RealTick o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "RealTick.Re", AsNumber(values), x => o.Re = x, () => o.Re);
        Expect(problems, "RealTick.Radius", AsNumber(values), x => o.Radius = x, () => o.Radius);
        Expect(problems, "RealTick.LabelText", values.Text, x => o.LabelText = x, () => o.LabelText);
        Expect(problems, "RealTick.LineWidth", AsSingle(values), x => o.LineWidth = x, () => o.LineWidth);
        Reach(problems, "RealTick.LineWidth", AsSingle(values), () => o.LineStyle.Width);
        Expect(problems, "RealTick.LinePattern", Pattern(values), x => o.LinePattern = x, () => o.LinePattern);
        Reach(problems, "RealTick.LinePattern", Pattern(values), () => o.LineStyle.Pattern);
        Expect(problems, "RealTick.LineColor", Tint(values), x => o.LineColor = x, () => o.LineColor);
        Reach(problems, "RealTick.LineColor", Tint(values), () => o.LineStyle.Color);
    }
}
