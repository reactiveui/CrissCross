// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using SignalXY = CrissCross.Plot.Plottables.SignalXY;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>SignalXY</c>.</summary>
public sealed partial class SignalXYPropertyTests
{
    /// <summary>
    /// Checks a shown <c>SignalXY</c> changes the picture and is scaled to, a hidden one draws as if removed, and
    /// the legend names it only while it is shown.
    /// </summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task RenderGetAxisLimitsAndLegendItems_FollowTheItem()
    {
        var checks = PlottableTypeChecks.Holds<SignalXY>();
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the limits of <c>SignalXY</c> are those of the data it was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetAxisLimits_BoundsTheData()
    {
        var checks = PropertyCheck.Holds(PlottableData.Points, static c =>
        {
            using var plot = new Plot();
            Array.Sort(c, static (first, second) => first.X.CompareTo(second.X));
            var item = plot.Add.SignalXY(Array.ConvertAll(c, static point => point.X), Array.ConvertAll(c, static point => point.Y));
            return PlottableData.Bound(item.GetAxisLimits(), c);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
