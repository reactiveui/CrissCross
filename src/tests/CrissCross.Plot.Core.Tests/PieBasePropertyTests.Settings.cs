// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using static CrissCross.Plot.Core.Tests.ForwardedCases;
using static CrissCross.Plot.Core.Tests.SettingExpect;
using PieBase = CrissCross.Plot.Plottables.PieBase;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>PieBase</c>.</summary>
public sealed class PieBasePropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<PieBase>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Checks a derived pie keeps what is set and keeps its axes square.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DerivedPie_KeepsWhatIsSet()
    {
        var checks = PropertyCheck.Holds(ForwardedCases.SampleValues, static values =>
        {
            PlainPie pie = new() { IsVisible = values.Flag, Padding = values.Number, SliceLabelDistance = values.Number, ManageAxisLimits = values.Flag };
            pie.Rotation = Angle.FromDegrees(values.Number);
            pie.Slices.Add(new(values.Number, values.Color, values.Text) { LegendText = values.Text });
            using var plot = new Plot();
            pie.UpdateAxisLimits(plot);
            pie.UpdateAxisLimits(plot);

            return Only(pie.LegendItems).LabelText == values.Text
                && plot.Axes.Rules.Count == 1
                && Exactly.Same(pie.Rotation.Degrees, values.Number)
                && Exactly.Same(pie.Padding, values.Number)
                && Exactly.Same(pie.SliceLabelDistance, values.Number)
                && pie.IsVisible == values.Flag
                && pie.ManageAxisLimits == values.Flag;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Sets every setting of <c>PieBase</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(PieBase o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "PieBase.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "PieBase.LineColor", Tint(values), x => o.LineColor = x, () => o.LineColor);
        Reach(problems, "PieBase.LineColor", Tint(values), () => o.LineStyle.Color);
        Expect(problems, "PieBase.LinePattern", Pattern(values), x => o.LinePattern = x, () => o.LinePattern);
        Reach(problems, "PieBase.LinePattern", Pattern(values), () => o.LineStyle.Pattern);
        Expect(problems, "PieBase.LineWidth", AsSingle(values), x => o.LineWidth = x, () => o.LineWidth);
        Reach(problems, "PieBase.LineWidth", AsSingle(values), () => o.LineStyle.Width);
        Expect(problems, "PieBase.Padding", AsNumber(values), x => o.Padding = x, () => o.Padding);
        Expect(problems, "PieBase.SliceLabelDistance", AsNumber(values), x => o.SliceLabelDistance = x, () => o.SliceLabelDistance);
        Expect(problems, "PieBase.ManageAxisLimits", values.Flag, x => o.ManageAxisLimits = x, () => o.ManageAxisLimits);
    }
}
