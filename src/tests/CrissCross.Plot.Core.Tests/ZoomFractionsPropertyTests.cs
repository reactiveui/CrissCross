// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Property tests for the check of zoom fractions.</summary>
public sealed class ZoomFractionsPropertyTests
{
    /// <summary>The largest fraction drawn.</summary>
    private const int Most = 100;

    /// <summary>Checks only a pair of positive fractions is accepted.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ThrowIfNotPositive_AcceptsOnlyPositivePairs()
    {
        var checks = PropertyCheck.Holds(Gen.Int[-Most, Most].Array[2], static fractions =>
        {
            var horizontal = fractions[0];
            var vertical = fractions[1];
            try
            {
                ZoomFractions.ThrowIfNotPositive(horizontal, vertical);
                return horizontal > 0 && vertical > 0;
            }
            catch (ArgumentException)
            {
                return horizontal <= 0 || vertical <= 0;
            }
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
