// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>PolarCircleDefaults</c>.</summary>
public sealed partial class PolarCircleDefaultsPropertyTests
{
    /// <summary>Checks a circle swept by the default comes back to where it starts.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Sweep_ClosesTheCircle()
    {
        var checks = PropertyCheck.Holds(Gen.Int[0, FullTurn], static input =>
        {
            var start = Angle.FromDegrees(input);
            var end = start + CrissCross.Plot.PolarCircleDefaults.Sweep;
            return Math.Abs(Math.Cos(end.Radians) - Math.Cos(start.Radians)) < Near && Math.Abs(Math.Sin(end.Radians) - Math.Sin(start.Radians)) < Near;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
