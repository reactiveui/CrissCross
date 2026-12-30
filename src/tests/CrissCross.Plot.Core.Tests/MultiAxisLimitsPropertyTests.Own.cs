// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>MultiAxisLimits</c>.</summary>
public sealed class MultiAxisLimitsPropertyTests
{
    /// <summary>Checks the plot's limits are restored after it has moved.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PlotAndRecall_PutBackTheRememberedView()
    {
        var checks = PropertyCheck.Holds(Views, static input =>
        {
            using var plot = new Plot();
            plot.Axes.SetLimits(input);
            var remembered = new MultiAxisLimits(plot);
            plot.Axes.SetLimits(0, 1, 0, 1);
            remembered.Recall();
            return ReferenceEquals(remembered.Plot, plot) && plot.Axes.GetLimits().Equals(input);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
