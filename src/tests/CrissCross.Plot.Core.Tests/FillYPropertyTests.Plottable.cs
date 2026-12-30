// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using FillY = CrissCross.Plot.Plottables.FillY;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>FillY</c>.</summary>
public sealed partial class FillYPropertyTests
{
    /// <summary>
    /// Checks a shown <c>FillY</c> changes the picture and is scaled to, a hidden one draws as if removed, and
    /// the legend names it only while it is shown.
    /// </summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task RenderGetAxisLimitsAndLegendItems_FollowTheItem()
    {
        var checks = PlottableTypeChecks.Holds<FillY>();
        await Assert.That(checks).IsGreaterThan(0);
    }
}
