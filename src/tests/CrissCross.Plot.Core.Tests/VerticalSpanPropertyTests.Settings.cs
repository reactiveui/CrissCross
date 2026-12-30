// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using VerticalSpan = CrissCross.Plot.Plottables.VerticalSpan;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>VerticalSpan</c>.</summary>
public sealed partial class VerticalSpanPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<VerticalSpan>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>VerticalSpan</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(VerticalSpan o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "VerticalSpan.Y1", AsNumber(values), x => o.Y1 = x, () => o.Y1);
        Expect(problems, "VerticalSpan.Y2", AsNumber(values), x => o.Y2 = x, () => o.Y2);
        Expect(problems, "VerticalSpan.Top", AsNumber(values), x => o.Top = x, () => o.Top);
        Expect(problems, "VerticalSpan.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "VerticalSpan.LegendText", values.Text, x => o.LegendText = x, () => o.LegendText);
        Expect(problems, "VerticalSpan.LineWidth", AsSingle(values), x => o.LineWidth = x, () => o.LineWidth);
        Reach(problems, "VerticalSpan.LineWidth", AsSingle(values), () => o.LineStyle.Width);
        Expect(problems, "VerticalSpan.LinePattern", Pattern(values), x => o.LinePattern = x, () => o.LinePattern);
        Reach(problems, "VerticalSpan.LinePattern", Pattern(values), () => o.LineStyle.Pattern);
        Expect(problems, "VerticalSpan.LineColor", Tint(values), x => o.LineColor = x, () => o.LineColor);
        Reach(problems, "VerticalSpan.LineColor", Tint(values), () => o.LineStyle.Color);
        Expect(problems, "VerticalSpan.FillColor", Tint(values), x => o.FillColor = x, () => o.FillColor);
        Reach(problems, "VerticalSpan.FillColor", Tint(values), () => o.FillStyle.Color);
        Expect(problems, "VerticalSpan.FillHatchColor", Tint(values), x => o.FillHatchColor = x, () => o.FillHatchColor);
        Reach(problems, "VerticalSpan.FillHatchColor", Tint(values), () => o.FillStyle.HatchColor);
        Expect(problems, "VerticalSpan.FillHatch", (IHatch)Hatch(values), x => o.FillHatch = x, () => o.FillHatch);
        Expect(problems, "VerticalSpan.EnableAutoscale", values.Flag, x => o.EnableAutoscale = x, () => o.EnableAutoscale);
        Expect(problems, "VerticalSpan.IsDraggable", values.Flag, x => o.IsDraggable = x, () => o.IsDraggable);
        Expect(problems, "VerticalSpan.IsResizable", values.Flag, x => o.IsResizable = x, () => o.IsResizable);
    }
}
