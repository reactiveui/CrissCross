// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>IndexRange</c>.</summary>
public sealed partial class IndexRangePropertyTests
{
    /// <summary>Checks index ranges count their ends.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IndexRanges_CountBothEnds()
    {
        var checks = PropertyCheck.Holds(CoordinateMathCases.Numbers, static n =>
        {
            var range = new IndexRange(n.Third, n.Third + n.First);
            var (min, max) = range;
            return Drawn.Of(min, max, range.Length, range.IsValid) == Drawn.Of(n.Third, n.Third + n.First, n.First + 1, n.Third >= 0);
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(Drawn.Of(IndexRange.None.Length, IndexRange.None.IsValid)).IsEqualTo(Drawn.Of(0, false));
    }
}
