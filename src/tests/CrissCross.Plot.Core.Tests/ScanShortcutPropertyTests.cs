// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the faster ways of reading arrays answer as reading each value does.</summary>
public sealed class ScanShortcutPropertyTests
{
    /// <summary>The most values, which is enough for several vectors and a part of one.</summary>
    private const int Most = 70;

    /// <summary>The furthest a value is from zero.</summary>
    private const int Reach = 100;

    /// <summary>One value in this many is missing or infinite.</summary>
    private const int OddEvery = 40;

    /// <summary>The values that are missing or infinite.</summary>
    private static readonly double[] _odd = [double.NaN, double.PositiveInfinity, double.NegativeInfinity];

    /// <summary>Gets values, a few of which are missing or infinite.</summary>
    private static Gen<double[]> Values { get; } =
        Gen.Select(Gen.Int[-Reach, Reach], Gen.Int[0, OddEvery], static (value, odd) => odd < _odd.Length ? _odd[odd] : value).Array[1, Most];

    /// <summary>Checks a tree that is not ready gives the ends the comparer of the values gives, NaN being the lowest.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnreadyTreeOfNumbers_MatchesTheComparer()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Values, Gen.Int[0, Most], Gen.Int[0, Most], Drawn.Of), static input =>
        {
            var (values, one, other) = input;
            var first = Math.Min(one % values.Length, other % values.Length);
            var last = Math.Max(one % values.Length, other % values.Length);
            return MatchesComparer(values, first, last) && MatchesComparer(Array.ConvertAll(values, static value => (float)value), first, last);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks an order check gives the same answer for an array, a list and values read one at a time.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsAscending_AnswersAlikeForEveryCollection()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[-Reach, Reach].Array[0, Most], Gen.Bool, Drawn.Of), static input =>
        {
            var (values, isSorted) = input;
            if (isSorted)
            {
                Array.Sort(values);
            }

            var expected = values.Length > 0;
            for (var index = 1; index < values.Length; index++)
            {
                expected &= values[index] >= values[index - 1];
            }

            List<int> list = [.. values];
            return values.IsAscending(null) == expected
                && list.IsAscending(null) == expected
                && new Queue<int>(values).IsAscending(null) == expected
                && DataSourceExtensions.IsSpanAscending(values, Comparer<int>.Default) == expected;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the range of a heatmap is that of its real values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HeatmapDataRange_CountsRealValuesOnly()
    {
        var checks = PropertyCheck.Holds(Values, static values =>
        {
            RectangularGrid<double> grid = new([values]);
            var low = double.PositiveInfinity;
            var high = double.NegativeInfinity;
            foreach (var value in values)
            {
                low = double.IsFinite(value) ? Math.Min(low, value) : low;
                high = double.IsFinite(value) ? Math.Max(high, value) : high;
            }

            var range = Heatmap.GetDataRange(grid);
            return low > high ? range == default : range == new Range(low, high);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a heatmap that fills its color array again shows the colors a new heatmap shows.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HeatmapUpdate_AfterAChange_MatchesANewHeatmap()
    {
        using Plot changed = new();
        using Plot fresh = new();
        RectangularGrid<double> values = new([[0, 1], [1, 0]]);
        var map = changed.Add.Heatmap(values);
        var before = changed.GetImage(Most, Most).GetImageBytes();

        values[0, 0] = 1;
        values[0, 1] = double.NaN;
        map.Update();
        _ = fresh.Add.Heatmap(values.Clone());

        var after = changed.GetImage(Most, Most).GetImageBytes();
        await Assert.That(after).IsEquivalentTo(fresh.GetImage(Most, Most).GetImageBytes());
        await Assert.That(after.AsSpan().SequenceEqual(before)).IsFalse();
    }

    /// <summary>Checks one range of an unready tree against the comparer.</summary>
    /// <typeparam name="T">The type of the values.</typeparam>
    /// <param name="values">The values.</param>
    /// <param name="first">The first index.</param>
    /// <param name="last">The last index.</param>
    /// <returns>Whether the ends match.</returns>
    private static bool MatchesComparer<T>(T[] values, int first, int last)
        where T : struct, IComparable, IConvertible
    {
        var lowest = values[first];
        var highest = values[first];
        for (var index = first; index <= last; index++)
        {
            lowest = Comparer<T>.Default.Compare(values[index], lowest) < 0 ? values[index] : lowest;
            highest = Comparer<T>.Default.Compare(values[index], highest) > 0 ? values[index] : highest;
        }

        SegmentedTree<T> tree = new([.. values]) { TreesReady = false };
        tree.MinMaxRangeQuery(first, last, out var low, out var high);
        return low.CompareTo(lowest.ToDouble(null)) == 0 && high.CompareTo(highest.ToDouble(null)) == 0;
    }
}
