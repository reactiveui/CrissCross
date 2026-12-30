// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.Plottables.Interactive;
using CrissCross.Tests;
using CsCheck;
using InteractiveVerticalLine = CrissCross.Plot.Plottables.Interactive.InteractiveVerticalLine;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <see cref="InteractiveVerticalLine"/>.</summary>
public sealed partial class InteractiveVerticalLinePropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That(SettingCheck.Holds(
                static () => new InteractiveVerticalLine(),
                SettingCheck.Of<InteractiveVerticalLine, LinePattern>(
                    nameof(InteractiveVerticalLine.LinePattern),
                    Gen.OneOf(LinePattern.Solid, LinePattern.Dashed, LinePattern.DenselyDashed, LinePattern.Dotted),
                    static (owner, value) => owner.LinePattern = value,
                    static owner => owner.LinePattern)) > 0).IsTrue();

    /// <summary>Checks an interactive line lists its text and writes its label below the data area.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InteractiveVerticalLine_ListsItsTextAndWritesItsLabelLast()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[-PlottableSettingDrawingCases.Span, PlottableSettingDrawingCases.Span], Gen.String, Drawn.Of), static input =>
        {
            var (x, name) = input;
            using var plot = Picture.Blank();
            var line = plot.Add.InteractiveVerticalLine(x);
            line.LegendText = name;
            line.LabelText = "MM";
            line.LabelFontColor = PlottableSettingDrawingCases.Other;
            line.LabelFontSize = PlottableSettingDrawingCases.LargeText;
            line.LabelBackgroundColor = Colors.Black;
            _ = plot.HideLegend();
            LegendItem[] legend = [.. line.LegendItems];

            return legend.Length == 1 && legend[0].LabelText == name && Picture.Of(plot).Outside(PlottableSettingDrawingCases.Other) > 0;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
