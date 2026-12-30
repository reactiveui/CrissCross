// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>LinePattern</c>.</summary>
public sealed partial class LinePatternPropertyTests
{
    /// <summary>Checks the listed patterns are each equal only to themselves and hash as their equals do.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetAllPatternsAndGetHashCode_NameEachPatternOnce()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, Three], Gen.Int[0, Three], static (a, b) => new PairCase(a, b)), static input =>
        {
            var all = LinePattern.GetAllPatterns();
            var first = all[input.First];
            var second = all[input.Second];
            return all.Length == Four && first.Equals(second) == (input.First == input.Second) && (input.First != input.Second || first.GetHashCode() == second.GetHashCode())
                && all[0] == LinePattern.Solid && string.Equals(first.Name, second.Name, StringComparison.Ordinal) == (input.First == input.Second)
                && !ReferenceEquals(all, LinePattern.GetAllPatterns());
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Two places in a list.</summary>
    /// <param name="First">The first.</param>
    /// <param name="Second">The second.</param>
    private readonly record struct PairCase(int First, int Second);
}
