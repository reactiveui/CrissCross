// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Plot</c>.</summary>
public sealed partial class PlotPropertyTests
{
    /// <summary>Checks the plot is held inside the scope and free after it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EnterSync_HoldsThePlotUntilLeft()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, Ten], static input =>
        {
            using var plot = new Plot();
            var held = true;
            for (var i = 0; i < input; i++)
            {
                using (plot.EnterSync())
                {
                    held &= plot.IsSyncEntered;
                }

                held &= !plot.IsSyncEntered;
            }

            return held;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
