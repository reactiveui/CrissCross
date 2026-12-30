// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="RandomDataGeneratorState"/> through the generator that holds it.</summary>
public sealed class RandomDataGeneratorStatePropertyTests
{
    /// <summary>The most numbers.</summary>
    private const int Most = 20;

    /// <summary>Checks a new seed starts the numbers of that seed, whatever came before.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Seed_ReplacesTheSource()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int, Gen.Int, Gen.Int[0, Most], Drawn.Of), static run =>
        {
            var (first, second, used) = run;
            var generator = new RandomDataGenerator(first);
            for (var index = 0; index < used; index++)
            {
                _ = generator.RandomNumber();
            }

            generator.Seed(second);
            var fresh = new RandomDataGenerator(second);
            return default(RandomDataGeneratorState).Random is null && generator.RandomNumber().CompareTo(fresh.RandomNumber()) == 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
