// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.ValueEqualityCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>FillYPoint</c>.</summary>
public sealed class FillYPointPropertyTests
{
    /// <summary>Checks the items that lists of ticks, colors, timings and filled areas hold.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ListItems_CompareEveryPart()
    {
        var checks = ValueEqualityCases.Compares(Fourth, static p => new FillYPoint(p[0], p[1], p[ValueEqualityCases.Third]), static (a, b) => a == b, static (a, b) => a != b)
            + ValueEqualityCases.Compares(ValueEqualityCases.Third, static p => new FinancialTick(p[0], p[1].ToString()), static (a, b) => a == b, static (a, b) => a != b, 1)
            + ValueEqualityCases.Compares(
                ValueEqualityCases.Third,
                static p => new NamedColor(p[0].ToString(), new Color((byte)p[1], (byte)p[1], (byte)p[1])),
                static (a, b) => a == b,
                static (a, b) => a != b)
            + ValueEqualityCases.Compares(ValueEqualityCases.Third, static p => new TimedAction(p[0].ToString(), TimeSpan.FromTicks(p[1])), static (a, b) => a == b, static (a, b) => a != b);

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks each item reports limits in order, and that scaling the axes it is on takes them in.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task EveryItem_IsTakenIntoTheScaleOfItsAxes()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, PlottableCatalogue.Items.Count - 1], Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (which, right, top) = input;
            using var plot = new Plot();
            var item = PlottableContractCases.Add(which, plot);
            var across = top ? plot.Axes.Top : plot.Axes.Bottom;
            var up = right ? plot.Axes.Right : plot.Axes.Left;
            item.Axes.XAxis = across;
            item.Axes.YAxis = up;
            var limits = item.GetAxisLimits();
            plot.Axes.AutoScale(across, up);
            return item.Axes.XAxis == across
                && item.Axes.YAxis == up
                && PlottableContractCases.Covers(across.Min, across.Max, limits.Left, limits.Right)
                && PlottableContractCases.Covers(up.Min, up.Max, limits.Bottom, limits.Top);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
