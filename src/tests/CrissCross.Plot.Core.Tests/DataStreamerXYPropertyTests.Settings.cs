// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using DataStreamerXY = CrissCross.Plot.Plottables.DataStreamerXY;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>DataStreamerXY</c>.</summary>
public sealed partial class DataStreamerXYPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<DataStreamerXY>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>DataStreamerXY</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(DataStreamerXY o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "DataStreamerXY.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "DataStreamerXY.LegendText", values.Text, x => o.LegendText = x, () => o.LegendText);
        Expect(problems, "DataStreamerXY.ManageAxisLimits", values.Flag, x => o.ManageAxisLimits = x, () => o.ManageAxisLimits);
        Expect(problems, "DataStreamerXY.LineWidth", AsSingle(values), x => o.LineWidth = x, () => o.LineWidth);
        Reach(problems, "DataStreamerXY.LineWidth", AsSingle(values), () => o.LineStyle.Width);
        Expect(problems, "DataStreamerXY.LinePattern", Pattern(values), x => o.LinePattern = x, () => o.LinePattern);
        Reach(problems, "DataStreamerXY.LinePattern", Pattern(values), () => o.LineStyle.Pattern);
        Expect(problems, "DataStreamerXY.LineColor", Tint(values), x => o.LineColor = x, () => o.LineColor);
        Reach(problems, "DataStreamerXY.LineColor", Tint(values), () => o.LineStyle.Color);
        Expect(problems, "DataStreamerXY.MarkerShape", Member<MarkerShape>(values), x => o.MarkerShape = x, () => o.MarkerShape);
        Reach(problems, "DataStreamerXY.MarkerShape", Member<MarkerShape>(values), () => o.MarkerStyle.Shape);
        Expect(problems, "DataStreamerXY.MarkerSize", AsSingle(values), x => o.MarkerSize = x, () => o.MarkerSize);
        Reach(problems, "DataStreamerXY.MarkerSize", AsSingle(values), () => o.MarkerStyle.Size);
        Expect(problems, "DataStreamerXY.MarkerFillColor", Tint(values), x => o.MarkerFillColor = x, () => o.MarkerFillColor);
        Reach(problems, "DataStreamerXY.MarkerFillColor", Tint(values), () => o.MarkerStyle.FillColor);
        Expect(problems, "DataStreamerXY.MarkerLineColor", Tint(values), x => o.MarkerLineColor = x, () => o.MarkerLineColor);
        Reach(problems, "DataStreamerXY.MarkerLineColor", Tint(values), () => o.MarkerStyle.LineColor);
        Expect(problems, "DataStreamerXY.MarkerColor", Tint(values), x => o.MarkerColor = x, () => o.MarkerColor);
        Reach(problems, "DataStreamerXY.MarkerColor", Tint(values), () => o.MarkerStyle.MarkerColor);
        Expect(problems, "DataStreamerXY.MarkerLineWidth", AsSingle(values), x => o.MarkerLineWidth = x, () => o.MarkerLineWidth);
        Reach(problems, "DataStreamerXY.MarkerLineWidth", AsSingle(values), () => o.MarkerStyle.LineWidth);
        Expect(problems, "DataStreamerXY.Color", Tint(values), x => o.Color = x, () => o.Color);
    }
}
