// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the capacity rule for any number of values.</summary>
public sealed class SegmentedTreeCapacityPropertyTests
{
    /// <summary>Lengths, with the edges of the rule often.</summary>
    private static readonly Gen<int> _lengths = Gen.OneOf(
        Gen.Int[0, int.MaxValue],
        Gen.OneOf(0, 1, SegmentedTreeCapacity.Maximum, SegmentedTreeCapacity.Maximum + 1, int.MaxValue));

    /// <summary>A length is refused exactly when it is zero or more than the maximum.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Validate_RefusesExactlyWhatDoesNotFit() =>
        await Assert.That(PropertyCheck.Holds(_lengths, static length =>
        {
            var refused = false;
            try
            {
                SegmentedTreeCapacity.Validate(length);
            }
            catch (ArgumentOutOfRangeException)
            {
                refused = true;
            }

            return refused == (length == 0 || length > SegmentedTreeCapacity.Maximum);
        })).IsGreaterThan(0);
}
