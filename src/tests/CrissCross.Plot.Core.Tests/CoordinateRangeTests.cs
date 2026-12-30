// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the range of a span around a center.</summary>
public sealed class CoordinateRangeTests
{
    /// <summary>Checks half the span goes to each side.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Around_PutsHalfTheSpanOnEachSide()
    {
        const double Center = 10;
        const double Span = 4;
        const double Low = 8;
        const double High = 12;

        var range = CoordinateRange.Around(Center, Span);

        await Assert.That(range).IsEqualTo(new(Low, High));
    }
}
