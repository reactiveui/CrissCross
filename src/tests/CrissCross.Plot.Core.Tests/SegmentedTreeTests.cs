// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using static CrissCross.Plot.Core.Tests.RangeStoreCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>SegmentedTree</c>.</summary>
public sealed class SegmentedTreeTests
{
    /// <summary>Checks a range tree refuses what it cannot hold.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SegmentedTree_RefusesBadData()
    {
        var tree = new SegmentedTree<double>();

        await Assert.That(static () => new SegmentedTree<TimeSpan>()).Throws<ArgumentOutOfRangeException>();
        await Assert.That(() => tree.SetSourceArray(null!)).Throws<ArgumentNullException>();
        await Assert.That(() => tree.SetSourceArray([])).Throws<ArgumentOutOfRangeException>();
        await Assert.That(async () => await tree.SetSourceAsync(null!)).Throws<ArgumentNullException>();

        await tree.SetSourceAsync([DataHelperCases.Maximum, 0, 1]);
        tree.MinMaxRangeQuery(0, DataHelperCases.Pair, out var lowest, out var highest);

        await Assert.That(Drawn.Of(lowest, highest)).IsEqualTo(Drawn.Of(0D, (double)DataHelperCases.Maximum));
        await Assert.That(() => tree.UpdateElement(-1, 0)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(() => tree.UpdateElement(tree.SourceArray.Count, 0)).Throws<ArgumentOutOfRangeException>();

        tree.TreesReady = false;
        tree.UpdateTreesInBackground();

        await Assert.That(() => tree.TreesReady).Eventually(static ready => ready.IsTrue(), TimeSpan.FromSeconds(DataHelperCases.Maximum));
    }

    /// <summary>Checks replacing the values in the background gives the answers of the new ones.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SegmentedTree_TakesNewValuesAsynchronously()
    {
        double[] values = [3, 1, 4, 1, 5, 9, 2];
        SegmentedTree<double> tree = new([0]);
        await tree.SetSourceAsync(values);
        await Assert.That(tree.TreesReady).IsTrue();
        await Assert.That(Answers(tree, values)).IsTrue();
    }

    /// <summary>Checks the tree refuses missing and empty arrays and values that are not numbers, and stays unready after a failed build.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SegmentedTree_RefusesWhatItCannotHold()
    {
        SegmentedTree<double> tree = new([1]);
        await Assert.That(() => tree.SetSourceArray(null!)).Throws<ArgumentNullException>();
        await Assert.That(() => tree.SetSourceAsync(null!)).Throws<ArgumentNullException>();
        await Assert.That(() => tree.UpdateRange(0, 1, null!)).Throws<ArgumentNullException>();
        await Assert.That(() => tree.UpdateData(null!)).Throws<ArgumentNullException>();
        await Assert.That(() => tree.UpdateElement(1, 0)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(static () => new SegmentedTree<Unnumbered>()).Throws<ArgumentOutOfRangeException>();
        tree.UpdateRange(0, 0, []);
        await Assert.That(() => tree.SetSourceArray([])).Throws<ArgumentOutOfRangeException>();
        await Assert.That(tree.TreesReady).IsFalse();
    }

    /// <summary>Checks a rebuild asked for in the background finishes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SegmentedTree_RebuildsInTheBackground()
    {
        SegmentedTree<double> tree = new([1, RangeStoreCases.Reach]);
        tree.TreesReady = false;
        tree.UpdateTreesInBackground();
        using CancellationTokenSource limit = new(TimeSpan.FromSeconds(RangeStoreCases.Reach));
        using PeriodicTimer timer = new(TimeSpan.FromMilliseconds(1));
        while (!tree.TreesReady)
        {
            _ = await timer.WaitForNextTickAsync(limit.Token);
        }

        await Assert.That(Answers(tree, [1, RangeStoreCases.Reach])).IsTrue();
    }
}
