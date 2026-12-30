// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks widening a range of pixels over generated values.</summary>
public sealed class PixelRangeExpansionPropertyTests
{
    /// <summary>Verifies the result covers the range and the value with nothing to spare.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Include_AnyValue_CoversItExactly()
    {
        var value = Gen.Int[-1000, 1000];
        var inputs = Gen.Select(value, Gen.Int[0, 1000], value, Drawn.Of);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var (low, length, added) = input;

            var ends = PixelRangeExpansion.Include(new(low, low + length), added);

            return ends.Low.CompareTo(Math.Min(low, added)) == 0 && ends.High.CompareTo(Math.Max(low + length, added)) == 0;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
