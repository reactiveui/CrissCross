// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using static CrissCross.Plot.Core.Tests.NearestPointCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>DataPoint</c>.</summary>
public sealed partial class DataPointPropertyTests
{
    /// <summary>Checks a logger finds the point nearest along its X values, on either side of the pointer.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Logger_FindsTheNearestX()
    {
        var checks = PropertyCheck.Holds(NearestPointCases.Views, static view => Finds(
            view,
            static (logger, view, plot) => logger.GetNearestX(view.Pointer, plot, view.Distance),
            alongOnly: true));

        await Assert.That(checks).IsGreaterThan(0);
    }
}
