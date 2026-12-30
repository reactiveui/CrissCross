// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using DataLogger = CrissCross.Plot.Plottables.DataLogger;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>DataLogger</c>.</summary>
public sealed partial class DataLoggerPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<DataLogger>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>DataLogger</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(DataLogger o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "DataLogger.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "DataLogger.Rotated", values.Flag, x => o.Rotated = x, () => o.Rotated);
        Expect(problems, "DataLogger.LineWidth", AsSingle(values), x => o.LineWidth = x, () => o.LineWidth);
        Reach(problems, "DataLogger.LineWidth", AsSingle(values), () => o.LineStyle.Width);
        Expect(problems, "DataLogger.LinePattern", Pattern(values), x => o.LinePattern = x, () => o.LinePattern);
        Reach(problems, "DataLogger.LinePattern", Pattern(values), () => o.LineStyle.Pattern);
        Expect(problems, "DataLogger.LineColor", Tint(values), x => o.LineColor = x, () => o.LineColor);
        Reach(problems, "DataLogger.LineColor", Tint(values), () => o.LineStyle.Color);
        Expect(problems, "DataLogger.MarkerShape", Member<MarkerShape>(values), x => o.MarkerShape = x, () => o.MarkerShape);
        Reach(problems, "DataLogger.MarkerShape", Member<MarkerShape>(values), () => o.MarkerStyle.Shape);
        Expect(problems, "DataLogger.MarkerSize", AsSingle(values), x => o.MarkerSize = x, () => o.MarkerSize);
        Reach(problems, "DataLogger.MarkerSize", AsSingle(values), () => o.MarkerStyle.Size);
        Expect(problems, "DataLogger.MarkerFillColor", Tint(values), x => o.MarkerFillColor = x, () => o.MarkerFillColor);
        Reach(problems, "DataLogger.MarkerFillColor", Tint(values), () => o.MarkerStyle.FillColor);
        Expect(problems, "DataLogger.MarkerLineColor", Tint(values), x => o.MarkerLineColor = x, () => o.MarkerLineColor);
        Reach(problems, "DataLogger.MarkerLineColor", Tint(values), () => o.MarkerStyle.LineColor);
        Expect(problems, "DataLogger.MarkerColor", Tint(values), x => o.MarkerColor = x, () => o.MarkerColor);
        Reach(problems, "DataLogger.MarkerColor", Tint(values), () => o.MarkerStyle.MarkerColor);
        Expect(problems, "DataLogger.MarkerLineWidth", AsSingle(values), x => o.MarkerLineWidth = x, () => o.MarkerLineWidth);
        Reach(problems, "DataLogger.MarkerLineWidth", AsSingle(values), () => o.MarkerStyle.LineWidth);
        Expect(problems, "DataLogger.InvertX", values.Flag, x => o.InvertX = x, () => o.InvertX);
        Expect(problems, "DataLogger.InvertY", values.Flag, x => o.InvertY = x, () => o.InvertY);
        Expect(problems, "DataLogger.ConnectStyle", Member<ConnectStyle>(values), x => o.ConnectStyle = x, () => o.ConnectStyle);
        Expect(problems, "DataLogger.Color", Tint(values), x => o.Color = x, () => o.Color);
        Expect(problems, "DataLogger.Period", AsNumber(values), x => o.Period = x, () => o.Period);
        Expect(problems, "DataLogger.LegendText", values.Text, x => o.LegendText = x, () => o.LegendText);
        Expect(problems, "DataLogger.ManageAxisLimits", values.Flag, x => o.ManageAxisLimits = x, () => o.ManageAxisLimits);
    }
}
