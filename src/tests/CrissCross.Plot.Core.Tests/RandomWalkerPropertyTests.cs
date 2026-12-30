// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataGenerators;
using CrissCross.Tests;
using CsCheck;
namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>RandomWalker</c>.</summary>
public sealed class RandomWalkerPropertyTests
{
    /// <summary>The most steps.</summary>
    private const int Most = 20;

    /// <summary>Half of the range of a random number.</summary>
    private const double Half = 0.5;

    /// <summary>Checks each value is the last one and a step.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Next_AddsToTheLastValue()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int, Gen.Int[-9, 9], Gen.Int[1, Most], Drawn.Of), static run =>
        {
            var (seed, first, steps) = run;
            var walker = new RandomWalker(seed, first);
            var generator = new RandomDataGenerator(seed);
            var state = new RandomWalkerState(first);
            for (var step = 0; step < steps; step++)
            {
                state = new(state.Last + (generator.RandomNumber() - Half));
                if (walker.Next().CompareTo(state.Last) != 0)
                {
                    return false;
                }
            }

            return true;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
