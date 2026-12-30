// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using DataLogger = CrissCross.Plot.Plottables.DataLogger;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>DataLogger</c>.</summary>
public sealed partial class DataLoggerPropertyTests
{
    /// <summary>
    /// Checks a shown <c>DataLogger</c> changes the picture and is scaled to, a hidden one draws as if removed, and
    /// the legend names it only while it is shown.
    /// </summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task RenderGetAxisLimitsAndLegendItems_FollowTheItem()
    {
        var checks = PlottableTypeChecks.Holds<DataLogger>();
        await Assert.That(checks).IsGreaterThan(0);
    }
}
