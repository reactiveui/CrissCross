// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the stores that answer range questions against a walk along a plain array.</summary>
internal static class RangeStoreCases
{
    /// <summary>The most values.</summary>
    internal const int Most = 40;

    /// <summary>The largest value.</summary>
    internal const int Reach = 30;

    /// <summary>The most changes made.</summary>
    internal const int Changes = 5;

    /// <summary>Generates values.</summary>
    internal static readonly Gen<double[]> SampleValues = Gen.Int[-Reach, Reach].Select(static value => (double)value).Array[1, Most];

    /// <summary>Generates changes: what kind, where, how far and to what.</summary>
    internal static readonly Gen<Drawn<int, int, int, int>[]> SampleChanges =
        Gen.Select(Gen.Int[0, 3], Gen.Int[0, Most], Gen.Int[0, Most], Gen.Int[-Reach - Reach, Reach + Reach], Drawn.Of)
            .Select(static input => Drawn.Of(input.First, input.Second, input.Third, input.Fourth))
            .Array[0, Changes];

    /// <summary>Finds the extremes between two places, both included.</summary>
    /// <param name="values">The values.</param>
    /// <param name="from">The first place.</param>
    /// <param name="to">The last place.</param>
    /// <returns>The least and greatest.</returns>
    internal static Drawn<double, double> Walk(double[] values, int from, int to)
    {
        var low = double.PositiveInfinity;
        var high = double.NegativeInfinity;
        for (var index = from; index <= to; index++)
        {
            low = Math.Min(low, values[index]);
            high = Math.Max(high, values[index]);
        }

        return new(low, high);
    }

    /// <summary>Checks every range of a tree against the array.</summary>
    /// <param name="tree">The tree.</param>
    /// <param name="model">The array.</param>
    /// <returns>Whether all agree.</returns>
    internal static bool Answers(SegmentedTree<double> tree, double[] model)
    {
        for (var from = 0; from < model.Length; from++)
        {
            for (var to = from; to < model.Length; to++)
            {
                tree.MinMaxRangeQuery(from, to, out var low, out var high);
                var expected = Walk(model, from, to);
                if (low.CompareTo(expected.First) != 0 || high.CompareTo(expected.Second) != 0)
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>Makes one change to a tree and its array.</summary>
    /// <param name="tree">The tree.</param>
    /// <param name="model">The array.</param>
    /// <param name="kind">The kind of change.</param>
    /// <param name="first">One place.</param>
    /// <param name="second">Another.</param>
    /// <param name="value">The new value.</param>
    internal static void Change(SegmentedTree<double> tree, double[] model, int kind, int first, int second, double value)
    {
        var from = Math.Min(first, second);
        var to = Math.Max(first, second) + 1;
        var fresh = new double[to - from];
        for (var index = 0; index < fresh.Length; index++)
        {
            fresh[index] = value - index;
        }

        if (kind == 0)
        {
            tree.UpdateElement(first, value);
            model[first] = value;
            return;
        }

        if (kind == 1)
        {
            // Values are taken from part way into the new data.
            var padded = new double[fresh.Length + 1];
            fresh.CopyTo(padded, 1);
            tree.UpdateRange(from, to, padded, 1);
        }
        else if (kind == 1 + 1)
        {
            tree.UpdateData(from, fresh);
        }
        else
        {
            from = 0;
            tree.UpdateData(fresh);
        }

        fresh.CopyTo(model, from);
    }

    /// <summary>A value that can be compared but has no number.</summary>
    internal readonly record struct Unnumbered : IComparable
    {
        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public int CompareTo(object? obj) => 0;
    }
}
