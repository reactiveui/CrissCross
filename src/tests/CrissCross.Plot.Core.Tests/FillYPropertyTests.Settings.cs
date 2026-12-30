// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using FillY = CrissCross.Plot.Plottables.FillY;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>FillY</c>.</summary>
public sealed partial class FillYPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<FillY>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>FillY</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(FillY o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "FillY.LegendText", values.Text, x => o.LegendText = x, () => o.LegendText);
        Expect(problems, "FillY.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "FillY.FillColor", Tint(values), x => o.FillColor = x, () => o.FillColor);
        Reach(problems, "FillY.FillColor", Tint(values), () => o.FillStyle.Color);
        Expect(problems, "FillY.FillHatchColor", Tint(values), x => o.FillHatchColor = x, () => o.FillHatchColor);
        Reach(problems, "FillY.FillHatchColor", Tint(values), () => o.FillStyle.HatchColor);
        Expect(problems, "FillY.FillHatch", (IHatch)Hatch(values), x => o.FillHatch = x, () => o.FillHatch);
        Expect(problems, "FillY.LineWidth", AsSingle(values), x => o.LineWidth = x, () => o.LineWidth);
        Reach(problems, "FillY.LineWidth", AsSingle(values), () => o.LineStyle.Width);
        Expect(problems, "FillY.LinePattern", Pattern(values), x => o.LinePattern = x, () => o.LinePattern);
        Reach(problems, "FillY.LinePattern", Pattern(values), () => o.LineStyle.Pattern);
        Expect(problems, "FillY.LineColor", Tint(values), x => o.LineColor = x, () => o.LineColor);
        Reach(problems, "FillY.LineColor", Tint(values), () => o.LineStyle.Color);
        Expect(problems, "FillY.MarkerShape", Member<MarkerShape>(values), x => o.MarkerShape = x, () => o.MarkerShape);
        Reach(problems, "FillY.MarkerShape", Member<MarkerShape>(values), () => o.MarkerStyle.Shape);
        Expect(problems, "FillY.MarkerSize", AsSingle(values), x => o.MarkerSize = x, () => o.MarkerSize);
        Reach(problems, "FillY.MarkerSize", AsSingle(values), () => o.MarkerStyle.Size);
        Expect(problems, "FillY.MarkerFillColor", Tint(values), x => o.MarkerFillColor = x, () => o.MarkerFillColor);
        Reach(problems, "FillY.MarkerFillColor", Tint(values), () => o.MarkerStyle.FillColor);
        Expect(problems, "FillY.MarkerLineColor", Tint(values), x => o.MarkerLineColor = x, () => o.MarkerLineColor);
        Reach(problems, "FillY.MarkerLineColor", Tint(values), () => o.MarkerStyle.LineColor);
        Expect(problems, "FillY.MarkerColor", Tint(values), x => o.MarkerColor = x, () => o.MarkerColor);
        Reach(problems, "FillY.MarkerColor", Tint(values), () => o.MarkerStyle.MarkerColor);
        Expect(problems, "FillY.MarkerLineWidth", AsSingle(values), x => o.MarkerLineWidth = x, () => o.MarkerLineWidth);
        Reach(problems, "FillY.MarkerLineWidth", AsSingle(values), () => o.MarkerStyle.LineWidth);
    }
}
