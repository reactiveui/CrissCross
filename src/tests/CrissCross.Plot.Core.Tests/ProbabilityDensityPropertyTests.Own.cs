// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>ProbabilityDensity</c>.</summary>
public sealed partial class ProbabilityDensityPropertyTests
{
    /// <summary>Checks the height is that of a bell curve about the mean, scaled when asked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetY_FollowsTheBellCurve()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[-Ten, Ten], Gen.Int[1, Ten], static (a, b) => new Pixel(a, b)), static input =>
        {
            double[] values = [input.X - input.Y, input.X + input.Y];
            var density = new CrissCross.Plot.Statistics.ProbabilityDensity(values);
            var one = density.GetY(density.Mean + density.StDev);
            return Math.Abs(density.GetY(density.Mean) - 1) < Near && Math.Abs(one - Math.Exp(-OneHalf)) < Near
                && Math.Abs(density.GetY(density.Mean - density.StDev) - one) < Near && Math.Abs(density.GetY(density.Mean + density.StDev, Five) - (one * Five)) < Near;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
