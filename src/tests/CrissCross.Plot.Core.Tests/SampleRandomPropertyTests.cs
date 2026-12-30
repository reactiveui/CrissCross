// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using CsCheck;

namespace CrissCross.Plot.Tests;

/// <summary>Properties of <see cref="SampleRandom"/>.</summary>
public sealed class SampleRandomPropertyTests
{
    /// <summary>Checks a seed repeats itself and every draw stays in its range.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Draws_RepeatAndStayInRange()
    {
        var checks = 0;
        Gen.Select(Gen.Int, Gen.Int, Gen.Int, Drawn.Of).Sample(input =>
        {
            var (seed, first, second) = input;
            var low = Math.Min(first, second);
            var high = Math.Max(first, second);
            SampleRandom one = new(seed);
            SampleRandom two = new(seed);
            var bounded = one.Next(low, high);
            var fraction = one.NextDouble();
            var whole = one.Next();
            _ = Interlocked.Increment(ref checks);
            return bounded == two.Next(low, high)
                && bounded >= low
                && (bounded < high || low == high)
                && fraction is >= 0 and < 1
                && ExactComparison.AreSameValue(fraction, two.NextDouble())
                && whole >= 0
                && whole == two.Next();
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
