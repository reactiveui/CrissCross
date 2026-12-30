// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using Polygon = CrissCross.Plot.Plottables.Polygon;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>Polygon</c>.</summary>
public sealed partial class PolygonPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<Polygon>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>Polygon</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(Polygon o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "Polygon.LegendText", values.Text, x => o.LegendText = x, () => o.LegendText);
        Expect(problems, "Polygon.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "Polygon.LineWidth", AsSingle(values), x => o.LineWidth = x, () => o.LineWidth);
        Reach(problems, "Polygon.LineWidth", AsSingle(values), () => o.LineStyle.Width);
        Expect(problems, "Polygon.LinePattern", Pattern(values), x => o.LinePattern = x, () => o.LinePattern);
        Reach(problems, "Polygon.LinePattern", Pattern(values), () => o.LineStyle.Pattern);
        Expect(problems, "Polygon.LineColor", Tint(values), x => o.LineColor = x, () => o.LineColor);
        Reach(problems, "Polygon.LineColor", Tint(values), () => o.LineStyle.Color);
        Expect(problems, "Polygon.FillColor", Tint(values), x => o.FillColor = x, () => o.FillColor);
        Reach(problems, "Polygon.FillColor", Tint(values), () => o.FillStyle.Color);
        Expect(problems, "Polygon.FillHatchColor", Tint(values), x => o.FillHatchColor = x, () => o.FillHatchColor);
        Reach(problems, "Polygon.FillHatchColor", Tint(values), () => o.FillStyle.HatchColor);
        Expect(problems, "Polygon.FillHatch", (IHatch)Hatch(values), x => o.FillHatch = x, () => o.FillHatch);
        Expect(problems, "Polygon.MarkerShape", Member<MarkerShape>(values), x => o.MarkerShape = x, () => o.MarkerShape);
        Reach(problems, "Polygon.MarkerShape", Member<MarkerShape>(values), () => o.MarkerStyle.Shape);
        Expect(problems, "Polygon.MarkerSize", AsSingle(values), x => o.MarkerSize = x, () => o.MarkerSize);
        Reach(problems, "Polygon.MarkerSize", AsSingle(values), () => o.MarkerStyle.Size);
        Expect(problems, "Polygon.MarkerFillColor", Tint(values), x => o.MarkerFillColor = x, () => o.MarkerFillColor);
        Reach(problems, "Polygon.MarkerFillColor", Tint(values), () => o.MarkerStyle.FillColor);
        Expect(problems, "Polygon.MarkerLineColor", Tint(values), x => o.MarkerLineColor = x, () => o.MarkerLineColor);
        Reach(problems, "Polygon.MarkerLineColor", Tint(values), () => o.MarkerStyle.LineColor);
        Expect(problems, "Polygon.MarkerColor", Tint(values), x => o.MarkerColor = x, () => o.MarkerColor);
        Reach(problems, "Polygon.MarkerColor", Tint(values), () => o.MarkerStyle.MarkerColor);
        Expect(problems, "Polygon.MarkerLineWidth", AsSingle(values), x => o.MarkerLineWidth = x, () => o.MarkerLineWidth);
        Reach(problems, "Polygon.MarkerLineWidth", AsSingle(values), () => o.MarkerStyle.LineWidth);
    }
}
