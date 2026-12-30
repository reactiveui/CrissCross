// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using LinePlot = CrissCross.Plot.Plottables.LinePlot;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>LinePlot</c>.</summary>
public sealed partial class LinePlotPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<LinePlot>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>LinePlot</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(LinePlot o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "LinePlot.MarkerShape", Member<MarkerShape>(values), x => o.MarkerShape = x, () => o.MarkerShape);
        Reach(problems, "LinePlot.MarkerShape", Member<MarkerShape>(values), () => o.MarkerStyle.Shape);
        Expect(problems, "LinePlot.MarkerSize", AsSingle(values), x => o.MarkerSize = x, () => o.MarkerSize);
        Reach(problems, "LinePlot.MarkerSize", AsSingle(values), () => o.MarkerStyle.Size);
        Expect(problems, "LinePlot.MarkerFillColor", Tint(values), x => o.MarkerFillColor = x, () => o.MarkerFillColor);
        Reach(problems, "LinePlot.MarkerFillColor", Tint(values), () => o.MarkerStyle.FillColor);
        Expect(problems, "LinePlot.MarkerLineColor", Tint(values), x => o.MarkerLineColor = x, () => o.MarkerLineColor);
        Reach(problems, "LinePlot.MarkerLineColor", Tint(values), () => o.MarkerStyle.LineColor);
        Expect(problems, "LinePlot.MarkerColor", Tint(values), x => o.MarkerColor = x, () => o.MarkerColor);
        Reach(problems, "LinePlot.MarkerColor", Tint(values), () => o.MarkerStyle.MarkerColor);
        Expect(problems, "LinePlot.MarkerLineWidth", AsSingle(values), x => o.MarkerLineWidth = x, () => o.MarkerLineWidth);
        Reach(problems, "LinePlot.MarkerLineWidth", AsSingle(values), () => o.MarkerStyle.LineWidth);
        Expect(problems, "LinePlot.LegendText", values.Text, x => o.LegendText = x, () => o.LegendText);
        Expect(problems, "LinePlot.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "LinePlot.LineWidth", AsSingle(values), x => o.LineWidth = x, () => o.LineWidth);
        Reach(problems, "LinePlot.LineWidth", AsSingle(values), () => o.LineStyle.Width);
        Expect(problems, "LinePlot.LinePattern", Pattern(values), x => o.LinePattern = x, () => o.LinePattern);
        Reach(problems, "LinePlot.LinePattern", Pattern(values), () => o.LineStyle.Pattern);
        Expect(problems, "LinePlot.LineColor", Tint(values), x => o.LineColor = x, () => o.LineColor);
        Reach(problems, "LinePlot.LineColor", Tint(values), () => o.LineStyle.Color);
        Expect(problems, "LinePlot.LineOnTop", values.Flag, x => o.LineOnTop = x, () => o.LineOnTop);
        Expect(problems, "LinePlot.MarkersOnTop", values.Flag, x => o.MarkersOnTop = x, () => o.MarkersOnTop);
        Expect(problems, "LinePlot.Color", Tint(values), x => o.Color = x, () => o.Color);
    }
}
