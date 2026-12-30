// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Collections;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="CircularBufferState"/> and that a buffer starts from the places it is given.</summary>
public sealed class CircularBufferStatePropertyTests
{
    /// <summary>The most items in a full buffer.</summary>
    private const int MostItems = 6;

    /// <summary>Checks that a full buffer started part way round reads from there, and that a change of end keeps the start.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FullBuffer_ReadsFromItsStart()
    {
        var input = Gen.Select(Gen.Int[0, MostItems].Array[1, MostItems], Gen.Int[0, MostItems - 1], Gen.Int[0, MostItems], Drawn.Of);

        var checks = PropertyCheck.Holds(input, static run =>
        {
            var (items, pick, added) = run;
            var start = pick % items.Length;
            var buffer = new CircularBuffer<int>([.. items], items.Length, start, start);
            int[] model = [.. items[start..], .. items[..start]];
            var state = new CircularBufferState(start, 0) with { End = added };
            var before = buffer.SequenceEqual(model);
            buffer.Add(added);
            int[] after = [.. model[1..], added];
            return before && buffer.SequenceEqual(after) && state.Start == start && state.End == added;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
