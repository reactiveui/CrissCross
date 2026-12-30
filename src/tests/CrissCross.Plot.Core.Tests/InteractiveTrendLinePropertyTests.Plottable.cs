// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using InteractiveTrendLine = CrissCross.Plot.Plottables.Interactive.InteractiveTrendLine;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>InteractiveTrendLine</c>.</summary>
public sealed partial class InteractiveTrendLinePropertyTests
{
    /// <summary>
    /// Checks a shown <c>InteractiveTrendLine</c> changes the picture and is scaled to, a hidden one draws as if removed, and
    /// the legend names it only while it is shown.
    /// </summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task RenderGetAxisLimitsAndLegendItems_FollowTheItem()
    {
        var checks = PlottableTypeChecks.Holds<InteractiveTrendLine>();
        await Assert.That(checks).IsGreaterThan(0);
    }
}
