// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.PlottableMemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>FloatingAxis</c>.</summary>
public sealed partial class FloatingAxisPropertyTests
{
    /// <summary>Checks a floating axis, a multiplier label and a financial axis each draw and take no room in the data.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task DrawnAxes_HaveNoDataOfTheirOwn()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Number, Gen.Bool, Drawn.Of), static input =>
        {
            var (far, vertical) = input;
            using var plot = new Plot();
            plot.Axes.SetLimits(0, PlottableMemberCases.Largest, 0, far * Thousands * Thousands);
            _ = plot.GetImage(PlottableMemberCases.Size, PlottableMemberCases.Size);

            FloatingAxis floating = vertical ? new(plot.Axes.Left) : new(plot.Axes.Bottom);
            floating.Axes = PlottableMemberCases.Defaults(plot);
            var ticks = vertical ? plot.Axes.Left.TickGenerator : plot.Axes.Bottom.TickGenerator;
            var placed = floating.IsVertical == vertical && floating.TickGenerator == ticks && floating.IsVisible
                && PlottableMemberCases.Near(floating.Position, 1D / PlottableMemberCases.Two) && floating.GetAxisLimits().Equals(AxisLimits.NoLimits)
                && PlottableMemberCases.CountOf(floating.LegendItems) == 0;
            var drawn = PlottableMemberCases.Paints(plot, pack =>
            {
                if (floating.IsVertical)
                {
                    floating.RenderVerticalAxis(pack);
                }
                else
                {
                    floating.RenderHorizontalAxis(pack);
                }
            }) && PlottableMemberCases.Paints(plot, floating.Render);

            TickModifierLabel modifier = new(plot.Axes.Left) { Axes = PlottableMemberCases.Defaults(plot) };
            var at = modifier.GetTextPixel;
            modifier.GetTextPixel = static rect => rect.Center;
            modifier.UpdateTickLabels();
            var labelled = modifier.Axis == plot.Axes.Left && at is not null && modifier.IsVisible
                && modifier.GetAxisLimits().Equals(AxisLimits.NoLimits) && PlottableMemberCases.CountOf(modifier.LegendItems) == 0 && PlottableMemberCases.Paints(plot, modifier.Render)
                && modifier.LabelStyle.Text.Length > 0;

            var start = DateTime.FromOADate(far);
            FinancialTimeAxis financial = new([start, start.AddDays(1), start.AddDays(PlottableMemberCases.Two)]) { Axes = PlottableMemberCases.Defaults(plot) };
            financial.LabelStyle.ForeColor = Colors.Red;
            plot.Axes.SetLimitsX(-1, PlottableMemberCases.Two + 1);
            _ = plot.GetImage(PlottableMemberCases.Size, PlottableMemberCases.Size);
            return placed && drawn && labelled && financial.DateTimes.Length == PlottableMemberCases.Two + 1 && financial.IsVisible
                && financial.GetAxisLimits().Equals(AxisLimits.NoLimits) && PlottableMemberCases.CountOf(financial.LegendItems) == 0 && PlottableMemberCases.Paints(plot, financial.Render);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
