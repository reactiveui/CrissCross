// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Bracket</c>.</summary>
public sealed partial class BracketPropertyTests
{
    /// <summary>Checks a bracket's limits reach from one of its points to the other, wherever they are moved.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Point1AndPoint2_AreTheEndsSpanned()
    {
        var checks = PropertyCheck.Holds(Views, static input =>
        {
            var bracket = new CrissCross.Plot.Plottables.Bracket { Point1 = new(input.Left, input.Bottom), Point2 = new(input.Right, input.Top) };
            var limits = bracket.GetAxisLimits();
            return bracket.Point1.Equals(new(input.Left, input.Bottom)) && bracket.Point2.Equals(new(input.Right, input.Top))
                && limits.Left <= Math.Min(input.Left, input.Right) && limits.Right >= Math.Max(input.Left, input.Right)
                && limits.Bottom <= Math.Min(input.Bottom, input.Top) && limits.Top >= Math.Max(input.Bottom, input.Top);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
