// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests widening a range of pixels to take in a value.</summary>
public sealed class PixelRangeExpansionTests
{
    /// <summary>The high end of the range.</summary>
    private const float High = 10;

    /// <summary>Verifies a value outside the range moves the end it passes.</summary>
    /// <param name="value">The value.</param>
    /// <param name="low">The expected low end.</param>
    /// <param name="high">The expected high end.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(-1F, -1F, 10F)]
    [Arguments(11F, 0F, 11F)]
    [Arguments(5F, 0F, 10F)]
    public async Task Include_Value_MovesOnlyThePassedEnd(float value, float low, float high)
    {
        var ends = PixelRangeExpansion.Include(new(0, High), value);

        await Assert.That(ends).IsEqualTo(new(low, high));
    }
}
