// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using ImaginaryTick = CrissCross.Plot.Plottables.SmithChartAxis.ImaginaryTick;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>ImaginaryTick</c>.</summary>
public sealed partial class ImaginaryTickPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<ImaginaryTick>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>ImaginaryTick</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(ImaginaryTick o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "ImaginaryTick.Lm", AsNumber(values), x => o.Lm = x, () => o.Lm);
        Expect(problems, "ImaginaryTick.Radius", AsNumber(values), x => o.Radius = x, () => o.Radius);
        Expect(problems, "ImaginaryTick.LabelText", values.Text, x => o.LabelText = x, () => o.LabelText);
        Expect(problems, "ImaginaryTick.LineWidth", AsSingle(values), x => o.LineWidth = x, () => o.LineWidth);
        Reach(problems, "ImaginaryTick.LineWidth", AsSingle(values), () => o.LineStyle.Width);
        Expect(problems, "ImaginaryTick.LinePattern", Pattern(values), x => o.LinePattern = x, () => o.LinePattern);
        Reach(problems, "ImaginaryTick.LinePattern", Pattern(values), () => o.LineStyle.Pattern);
        Expect(problems, "ImaginaryTick.LineColor", Tint(values), x => o.LineColor = x, () => o.LineColor);
        Reach(problems, "ImaginaryTick.LineColor", Tint(values), () => o.LineStyle.Color);
    }
}
