// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisRules;
using CrissCross.Tests;
using static CrissCross.Plot.Core.Tests.AxisRuleCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>MinimumBoundary</c>.</summary>
public sealed partial class MinimumBoundaryPropertyTests
{
    /// <summary>Checks a minimum boundary is always in view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MinimumBoundary_IsHeldByTheView()
    {
        var checks = PropertyCheck.Holds(AxisRuleCases.Views, static view => Applies(
            view.First,
            view.Second,
            plot => new MinimumBoundary(plot.Axes.Bottom, plot.Axes.Left, new(view.Third, view.Fourth)),
            (x, y) => AxisRuleCases.Holds(x, view.Third) && AxisRuleCases.Holds(y, view.Fourth) && (!AxisRuleCases.Holds(view.First, view.Third) || AxisRuleCases.IsSame(x, view.First))));

        await Assert.That(checks).IsGreaterThan(0);
    }
}
