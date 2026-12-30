// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisRules;
using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks keeping the units of a plot square over repeated requests.</summary>
public sealed class SquareAxisRulesPropertyTests
{
    /// <summary>Verifies one rule is kept, after the other rules, however often it is asked for.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Add_AnyNumberOfTimes_KeepsOneRule()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, 4], Gen.Int[1, 5], Drawn.Of), static input =>
        {
            var (others, requests) = input;
            using var plot = new Plot();
            for (var index = 0; index < others; index++)
            {
                plot.Axes.Rules.Add(new MaximumBoundary(plot.Axes.Bottom, plot.Axes.Left, new(0, 1, 0, 1)));
            }

            for (var index = 0; index < requests; index++)
            {
                SquareAxisRules.Add(plot, new Axes { XAxis = plot.Axes.Bottom, YAxis = plot.Axes.Left });
            }

            return plot.Axes.Rules.Count == others + 1 && plot.Axes.Rules[others] is SquareZoomOut;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
