// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>NamedRange</c>.</summary>
public sealed class NamedRangePropertyTests
{
    /// <summary>Checks two named ranges are equal exactly when their name and both ends are the same.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NameAndRange_DecideEquality()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Whole, Whole, static (a, b) => new EndsCase(a, b)), static input =>
        {
            var item = new NamedRange("a", new(input.From, input.To));
            var same = new NamedRange("a", new(input.From, input.To));
            return item == same && item.GetHashCode() == same.GetHashCode() && item != item with { Name = "b" }
                && (item == item with { Range = new(input.To, input.From) }) == (input.From == input.To)
                && Exactly.Same(item.Range.Value1, input.From) && item.Name.Length == 1;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Two ends.</summary>
    /// <param name="From">The first.</param>
    /// <param name="To">The second.</param>
    private readonly record struct EndsCase(int From, int To);
}
