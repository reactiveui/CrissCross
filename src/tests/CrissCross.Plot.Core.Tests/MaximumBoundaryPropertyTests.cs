// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisRules;
using CrissCross.Tests;
using static CrissCross.Plot.Core.Tests.AxisRuleCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>MaximumBoundary</c>.</summary>
public sealed partial class MaximumBoundaryPropertyTests
{
    /// <summary>Checks a maximum boundary keeps the view inside it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaximumBoundary_HoldsTheView()
    {
        var checks = PropertyCheck.Holds(AxisRuleCases.Views, static view => Applies(
            view.First,
            view.Second,
            plot => new MaximumBoundary(plot.Axes.Bottom, plot.Axes.Left, new(view.Third, view.Fourth)),
            (x, y) => AxisRuleCases.Holds(view.Third, x) && AxisRuleCases.Holds(view.Fourth, y) && (!AxisRuleCases.Holds(view.Third, view.First) || AxisRuleCases.IsSame(x, view.First))));

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks limits written from high to low, as those of a reversed axis are, hold the view as the ordered ones do.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Apply_LimitsWrittenBackwards_HoldTheViewAsOrderedOnesDo()
    {
        const double Low = 3;
        const double High = 50;
        const double Start = 40;
        const double End = 60;
        using var plot = new Plot();
        plot.Axes.SetLimits(Start, End, Start, End);
        plot.Axes.Rules.Add(new MaximumBoundary(plot.Axes.Bottom, plot.Axes.Left, new(High, Low, High, Low)));

        plot.RenderInMemory();
        var limits = plot.Axes.GetLimits();

        AxisLimits expected = new(High - (End - Start), High, High - (End - Start), High);
        await Assert.That(limits).IsEqualTo(expected);
    }
}
