// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using AxisSpan = CrissCross.Plot.Plottables.AxisSpan;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>AxisSpan</c>.</summary>
public sealed partial class AxisSpanPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<AxisSpan>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>AxisSpan</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(AxisSpan o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "AxisSpan.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "AxisSpan.LegendText", values.Text, x => o.LegendText = x, () => o.LegendText);
        Expect(problems, "AxisSpan.LineWidth", AsSingle(values), x => o.LineWidth = x, () => o.LineWidth);
        Reach(problems, "AxisSpan.LineWidth", AsSingle(values), () => o.LineStyle.Width);
        Expect(problems, "AxisSpan.LinePattern", Pattern(values), x => o.LinePattern = x, () => o.LinePattern);
        Reach(problems, "AxisSpan.LinePattern", Pattern(values), () => o.LineStyle.Pattern);
        Expect(problems, "AxisSpan.LineColor", Tint(values), x => o.LineColor = x, () => o.LineColor);
        Reach(problems, "AxisSpan.LineColor", Tint(values), () => o.LineStyle.Color);
        Expect(problems, "AxisSpan.FillColor", Tint(values), x => o.FillColor = x, () => o.FillColor);
        Reach(problems, "AxisSpan.FillColor", Tint(values), () => o.FillStyle.Color);
        Expect(problems, "AxisSpan.FillHatchColor", Tint(values), x => o.FillHatchColor = x, () => o.FillHatchColor);
        Reach(problems, "AxisSpan.FillHatchColor", Tint(values), () => o.FillStyle.HatchColor);
        Expect(problems, "AxisSpan.FillHatch", (IHatch)Hatch(values), x => o.FillHatch = x, () => o.FillHatch);
        Expect(problems, "AxisSpan.EnableAutoscale", values.Flag, x => o.EnableAutoscale = x, () => o.EnableAutoscale);
        Expect(problems, "AxisSpan.IsDraggable", values.Flag, x => o.IsDraggable = x, () => o.IsDraggable);
        Expect(problems, "AxisSpan.IsResizable", values.Flag, x => o.IsResizable = x, () => o.IsResizable);
    }
}
