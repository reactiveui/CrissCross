// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>LinkedAxisRule</c>.</summary>
public sealed class LinkedAxisRulePropertyTests
{
    /// <summary>Checks limits remembered for every axis come back, and linked axes keep their ends.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RememberedAndLinkedLimits_Return()
    {
        var checks = PropertyCheck.Holds(CatalogueCases.Numbers, static input =>
        {
            var (a, b, c, d) = input;
            using var plot = new Plot();
            using var other = new Plot();
            plot.Axes.SetLimits(-a, b, -c, d);
            MultiAxisLimits remembered = new(plot);
            plot.Axes.SetLimits(0, 1, 0, 1);
            remembered.Recall();
            var limits = plot.Axes.GetLimits();
            LinkedAxisRule rule = new(plot.Axes.Bottom, other.Axes.Bottom, other);
            return ReferenceEquals(remembered.Plot, plot) && limits.Equals(new(-a, b, -c, d)) && ReferenceEquals(rule.SourceAxis, plot.Axes.Bottom)
                && ReferenceEquals(rule.TargetAxis, other.Axes.Bottom) && ReferenceEquals(rule.TargetPlot, other);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
