// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using LollipopPlot = CrissCross.Plot.Plottables.LollipopPlot;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>LollipopPlot</c>.</summary>
public sealed partial class LollipopPlotPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<LollipopPlot>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>LollipopPlot</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(LollipopPlot o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "LollipopPlot.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "LollipopPlot.LegendText", values.Text, x => o.LegendText = x, () => o.LegendText);
        Expect(problems, "LollipopPlot.LineWidth", AsSingle(values), x => o.LineWidth = x, () => o.LineWidth);
        Reach(problems, "LollipopPlot.LineWidth", AsSingle(values), () => o.LineStyle.Width);
        Expect(problems, "LollipopPlot.LinePattern", Pattern(values), x => o.LinePattern = x, () => o.LinePattern);
        Reach(problems, "LollipopPlot.LinePattern", Pattern(values), () => o.LineStyle.Pattern);
        Expect(problems, "LollipopPlot.LineColor", Tint(values), x => o.LineColor = x, () => o.LineColor);
        Reach(problems, "LollipopPlot.LineColor", Tint(values), () => o.LineStyle.Color);
        Expect(problems, "LollipopPlot.MarkerShape", Member<MarkerShape>(values), x => o.MarkerShape = x, () => o.MarkerShape);
        Reach(problems, "LollipopPlot.MarkerShape", Member<MarkerShape>(values), () => o.MarkerStyle.Shape);
        Expect(problems, "LollipopPlot.MarkerSize", AsSingle(values), x => o.MarkerSize = x, () => o.MarkerSize);
        Reach(problems, "LollipopPlot.MarkerSize", AsSingle(values), () => o.MarkerStyle.Size);
        Expect(problems, "LollipopPlot.MarkerFillColor", Tint(values), x => o.MarkerFillColor = x, () => o.MarkerFillColor);
        Reach(problems, "LollipopPlot.MarkerFillColor", Tint(values), () => o.MarkerStyle.FillColor);
        Expect(problems, "LollipopPlot.MarkerLineColor", Tint(values), x => o.MarkerLineColor = x, () => o.MarkerLineColor);
        Reach(problems, "LollipopPlot.MarkerLineColor", Tint(values), () => o.MarkerStyle.LineColor);
        Expect(problems, "LollipopPlot.MarkerColor", Tint(values), x => o.MarkerColor = x, () => o.MarkerColor);
        Reach(problems, "LollipopPlot.MarkerColor", Tint(values), () => o.MarkerStyle.MarkerColor);
        Expect(problems, "LollipopPlot.MarkerLineWidth", AsSingle(values), x => o.MarkerLineWidth = x, () => o.MarkerLineWidth);
        Reach(problems, "LollipopPlot.MarkerLineWidth", AsSingle(values), () => o.MarkerStyle.LineWidth);
        Expect(problems, "LollipopPlot.Color", Tint(values), x => o.Color = x, () => o.Color);
        Expect(problems, "LollipopPlot.Orientation", Member<Orientation>(values), x => o.Orientation = x, () => o.Orientation);
        Expect(problems, "LollipopPlot.BaseValue", AsNumber(values), x => o.BaseValue = x, () => o.BaseValue);
    }
}
