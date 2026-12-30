// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>IAxisLimitManagerExtensions</c>.</summary>
public sealed class IAxisLimitManagerExtensionsPropertyTests
{
    /// <summary>Checks the limits of a view are the range asked for across with the range asked for upwards.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetAxisLimits_AsksForEachDirection()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Whole, Whole, Gen.Int[1, 50], Gen.Int[1, 50], static (a, b, c, d) => new AxisLimits(a, a + c, b, b + d)), static input =>
        {
            var view = new AxisLimits(0, Reach, 0, Reach);
            var manager = new AxisLimitManagers.Slide();
            var limits = ((IAxisLimitManager)manager).GetAxisLimits(view, input);
            return limits.XRange == manager.GetRangeX(view.XRange, input.XRange) && limits.YRange == manager.GetRangeY(view.YRange, input.YRange);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
