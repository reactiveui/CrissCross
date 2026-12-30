// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Descriptive</c>.</summary>
public sealed partial class DescriptivePropertyTests
{
    /// <summary>Checks the median of sorted values is the middle one, or halfway between the middle two.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SortedMedian_IsTheMiddleValue()
    {
        var checks = PropertyCheck.Holds(Gen.Int[-Reach, Reach].Array[1, Ten], static input =>
        {
            var sorted = Array.ConvertAll(input, static v => (double)v);
            Array.Sort(sorted);
            var middle = sorted.Length / Two;
            var expected = sorted.Length % Two == 1 ? sorted[middle] : (sorted[middle - 1] + sorted[middle]) / Two;
            return Math.Abs(CrissCross.Plot.Statistics.Descriptive.SortedMedian(sorted) - expected) < MemberCases.Near;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
