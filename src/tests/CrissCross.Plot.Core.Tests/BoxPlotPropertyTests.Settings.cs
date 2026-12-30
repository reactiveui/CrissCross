// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.SettingExpect;
using BoxPlot = CrissCross.Plot.Plottables.BoxPlot;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>BoxPlot</c>.</summary>
public sealed partial class BoxPlotPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<BoxPlot>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Checks a box plot spans its whiskers and width, and lists one legend entry filled like its first box.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BoxPlot_SpansItsBoxesAndWhiskers()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(PlottablePlacementCases.Length, PlottablePlacementCases.Length, Gen.Int[1, 8], Gen.String, Drawn.Of), static input =>
        {
            var (up, down, width, name) = input;
            using var plot = Picture.Blank();
            Box box = new() { Position = 0, BoxMin = -down, BoxMax = up, WhiskerMin = -down - 1, WhiskerMax = up + 1, Width = width };
            var boxes = plot.Add.Box(box);

            // Adding gives the box the next color of the palette, so its own is chosen afterwards.
            box.FillColor = PlottablePlacementCases.Ink;
            box.LineWidth = 0;
            boxes.LegendText = name;
            _ = plot.HideLegend();
            var ink = Picture.Of(plot).Find(PlottablePlacementCases.Ink);
            LegendItem[] legend = [.. boxes.LegendItems];

            var half = width / PlottablePlacementCases.Half;
            return boxes.Boxes.Count == 1 && ReferenceEquals(boxes.Boxes[0], box)
                && boxes.GetAxisLimits().Equals(new(-half, half, -down - 1, up + 1))
                && legend.Length == 1 && legend[0].LabelText == name && legend[0].FillStyle == box.FillStyle
                && Math.Abs(ink.Third - ink.Second - (width * Picture.Unit)) <= PlottablePlacementCases.Rounding
                && Math.Abs(ink.Fifth - ink.Fourth - ((up + down) * Picture.Unit)) <= PlottablePlacementCases.Rounding;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Sets every setting of <c>BoxPlot</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(BoxPlot o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "BoxPlot.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "BoxPlot.LegendText", values.Text, x => o.LegendText = x, () => o.LegendText);
        Expect(problems, "BoxPlot.FillColor", Tint(values), x => o.FillColor = x, () => o.FillColor);
        Expect(problems, "BoxPlot.LineColor", Tint(values), x => o.LineColor = x, () => o.LineColor);
        Expect(problems, "BoxPlot.LineWidth", AsSingle(values), x => o.LineWidth = x, () => o.LineWidth);
    }
}
