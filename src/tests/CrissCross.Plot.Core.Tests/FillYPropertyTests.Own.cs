// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>FillY</c>.</summary>
public sealed partial class FillYPropertyTests
{
    /// <summary>Checks the limits take in each point's top and bottom.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetDataSource_FillsBetweenTheGivenValues()
    {
        var checks = PropertyCheck.Holds(Gen.Int[-Reach, Reach].Array[Two, Six], static input =>
        {
            var fill = new FillY();
            var points = new List<FillYPoint>();
            var low = double.MaxValue;
            var high = double.MinValue;
            for (var i = 0; i < input.Length; i++)
            {
                points.Add(new(i, input[i] + Ten, input[i]));
                low = Math.Min(low, input[i]);
                high = Math.Max(high, input[i] + Ten);
            }

            fill.SetDataSource(points);
            var limits = fill.GetAxisLimits();
            return Exactly.Same(limits.Left, 0) && Exactly.Same(limits.Right, input.Length - 1) && Exactly.Same(limits.Bottom, low) && Exactly.Same(limits.Top, high);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
