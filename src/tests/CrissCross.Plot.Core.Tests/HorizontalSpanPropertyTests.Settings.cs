// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using HorizontalSpan = CrissCross.Plot.Plottables.HorizontalSpan;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>HorizontalSpan</c>.</summary>
public sealed partial class HorizontalSpanPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<HorizontalSpan>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>HorizontalSpan</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(HorizontalSpan o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "HorizontalSpan.X1", AsNumber(values), x => o.X1 = x, () => o.X1);
        Expect(problems, "HorizontalSpan.X2", AsNumber(values), x => o.X2 = x, () => o.X2);
        Expect(problems, "HorizontalSpan.Right", AsNumber(values), x => o.Right = x, () => o.Right);
        Expect(problems, "HorizontalSpan.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "HorizontalSpan.LegendText", values.Text, x => o.LegendText = x, () => o.LegendText);
        Expect(problems, "HorizontalSpan.LineWidth", AsSingle(values), x => o.LineWidth = x, () => o.LineWidth);
        Reach(problems, "HorizontalSpan.LineWidth", AsSingle(values), () => o.LineStyle.Width);
        Expect(problems, "HorizontalSpan.LinePattern", Pattern(values), x => o.LinePattern = x, () => o.LinePattern);
        Reach(problems, "HorizontalSpan.LinePattern", Pattern(values), () => o.LineStyle.Pattern);
        Expect(problems, "HorizontalSpan.LineColor", Tint(values), x => o.LineColor = x, () => o.LineColor);
        Reach(problems, "HorizontalSpan.LineColor", Tint(values), () => o.LineStyle.Color);
        Expect(problems, "HorizontalSpan.FillColor", Tint(values), x => o.FillColor = x, () => o.FillColor);
        Reach(problems, "HorizontalSpan.FillColor", Tint(values), () => o.FillStyle.Color);
        Expect(problems, "HorizontalSpan.FillHatchColor", Tint(values), x => o.FillHatchColor = x, () => o.FillHatchColor);
        Reach(problems, "HorizontalSpan.FillHatchColor", Tint(values), () => o.FillStyle.HatchColor);
        Expect(problems, "HorizontalSpan.FillHatch", (IHatch)Hatch(values), x => o.FillHatch = x, () => o.FillHatch);
        Expect(problems, "HorizontalSpan.EnableAutoscale", values.Flag, x => o.EnableAutoscale = x, () => o.EnableAutoscale);
        Expect(problems, "HorizontalSpan.IsDraggable", values.Flag, x => o.IsDraggable = x, () => o.IsDraggable);
        Expect(problems, "HorizontalSpan.IsResizable", values.Flag, x => o.IsResizable = x, () => o.IsResizable);
    }
}
