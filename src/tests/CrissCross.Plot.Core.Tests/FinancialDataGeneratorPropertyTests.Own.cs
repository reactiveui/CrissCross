// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataGenerators;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>FinancialDataGenerator</c>.</summary>
public sealed class FinancialDataGeneratorPropertyTests
{
    /// <summary>Checks each candle's high and low hold its open and close, and the dated ones are a minute apart.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RandomWalkAndOHLCsByMinute_MakeSoundCandles()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int, Gen.Int[1, Reach], static (seed, count) => new WalkCase(seed, count)), static input =>
        {
            var walk = new FinancialDataGenerator(input.Seed).RandomWalk(input.Count);
            var dated = new FinancialDataGenerator(input.Seed).OHLCsByMinute(input.Count);
            var right = walk.Length == input.Count && dated.Length == input.Count;
            for (var i = 0; right && i < input.Count; i++)
            {
                right = walk[i].High >= Math.Max(walk[i].Open, walk[i].Close) && walk[i].Low <= Math.Min(walk[i].Open, walk[i].Close)
                    && Exactly.Same(walk[i].Close, dated[i].Close) && dated[i].TimeSpan == TimeSpan.FromMinutes(1)
                    && (i == 0 || dated[i].DateTime - dated[i - 1].DateTime == TimeSpan.FromMinutes(1));
            }

            return right;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A seed and a number of candles.</summary>
    /// <param name="Seed">The seed.</param>
    /// <param name="Count">The number.</param>
    private readonly record struct WalkCase(int Seed, int Count);
}
