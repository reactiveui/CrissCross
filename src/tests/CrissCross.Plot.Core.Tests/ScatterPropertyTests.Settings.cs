// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using Scatter = CrissCross.Plot.Plottables.Scatter;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>Scatter</c>.</summary>
public sealed partial class ScatterPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<Scatter>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>Scatter</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(Scatter o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "Scatter.ConnectStyle", Member<ConnectStyle>(values), x => o.ConnectStyle = x, () => o.ConnectStyle);
        Expect(problems, "Scatter.LegendText", values.Text, x => o.LegendText = x, () => o.LegendText);
        Expect(problems, "Scatter.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "Scatter.LineWidth", AsSingle(values), x => o.LineWidth = x, () => o.LineWidth);
        Reach(problems, "Scatter.LineWidth", AsSingle(values), () => o.LineStyle.Width);
        Expect(problems, "Scatter.LinePattern", Pattern(values), x => o.LinePattern = x, () => o.LinePattern);
        Reach(problems, "Scatter.LinePattern", Pattern(values), () => o.LineStyle.Pattern);
        Expect(problems, "Scatter.LineColor", Tint(values), x => o.LineColor = x, () => o.LineColor);
        Reach(problems, "Scatter.LineColor", Tint(values), () => o.LineStyle.Color);
        Expect(problems, "Scatter.MinRenderIndex", values.Whole, x => o.MinRenderIndex = x, () => o.MinRenderIndex);
        Expect(problems, "Scatter.MaxRenderIndex", values.Whole, x => o.MaxRenderIndex = x, () => o.MaxRenderIndex);
        Expect(problems, "Scatter.MarkerShape", Member<MarkerShape>(values), x => o.MarkerShape = x, () => o.MarkerShape);
        Reach(problems, "Scatter.MarkerShape", Member<MarkerShape>(values), () => o.MarkerStyle.Shape);
        Expect(problems, "Scatter.MarkerSize", AsSingle(values), x => o.MarkerSize = x, () => o.MarkerSize);
        Reach(problems, "Scatter.MarkerSize", AsSingle(values), () => o.MarkerStyle.Size);
        Expect(problems, "Scatter.MarkerFillColor", Tint(values), x => o.MarkerFillColor = x, () => o.MarkerFillColor);
        Reach(problems, "Scatter.MarkerFillColor", Tint(values), () => o.MarkerStyle.FillColor);
        Expect(problems, "Scatter.MarkerLineColor", Tint(values), x => o.MarkerLineColor = x, () => o.MarkerLineColor);
        Reach(problems, "Scatter.MarkerLineColor", Tint(values), () => o.MarkerStyle.LineColor);
        Expect(problems, "Scatter.MarkerColor", Tint(values), x => o.MarkerColor = x, () => o.MarkerColor);
        Reach(problems, "Scatter.MarkerColor", Tint(values), () => o.MarkerStyle.MarkerColor);
        Expect(problems, "Scatter.MarkerLineWidth", AsSingle(values), x => o.MarkerLineWidth = x, () => o.MarkerLineWidth);
        Reach(problems, "Scatter.MarkerLineWidth", AsSingle(values), () => o.MarkerStyle.LineWidth);
        Expect(problems, "Scatter.FillY", values.Flag, x => o.FillY = x, () => o.FillY);
        Expect(problems, "Scatter.FillYBelow", values.Flag, x => o.FillYBelow = x, () => o.FillYBelow);
        Expect(problems, "Scatter.FillYAbove", values.Flag, x => o.FillYAbove = x, () => o.FillYAbove);
        Expect(problems, "Scatter.FillYValue", AsNumber(values), x => o.FillYValue = x, () => o.FillYValue);
        Expect(problems, "Scatter.FillYAboveColor", Tint(values), x => o.FillYAboveColor = x, () => o.FillYAboveColor);
        Expect(problems, "Scatter.FillYBelowColor", Tint(values), x => o.FillYBelowColor = x, () => o.FillYBelowColor);
        Expect(problems, "Scatter.FillYColor", Tint(values), x => o.FillYColor = x, () => o.FillYColor);
        Expect(problems, "Scatter.AxisGradientDirection", Member<AxisGradientDirection>(values), x => o.AxisGradientDirection = x, () => o.AxisGradientDirection);
        Expect(problems, "Scatter.OffsetX", AsNumber(values), x => o.OffsetX = x, () => o.OffsetX);
        Expect(problems, "Scatter.OffsetY", AsNumber(values), x => o.OffsetY = x, () => o.OffsetY);
        Expect(problems, "Scatter.ScaleX", AsNumber(values), x => o.ScaleX = x, () => o.ScaleX);
        Expect(problems, "Scatter.ScaleY", AsNumber(values), x => o.ScaleY = x, () => o.ScaleY);
        Expect(problems, "Scatter.Smooth", values.Flag, x => o.Smooth = x, () => o.Smooth);
        Expect(problems, "Scatter.SmoothTension", AsNumber(values), x => o.SmoothTension = x, () => o.SmoothTension);
        Expect(problems, "Scatter.Color", Tint(values), x => o.Color = x, () => o.Color);
    }
}
