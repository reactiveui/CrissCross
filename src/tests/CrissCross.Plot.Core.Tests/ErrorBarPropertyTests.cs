// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.PlottableMeasureCases;
using static CrissCross.Plot.Core.Tests.VisibleChangeCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>ErrorBar</c>.</summary>
public sealed partial class ErrorBarPropertyTests
{
    /// <summary>Checks error bars with any side left out reach only as far as the sides given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ErrorBars_ReachOnlyTheSidesGiven()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, OptionCases.Most], Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (size, negative, positive) = input;
            double[] at = [0];
            double[] error = [size];
            var right = positive ? error : null;
            var left = negative ? error : null;
            ErrorBar bar = new(at, at, right, left, right, left);
            var limits = bar.GetAxisLimits();
            var low = negative ? -size : 0;
            var high = positive ? size : 0;
            return Math.Abs(limits.Left - low) < OptionCases.Tolerance && Math.Abs(limits.Right - high) < OptionCases.Tolerance
                && Math.Abs(limits.Bottom - low) < OptionCases.Tolerance && Math.Abs(limits.Top - high) < OptionCases.Tolerance;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks an error bar spans its errors and its caps are twice the cap size wide.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ErrorBar_SpansItsErrorsWithCapsOfTheCapSize()
    {
        var checks = PropertyCheck.HoldsForSlowRule(
            Gen.Select(
            PlottableMeasureCases.Length,
            PlottableMeasureCases.Length,
            Gen.Int[PlottableMeasureCases.Thick, PlottableMeasureCases.LargeText],
            Gen.String,
            Drawn.Of),
            static input =>
        {
            var (up, down, cap, name) = input;
            using var plot = Picture.Blank();
            var bar = plot.Add.ErrorBar([0.0], [0.0], [(double)up]);
            bar.YErrorNegative = [down];
            bar.CapSize = cap;
            bar.LineColor = PlottableMeasureCases.Ink;
            bar.LineWidth = PlottableMeasureCases.Thick;
            bar.LegendText = name;
            _ = plot.HideLegend();
            var ink = Picture.Of(plot).Find(PlottableMeasureCases.Ink);

            var legend = Listed(bar);
            return bar.GetAxisLimits().Equals(new(0, 0, -down, up))
                && legend.Length == 1 && legend[0].LabelText == name && legend[0].LineStyle == bar.LineStyle
                && Math.Abs(ink.Third - ink.Second - (cap + cap)) <= PlottableMeasureCases.Rounding
                && Math.Abs(ink.Fifth - ink.Fourth - ((up + down) * Picture.Unit) - PlottableMeasureCases.Thick) <= PlottableMeasureCases.Rounding;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks every listed change shows in the picture, at any size.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EveryChange_ShowsInThePicture()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[0, Cases.Length - 1], Gen.Int[0, VisibleChangeCases.Wide], Drawn.Of), static input =>
        {
            var (which, extra) = input;
            return VisibleChangeCases.Shows(which, VisibleChangeCases.Size + extra);
        });

        await Assert.That(checks).IsGreaterThan(0);

        for (var which = 0; which < Cases.Length; which++)
        {
            await Assert.That(VisibleChangeCases.Shows(which, VisibleChangeCases.Size)).IsTrue();
        }
    }
}
