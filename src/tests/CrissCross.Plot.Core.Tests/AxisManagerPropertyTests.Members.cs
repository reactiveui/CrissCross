// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisPanels;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>AxisManager</c>.</summary>
public sealed partial class AxisManagerPropertyTests
{
    /// <summary>Checks every grid is listed, the default one first and the others in order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AllGridsAndCustomGrids_ListTheDefaultFirst()
    {
        var checks = PropertyCheck.Holds(Count, static input =>
        {
            using var plot = new Plot();
            var added = new List<IGrid>();
            for (var i = 0; i < input; i++)
            {
                var grid = new Grids.DefaultGrid(plot.Axes.Bottom, plot.Axes.Left);
                plot.Axes.CustomGrids.Add(grid);
                added.Add(grid);
            }

            var all = plot.Axes.AllGrids;
            var right = all.Count == input + 1 && ReferenceEquals(all[0], plot.Axes.DefaultGrid) && plot.Axes.CustomGrids.Count == input;
            for (var i = 0; right && i < input; i++)
            {
                right = ReferenceEquals(all[i + 1], added[i]);
            }

            return right;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks each gives a new bottom axis that takes the old one's place.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DateTimeAndNumericTicksBottom_ReplaceTheBottomAxis()
    {
        var checks = PropertyCheck.Holds(Gen.Bool, static input =>
        {
            using var plot = new Plot();
            IXAxis first = input ? plot.Axes.DateTimeTicksBottom() : plot.Axes.NumericTicksBottom();
            var right = ReferenceEquals(plot.Axes.Bottom, first) && (first is DateTimeXAxis) == input && new List<IAxis>(plot.Axes.GetAxes(Edge.Bottom)).Count == 1;
            var date = plot.Axes.DateTimeTicksBottom();
            var number = plot.Axes.NumericTicksBottom();
            return right && ReferenceEquals(plot.Axes.Bottom, number) && !ReferenceEquals(date, number) && new List<IAxis>(plot.Axes.GetAxes(Edge.Bottom)).Count == 1;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks square units give a unit the same length both ways after drawing, until turned off.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SquareUnitsAndRules_ShapeTheRenderedView()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[1, Reach], Gen.Int[1, Reach], static (a, b) => new Coordinates(a, b)), static input =>
        {
            using var plot = new Plot();
            plot.Axes.SetLimits(0, input.X, 0, input.Y);
            plot.Axes.SquareUnits();
            var right = plot.Axes.Rules.Count == 1;
            _ = plot.GetImage(PictureSide, PictureSide);
            var render = plot.LastRender;
            right &= Math.Abs(render.PxPerUnitX - render.PxPerUnitY) < render.PxPerUnitX / Reach;
            plot.Axes.SquareUnits(false);
            right &= plot.Axes.Rules.Count == 0;
            plot.Axes.SquareUnits(true);
            return right && plot.Axes.Rules.Count == 1;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks an added panel is listed and narrows the data area by its size.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AddPanel_TakesRoomFromTheData()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, Reach], static input =>
        {
            using var plot = new Plot();
            _ = plot.GetImage(PictureSide, PictureSide);
            var before = plot.LastRender.DataRect;
            var panel = new LeftAxis { MinimumSize = input, MaximumSize = input };
            plot.Axes.AddPanel(panel);
            _ = plot.GetImage(PictureSide, PictureSide);
            var after = plot.LastRender.DataRect;
            return new List<IPanel>(plot.Axes.GetPanels()).Contains(panel) && Math.Abs(before.Width - after.Width - input) < OneHalf;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
