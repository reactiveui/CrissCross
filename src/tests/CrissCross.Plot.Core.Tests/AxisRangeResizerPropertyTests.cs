// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisRules;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Property tests for <see cref="AxisRangeResizer"/>.</summary>
public sealed class AxisRangeResizerPropertyTests
{
    /// <summary>The furthest an end of a range is from zero.</summary>
    private const double Furthest = 1e6;

    /// <summary>The largest rounding error allowed for numbers of that size.</summary>
    private const double Tolerance = 1e-6;

    /// <summary>Checks any range given any length keeps its middle and its direction, and is that long.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WithLength_KeepsTheMiddleAndTheDirection()
    {
        var ends = Gen.Double[-Furthest, Furthest];
        var checks = PropertyCheck.Holds(Gen.Select(ends, ends, Gen.Double[0, Furthest], Drawn.Of), static input =>
        {
            var range = new CoordinateRange(input.First, input.Second);
            var resized = AxisRangeResizer.WithLength(range, input.Third);
            return Math.Abs(resized.Center - range.Center) < Tolerance
                && Math.Abs(resized.Length - input.Third) < Tolerance
                && (resized.Length < Tolerance || resized.IsInverted == range.IsInverted);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
