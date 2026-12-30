// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>RandomWalker2D</c>.</summary>
public sealed class RandomWalker2DPropertyTests
{
    /// <summary>Checks a random walk repeats for the same seed, and never jumps further than its speed limit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RandomWalker2D_TakesShortSteps()
    {
        const int Steps = 50;
        var checks = PropertyCheck.Holds(Gen.Int, static seed =>
        {
            Coordinates[] path = [.. new DataGenerators.RandomWalker2D(seed).Next(Steps)];
            Coordinates[] again = [.. new DataGenerators.RandomWalker2D(seed).Next(Steps)];
            var previous = Coordinates.Origin;
            foreach (var point in path)
            {
                if (Math.Abs(point.X - previous.X) > 1 || Math.Abs(point.Y - previous.Y) > 1)
                {
                    return false;
                }

                previous = point;
            }

            return path.AsSpan().SequenceEqual(again);
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(static () => new DataGenerators.RandomWalker2D(0).Next(-1)).Throws<ArgumentOutOfRangeException>();
    }
}
