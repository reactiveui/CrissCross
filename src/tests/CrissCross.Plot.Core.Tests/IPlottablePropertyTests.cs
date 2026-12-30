// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.LimitCases;
using static CrissCross.Plot.Core.Tests.PlottableContractCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>IPlottable</c>.</summary>
public sealed class IPlottablePropertyTests
{
    /// <summary>Checks framing chosen plottables takes their limits exactly, and expanding never shrinks the view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ChosenPlottables_AndExpanding_UseTheirLimits()
    {
        var checks = PropertyCheck.Holds(Gen.Select(LimitCases.SampleEnds, LimitCases.SampleEnds, LimitCases.SampleEnds, LimitCases.SampleEnds, Drawn.Of), static input =>
        {
            var (across, up, viewX, viewY) = input;
            using var plot = new Plot();
            using var elsewhere = new Plot();
            var axes = plot.Axes;
            var chosen = plot.Add.Marker(across.First, up.First);
            var also = plot.Add.Marker(across.Second, up.Second);
            _ = plot.Add.Marker(LimitCases.Far * LimitCases.Far, LimitCases.Far * LimitCases.Far);
            var stranger = elsewhere.Add.Marker(-LimitCases.Far * LimitCases.Far, -LimitCases.Far * LimitCases.Far);
            var lowX = Math.Min(across.First, across.Second);
            var highX = Math.Max(across.First, across.Second);
            var lowY = Math.Min(up.First, up.Second);
            var highY = Math.Max(up.First, up.Second);
            IPlottable[] some = [chosen, also, stranger];
            IPlottable[] none = [];

            axes.SetLimits(viewX.First, viewX.Second, viewY.First, viewY.Second);
            axes.AutoScale(none);
            axes.AutoScaleX(none);
            axes.AutoScaleY(none);
            var kept = Are(axes.GetLimits(), viewX.First, viewX.Second, viewY.First, viewY.Second);
            axes.AutoScaleX(some);
            var onlyX = Are(axes.GetLimits(), lowX, highX, viewY.First, viewY.Second);
            axes.SetLimits(viewX.First, viewX.Second, viewY.First, viewY.Second);
            axes.AutoScaleY(some);
            var onlyY = Are(axes.GetLimits(), viewX.First, viewX.Second, lowY, highY);
            axes.AutoScale(some);
            var both = Are(axes.GetLimits(), lowX, highX, lowY, highY);

            using var small = new Plot();
            _ = small.Add.Marker(across.First, up.First);
            _ = small.Add.Marker(across.Second, up.Second);
            var suggested = small.Axes.AutoScaler.GetAxisLimits(small, small.Axes.Bottom, small.Axes.Left);
            var (wideLeft, wideRight) = Union(viewX.First, viewX.Second, suggested.Left, suggested.Right);
            var (wideBottom, wideTop) = Union(viewY.First, viewY.Second, suggested.Bottom, suggested.Top);
            small.Axes.SetLimits(viewX.First, viewX.Second, viewY.First, viewY.Second);
            small.Axes.AutoScaler.InvertedX = false;
            small.Axes.AutoScaler.InvertedY = false;
            small.Axes.AutoScaleExpand();
            var expanded = Are(small.Axes.GetLimits(), wideLeft, wideRight, wideBottom, wideTop);
            small.Axes.SetLimits(viewX.First, viewX.Second, viewY.First, viewY.Second);
            small.Axes.AutoScaler.InvertedX = false;
            small.Axes.AutoScaler.InvertedY = false;
            small.Axes.AutoScaleExpandX();
            expanded &= Are(small.Axes.GetLimits(), wideLeft, wideRight, viewY.First, viewY.Second);
            small.Axes.SetLimits(viewX.First, viewX.Second, viewY.First, viewY.Second);
            small.Axes.AutoScaler.InvertedX = false;
            small.Axes.AutoScaler.InvertedY = false;
            small.Axes.AutoScaleExpandY();
            expanded &= Are(small.Axes.GetLimits(), viewX.First, viewX.Second, wideBottom, wideTop);
            return kept && onlyX && onlyY && both && expanded;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks each item draws something when it is shown.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task EveryItem_DrawsWhenShown()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[0, PlottableContractCases.Names.Length - 1], Gen.Int[0, int.MaxValue], Drawn.Of), static input =>
        {
            var (which, choice) = input;
            var ways = PlottableCatalogue.Items[PlottableContractCases.Names[which]];
            var way = ways[choice % ways.Length];
            var shown = PlottableContractCases.Picture(way, SmallestSize, visible: true);
            return PlottableContractCases.Blank.Contains(PlottableContractCases.Names[which]) || !shown.AsSpan().SequenceEqual(PlottableContractCases.Picture(way, SmallestSize, visible: false));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
