// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>IndexRange</c>.</summary>
public sealed partial class IndexRangePropertyTests
{
    /// <summary>Checks a range keeps its ends and counts both of them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MinAndMax_AreTheEnds()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Count, Count, static (a, b) => new Coordinates(a, a + b)), static input =>
        {
            var range = new IndexRange((int)input.X, (int)input.Y);
            return range.Min == (int)input.X && range.Max == (int)input.Y && range.Length == range.Max - range.Min + 1;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
