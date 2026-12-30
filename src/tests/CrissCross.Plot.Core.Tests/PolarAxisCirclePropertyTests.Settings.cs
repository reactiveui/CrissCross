// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>PolarAxisCircle</c>.</summary>
public sealed partial class PolarAxisCirclePropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<PolarAxisCircle>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>PolarAxisCircle</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(PolarAxisCircle o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "PolarAxisCircle.Radius", AsNumber(values), x => o.Radius = x, () => o.Radius);
        Expect(problems, "PolarAxisCircle.LabelText", values.Text, x => o.LabelText = x, () => o.LabelText);
        Expect(problems, "PolarAxisCircle.LineWidth", AsSingle(values), x => o.LineWidth = x, () => o.LineWidth);
        Reach(problems, "PolarAxisCircle.LineWidth", AsSingle(values), () => o.LineStyle.Width);
        Expect(problems, "PolarAxisCircle.LinePattern", Pattern(values), x => o.LinePattern = x, () => o.LinePattern);
        Reach(problems, "PolarAxisCircle.LinePattern", Pattern(values), () => o.LineStyle.Pattern);
        Expect(problems, "PolarAxisCircle.LineColor", Tint(values), x => o.LineColor = x, () => o.LineColor);
        Reach(problems, "PolarAxisCircle.LineColor", Tint(values), () => o.LineStyle.Color);
    }
}
