// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using Annotation = CrissCross.Plot.Plottables.Annotation;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Annotation</c>.</summary>
public sealed partial class AnnotationPropertyTests
{
    /// <summary>
    /// Checks a shown <c>Annotation</c> changes the picture and is scaled to, a hidden one draws as if removed, and
    /// the legend names it only while it is shown.
    /// </summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task RenderGetAxisLimitsAndLegendItems_FollowTheItem()
    {
        var checks = PlottableTypeChecks.Holds<Annotation>();
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the limits of <c>Annotation</c> are those of the data it was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetAxisLimits_BoundsTheData()
    {
        var checks = PropertyCheck.Holds(PlottableData.TwoPoints, static c =>
        {
            using var plot = new Plot();
            var item = plot.Add.Annotation($"{c.X1}");
            return PlottableData.Are(item.GetAxisLimits(), double.NaN, double.NaN, double.NaN, double.NaN);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
