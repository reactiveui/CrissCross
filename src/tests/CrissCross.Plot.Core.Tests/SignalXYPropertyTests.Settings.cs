// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using SignalXY = CrissCross.Plot.Plottables.SignalXY;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>SignalXY</c>.</summary>
public sealed partial class SignalXYPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<SignalXY>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>SignalXY</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(SignalXY o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "SignalXY.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "SignalXY.XAxisIndex", values.Whole, x => o.XAxisIndex = x, () => o.XAxisIndex);
        Expect(problems, "SignalXY.YAxisIndex", values.Whole, x => o.YAxisIndex = x, () => o.YAxisIndex);
        Expect(problems, "SignalXY.LineWidth", AsSingle(values), x => o.LineWidth = x, () => o.LineWidth);
        Reach(problems, "SignalXY.LineWidth", AsSingle(values), () => o.LineStyle.Width);
        Expect(problems, "SignalXY.LinePattern", Pattern(values), x => o.LinePattern = x, () => o.LinePattern);
        Reach(problems, "SignalXY.LinePattern", Pattern(values), () => o.LineStyle.Pattern);
        Expect(problems, "SignalXY.LineColor", Tint(values), x => o.LineColor = x, () => o.LineColor);
        Reach(problems, "SignalXY.LineColor", Tint(values), () => o.LineStyle.Color);
        Expect(problems, "SignalXY.MarkerShape", Member<MarkerShape>(values), x => o.MarkerShape = x, () => o.MarkerShape);
        Reach(problems, "SignalXY.MarkerShape", Member<MarkerShape>(values), () => o.MarkerStyle.Shape);
        Expect(problems, "SignalXY.MarkerSize", AsSingle(values), x => o.MarkerSize = x, () => o.MarkerSize);
        Reach(problems, "SignalXY.MarkerSize", AsSingle(values), () => o.MarkerStyle.Size);
        Expect(problems, "SignalXY.MarkerFillColor", Tint(values), x => o.MarkerFillColor = x, () => o.MarkerFillColor);
        Reach(problems, "SignalXY.MarkerFillColor", Tint(values), () => o.MarkerStyle.FillColor);
        Expect(problems, "SignalXY.MarkerLineColor", Tint(values), x => o.MarkerLineColor = x, () => o.MarkerLineColor);
        Reach(problems, "SignalXY.MarkerLineColor", Tint(values), () => o.MarkerStyle.LineColor);
        Expect(problems, "SignalXY.MarkerColor", Tint(values), x => o.MarkerColor = x, () => o.MarkerColor);
        Reach(problems, "SignalXY.MarkerColor", Tint(values), () => o.MarkerStyle.MarkerColor);
        Expect(problems, "SignalXY.MarkerLineWidth", AsSingle(values), x => o.MarkerLineWidth = x, () => o.MarkerLineWidth);
        Reach(problems, "SignalXY.MarkerLineWidth", AsSingle(values), () => o.MarkerStyle.LineWidth);
        Expect(problems, "SignalXY.ConnectStyle", Member<ConnectStyle>(values), x => o.ConnectStyle = x, () => o.ConnectStyle);
        Expect(problems, "SignalXY.MinRenderIndex", values.Whole, x => o.MinRenderIndex = x, () => o.MinRenderIndex);
        Expect(problems, "SignalXY.Color", Tint(values), x => o.Color = x, () => o.Color);
        Expect(problems, "SignalXY.LegendText", values.Text, x => o.LegendText = x, () => o.LegendText);
    }
}
