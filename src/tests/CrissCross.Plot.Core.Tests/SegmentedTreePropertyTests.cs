// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.RangeStoreCases;
using static CrissCross.Plot.Core.Tests.SharedRemainingContractCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="SegmentedTree{T}"/> against a plain scan of the same values.</summary>
public sealed class SegmentedTreePropertyTests
{
    /// <summary>The longest source array to try.</summary>
    private const int MaximumLength = 40;

    /// <summary>The largest sample value, kept small so that ties are common.</summary>
    private const int MaximumValue = 20;

    /// <summary>The most values in a source.</summary>
    private const int MostValues = 40;

    /// <summary>Source arrays of every length up to the maximum.</summary>
    private static readonly Gen<int[]> _sources = Gen.Int[-MaximumValue, MaximumValue].Array[1, MaximumLength];

    /// <summary>Checks a built tree answers every range as a scan does, with both ends included.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BuiltTree_MatchesAScan()
    {
        var checks = PropertyCheck.Holds(_sources, static source => MatchesScan(new(source)));

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a tree that is not ready gives the same answers as one that is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnreadyTree_MatchesAScan()
    {
        var checks = PropertyCheck.Holds(_sources, static source => MatchesScan(new(source) { TreesReady = false }));

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks replacing one value leaves the tree as if it had been built with that value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UpdateElement_MatchesAScan()
    {
        var inputs =
            from source in _sources
            from index in Gen.Int[0, source.Length - 1]
            from value in Gen.Int[-MaximumValue, MaximumValue]
            select Drawn.Of(source, index, value);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var tree = new SegmentedTree<int>([.. input.First]);
            tree.UpdateElement(input.Second, input.Third);
            return tree.SourceArray[input.Second] == input.Third && MatchesScan(tree);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks replacing part of the source changes only that part, and leaves the tree correct.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UpdateRange_MatchesAScan()
    {
        var checks = PropertyCheck.Holds(CreateReplacements(), static input =>
        {
            var tree = new SegmentedTree<int>([.. input.Source]);
            tree.UpdateRange(input.From, input.From + input.Data.Length, [0, .. input.Data], 1);
            return tree.SourceArray.SequenceEqual(Replace(input)) && MatchesScan(tree);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks new data replaces as many values as it holds, starting where it is told to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UpdateData_ReplacesAsManyValuesAsItHolds()
    {
        var checks = PropertyCheck.Holds(CreateReplacements(), static input =>
        {
            var tree = new SegmentedTree<int>([.. input.Source]);
            tree.UpdateData(input.From, input.Data);
            var fromStart = new SegmentedTree<int>([.. input.Source]);
            fromStart.UpdateData(input.Data);
            return tree.SourceArray.SequenceEqual(Replace(input))
                && MatchesScan(tree)
                && fromStart.SourceArray.SequenceEqual(Replace(input with { From = 0 }))
                && MatchesScan(fromStart);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the tree answers every range as the array would, through every kind of change.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SegmentedTree_FollowsItsArray()
    {
        var checks = PropertyCheck.Holds(Gen.Select(RangeStoreCases.SampleValues, RangeStoreCases.SampleChanges, Drawn.Of), static input =>
        {
            var (values, changes) = input;
            double[] model = [.. values];
            SegmentedTree<double> tree = new([.. values]);
            var same = Answers(tree, model);
            foreach (var (kind, first, second, value) in changes)
            {
                if (!same)
                {
                    break;
                }

                RangeStoreCases.Change(tree, model, kind, first % model.Length, second % model.Length, value);
                same = Answers(tree, model);
            }

            tree.TreesReady = false;
            return same && Answers(tree, model);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a tree of extremes answers after its data is replaced, whether built at once or behind.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SegmentedTrees_FollowTheirData()
    {
        double[] data = [3, 1, 4, 1, 5, 9, 2, 6];
        SegmentedTree<double> tree = new();
        await tree.SetSourceAsync(data);
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, data.Length - 1], Gen.Int[0, data.Length - 1], Drawn.Of), input =>
        {
            var from = Math.Min(input.First, input.Second);
            var to = Math.Max(input.First, input.Second);
            tree.UpdateTrees();
            tree.MinMaxRangeQuery(from, to, out var low, out var high);
            var span = data.AsSpan(from, to - from + 1);
            var least = span[0];
            var greatest = span[0];
            foreach (var value in span)
            {
                least = Math.Min(least, value);
                greatest = Math.Max(greatest, value);
            }

            return Math.Abs(low - least) < SharedRemainingContractCases.Tolerance && Math.Abs(high - greatest) < SharedRemainingContractCases.Tolerance;
        });

        tree.TreesReady = false;
        tree.UpdateTreesInBackground();
        using CancellationTokenSource timeout = new(TimeSpan.FromSeconds(TimeoutSeconds));
        using PeriodicTimer timer = new(TimeSpan.FromMilliseconds(1));
        while (!tree.TreesReady)
        {
            _ = await timer.WaitForNextTickAsync(timeout.Token);
        }

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(tree.TreesReady).IsTrue();
    }

    /// <summary>Checks ranges after a tree of one size takes a source of another.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NewSource_ReplacesEveryNode()
    {
        var values = Gen.Int[-99, 99].Array[1, MostValues];

        var checks = PropertyCheck.Holds(Gen.Select(values, values, Drawn.Of), static run =>
        {
            var (first, second) = run;
            var tree = new SegmentedTree<int>([.. first]);
            tree.SetSourceArray([.. second]);
            tree.MinMaxRangeQuery(0, second.Length - 1, out var low, out var high);
            var sorted = (int[])second.Clone();
            Array.Sort(sorted);
            return low.CompareTo(sorted[0]) == 0 && high.CompareTo(sorted[^1]) == 0;
        });

        var empty = SegmentedTreeNodes<int>.Empty;
        var changed = empty with { Size = MostValues };

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(changed.Minimums).IsSameReferenceAs(empty.Minimums);
        await Assert.That(changed.Maximums).IsSameReferenceAs(empty.Maximums);
        await Assert.That(empty.Size).IsEqualTo(0);
    }

    /// <summary>Makes replacements that fit inside their source array, including empty and whole ones.</summary>
    /// <returns>The generator.</returns>
    private static Gen<Replacement> CreateReplacements() =>
        from source in _sources
        from start in Gen.Int[0, source.Length]
        from end in Gen.Int[start, source.Length]
        from whole in Gen.Int[0, MaximumValue]
        let first = whole == 0 ? 0 : start
        let last = whole == 0 ? source.Length : end
        from data in Gen.Int[-MaximumValue, MaximumValue].Array[last - first]
        select new Replacement(source, first, data);

    /// <summary>Applies a replacement to a copy of its source.</summary>
    /// <param name="input">The replacement.</param>
    /// <returns>The expected values.</returns>
    private static int[] Replace(Replacement input)
    {
        int[] expected = [.. input.Source];
        input.Data.CopyTo(expected, input.From);
        return expected;
    }

    /// <summary>Compares every range of a tree with a scan.</summary>
    /// <param name="tree">The tree.</param>
    /// <returns>Whether every range matches.</returns>
    private static bool MatchesScan(SegmentedTree<int> tree)
    {
        var source = tree.SourceArray;
        for (var first = 0; first < source.Count; first++)
        {
            var lowest = source[first];
            var highest = source[first];
            for (var last = first; last < source.Count; last++)
            {
                lowest = Math.Min(lowest, source[last]);
                highest = Math.Max(highest, source[last]);
                tree.MinMaxRangeQuery(first, last, out var actualLowest, out var actualHighest);
                if (!Exactly.Same(actualLowest, lowest) || !Exactly.Same(actualHighest, highest))
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>New values for part of a source array.</summary>
    /// <param name="Source">The original values.</param>
    /// <param name="From">The first index to replace.</param>
    /// <param name="Data">The new values.</param>
    private sealed record Replacement(int[] Source, int From, int[] Data);
}
