// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using Crosshair = CrissCross.Plot.Plottables.Crosshair;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>Crosshair</c>.</summary>
public sealed partial class CrosshairPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<Crosshair>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>Crosshair</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(Crosshair o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "Crosshair.X", AsNumber(values), x => o.X = x, () => o.X);
        Expect(problems, "Crosshair.Y", AsNumber(values), x => o.Y = x, () => o.Y);
        Expect(problems, "Crosshair.FontSize", AsSingle(values), x => o.FontSize = x, () => o.FontSize);
        Expect(problems, "Crosshair.FontBold", values.Flag, x => o.FontBold = x, () => o.FontBold);
        Expect(problems, "Crosshair.FontName", values.Text, x => o.FontName = x, () => o.FontName);
        Expect(problems, "Crosshair.TextColor", Tint(values), x => o.TextColor = x, () => o.TextColor);
        Expect(problems, "Crosshair.TextBackgroundColor", Tint(values), x => o.TextBackgroundColor = x, () => o.TextBackgroundColor);
        Expect(problems, "Crosshair.LineColor", Tint(values), x => o.LineColor = x, () => o.LineColor);
        Expect(problems, "Crosshair.LineWidth", AsSingle(values), x => o.LineWidth = x, () => o.LineWidth);
        Expect(problems, "Crosshair.LinePattern", Pattern(values), x => o.LinePattern = x, () => o.LinePattern);
        Expect(problems, "Crosshair.MarkerShape", Member<MarkerShape>(values), x => o.MarkerShape = x, () => o.MarkerShape);
        Reach(problems, "Crosshair.MarkerShape", Member<MarkerShape>(values), () => o.MarkerStyle.Shape);
        Expect(problems, "Crosshair.MarkerSize", AsSingle(values), x => o.MarkerSize = x, () => o.MarkerSize);
        Reach(problems, "Crosshair.MarkerSize", AsSingle(values), () => o.MarkerStyle.Size);
        Expect(problems, "Crosshair.MarkerFillColor", Tint(values), x => o.MarkerFillColor = x, () => o.MarkerFillColor);
        Reach(problems, "Crosshair.MarkerFillColor", Tint(values), () => o.MarkerStyle.FillColor);
        Expect(problems, "Crosshair.MarkerLineColor", Tint(values), x => o.MarkerLineColor = x, () => o.MarkerLineColor);
        Reach(problems, "Crosshair.MarkerLineColor", Tint(values), () => o.MarkerStyle.LineColor);
        Expect(problems, "Crosshair.MarkerColor", Tint(values), x => o.MarkerColor = x, () => o.MarkerColor);
        Reach(problems, "Crosshair.MarkerColor", Tint(values), () => o.MarkerStyle.MarkerColor);
        Expect(problems, "Crosshair.MarkerLineWidth", AsSingle(values), x => o.MarkerLineWidth = x, () => o.MarkerLineWidth);
        Reach(problems, "Crosshair.MarkerLineWidth", AsSingle(values), () => o.MarkerStyle.LineWidth);
        Expect(problems, "Crosshair.EnableAutoscale", values.Flag, x => o.EnableAutoscale = x, () => o.EnableAutoscale);
        Expect(problems, "Crosshair.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
    }
}
