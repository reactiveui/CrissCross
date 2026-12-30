// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataGenerators;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="RandomWalker2DState"/> through the walk that changes it.</summary>
public sealed class RandomWalker2DStatePropertyTests
{
    /// <summary>The most steps.</summary>
    private const int Most = 30;

    /// <summary>Checks the walk follows from its seed and never steps more than one along an axis.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Next_IsTheSameForTheSameSeed()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int, Gen.Int[1, Most], Drawn.Of), static run =>
        {
            var (seed, steps) = run;
            var walker = new RandomWalker2D(seed);
            var again = new RandomWalker2D(seed);
            var state = default(RandomWalker2DState);
            for (var step = 0; step < steps; step++)
            {
                var place = walker.Next();
                state = state with { VelocityX = place.X - state.X, VelocityY = place.Y - state.Y };
                state = state with { X = place.X, Y = place.Y };
                if (place != again.Next() || Math.Abs(state.VelocityX) > 1 || Math.Abs(state.VelocityY) > 1)
                {
                    return false;
                }
            }

            return true;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
