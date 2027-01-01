// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.TickGenerators;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <see cref="EvenlySpacedMinorTickGenerator"/>.</summary>
public sealed class EvenlySpacedMinorTickGeneratorTests
{
    /// <summary>The number of minor spaces between two major ticks.</summary>
    private const int Spaces = 4;

    /// <summary>The distance between two minor ticks.</summary>
    private const double Step = 1D / Spaces;

    /// <summary>A number of spaces that gives more positions than are collected without an array.</summary>
    private const int ManySpaces = 200;

    /// <summary>Checks the positions before, between and after the major ticks are collected, as far as they are in view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Collect_FillsTheSpacesInView()
    {
        double[] expected = [-Step, Step, Step + Step, 1 - Step, 1 + Step, 1 + Step + Step];
        var found = new double[ManySpaces];
        var count = EvenlySpacedMinorTickGenerator.Collect([0, 1], new(expected[0], expected[^1]), Spaces, found);

        await Assert.That(found.AsSpan(0, count).SequenceEqual(expected)).IsTrue();
    }

    /// <summary>Checks positions that do not fit are counted, so that the caller can make room for them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Collect_WithoutRoom_StillCounts()
    {
        var found = new double[1];
        var count = EvenlySpacedMinorTickGenerator.Collect([0, 1], new(0, 1), Spaces, found);

        await Assert.That(count).IsEqualTo(Spaces - 1);
        await Assert.That(found[0]).IsEqualTo(Step);
    }

    /// <summary>Checks one major tick, or none, has no spacing to divide.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Collect_WithoutASpacing_FindsNothing()
    {
        await Assert.That(EvenlySpacedMinorTickGenerator.Collect(null, new(0, 1), Spaces, default)).IsEqualTo(0);
        await Assert.That(EvenlySpacedMinorTickGenerator.Collect([1], new(0, 1), Spaces, default)).IsEqualTo(0);
    }

    /// <summary>Checks a great many positions are all given, in order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetMinorTicks_ManyPositions_GivesAllOfThem()
    {
        double[] ticks = [.. new EvenlySpacedMinorTickGenerator(ManySpaces).GetMinorTicks([0, 1, 1 + 1], new(0, 1 + 1))];
        double[] sorted = [.. ticks];
        Array.Sort(sorted);

        await Assert.That(ticks.Length).IsEqualTo((ManySpaces - 1) * (1 + 1));
        await Assert.That(ticks.AsSpan().SequenceEqual(sorted)).IsTrue();
    }
}
