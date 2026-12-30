// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisRules;
using CrissCross.Plot.Statistics;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.AxisRuleCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Square</c>.</summary>
public sealed partial class SquarePropertyTests
{
    /// <summary>Checks square units add one rule and remove it again, and the grids are the default one and any added.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SquareUnits_AndGrids_AreListed()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, AxisManagerCases.Sides], Gen.Bool, Drawn.Of), static input =>
        {
            var (times, plain) = input;
            using var plot = new Plot();
            for (var time = 0; time < times; time++)
            {
                if (plain)
                {
                    plot.Axes.SquareUnits();
                }
                else
                {
                    plot.Axes.SquareUnits(true);
                }
            }

            var added = plot.Axes.Rules.Count == times && plot.Axes.Rules[0] is SquareZoomOut;
            plot.Axes.SquareUnits(false);
            var grid = new Grids.DefaultGrid(plot.Axes.Bottom, plot.Axes.Left);
            plot.Axes.CustomGrids.Add(grid);
            var all = plot.Axes.AllGrids;
            return added && plot.Axes.Rules.Count == 0 && all.Count == 1 + 1 && all[0] == plot.Axes.DefaultGrid && all[1] == grid;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks square rules make a unit the same size along both axes, without moving the middle.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SquareRules_MakeUnitsEqual()
    {
        var checks = PropertyCheck.Holds(AxisRuleCases.Views, static view =>
            Applies(
                view.First,
                view.Second,
                static plot => new SquarePreserveX(plot.Axes.Bottom, plot.Axes.Left),
                (x, y) => AxisRuleCases.IsSame(x, view.First) && IsSquare(x, y) && AxisRuleCases.IsClose(y.Center, view.Second.Center))
            && Applies(
                view.First,
                view.Second,
                static plot => new SquarePreserveY(plot.Axes.Bottom, plot.Axes.Left),
                (x, y) => AxisRuleCases.IsSame(y, view.Second) && IsSquare(x, y) && AxisRuleCases.IsClose(x.Center, view.First.Center))
            && Applies(view.First, view.Second, static plot => new SquareZoomOut(plot.Axes.Bottom, plot.Axes.Left), (x, y) => IsSquare(x, y) && AxisRuleCases.Holds(x, view.First)
            && AxisRuleCases.Holds(y, view.Second)));

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks square rules give both directions the same units in each pixel.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SquareRules_MatchUnitsPerPixel()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(LimitCases.SampleEnds, LimitCases.SampleEnds, Gen.Int[0, 2], Gen.Int[0, LimitCases.Far], Drawn.Of), static input =>
        {
            var (across, up, which, extra) = input;
            using var plot = new Plot();
            plot.Axes.SetLimits(across.First, across.Second, up.First, up.Second);
            IAxisRule rule = which switch
            {
                0 => new SquarePreserveX(plot.Axes.Bottom, plot.Axes.Left),
                1 => new SquarePreserveY(plot.Axes.Bottom, plot.Axes.Left),
                _ => new SquareZoomOut(plot.Axes.Bottom, plot.Axes.Left),
            };
            plot.Axes.Rules.Add(rule);
            _ = plot.GetImage(LimitCases.Width + extra, LimitCases.Height);
            var data = plot.RenderManager.LastRender.DataRect;
            var limits = plot.Axes.GetLimits();
            var square = LimitCases.Near(Math.Abs(limits.HorizontalSpan) / data.Width, Math.Abs(limits.VerticalSpan) / data.Height);

            // New ticks can change the data area between passes, so only the middles, directions and kept side are fixed.
            var centered = LimitCases.Near(limits.Left + limits.Right, across.First + across.Second) && LimitCases.Near(limits.Bottom + limits.Top, up.First + up.Second)
                && limits.Left < limits.Right == across.First < across.Second && limits.Bottom < limits.Top == up.First < up.Second;
            var widthKept = LimitCases.Near(limits.Left, across.First);
            var heightKept = LimitCases.Near(limits.Bottom, up.First);
            var wider = Math.Abs(limits.HorizontalSpan) > Math.Abs(across.Second - across.First) * LimitCases.Nearly
                && Math.Abs(limits.VerticalSpan) > Math.Abs(up.Second - up.First) * LimitCases.Nearly;
            var kept = which switch
            {
                0 => widthKept,
                1 => heightKept,
                _ => wider,
            };
            return square && centered && kept;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the quality of a fit is the square of the correlation of the points.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task QualityOfFit_IsTheCorrelationSquared()
    {
        var checks = PropertyCheck.Holds(StatisticsCases.SampleValues, static ys =>
        {
            var xs = new double[ys.Length];
            double meanX = 0;
            double meanY = 0;
            for (var index = 0; index < ys.Length; index++)
            {
                xs[index] = index;
                meanX += (double)index / ys.Length;
                meanY += ys[index] / ys.Length;
            }

            double both = 0;
            double across = 0;
            double up = 0;
            for (var index = 0; index < ys.Length; index++)
            {
                both += (xs[index] - meanX) * (ys[index] - meanY);
                across += (xs[index] - meanX) * (xs[index] - meanX);
                up += (ys[index] - meanY) * (ys[index] - meanY);
            }

            return Math.Abs(new LinearRegression(xs, ys).Rsquared - (both * both / (across * up))) < StatisticsCases.Close;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
