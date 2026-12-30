// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using CrissCross.Plot.DataSources;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks every data source of each kind against the same arrays of numbers.</summary>
internal static class DataSourceContractCases
{
    /// <summary>The largest value.</summary>
    internal const int Largest = 50;

    /// <summary>The most values.</summary>
    internal const int Maximum = 12;

    /// <summary>The width and height of a picture.</summary>
    internal const int Size = 200;

    /// <summary>The number of halves in one.</summary>
    internal const int Two = 2;

    /// <summary>The largest rounding error allowed.</summary>
    internal const double Tolerance = 1e-9;

    /// <summary>Makes heights.</summary>
    internal static readonly Gen<double[]> Heights = Gen.Int[-Largest, Largest].Select(static value => (double)value).Array[Two, Maximum];

    /// <summary>Backs <see cref="Scatters"/>.</summary>
    private static readonly Func<double[], double[], IScatterSource>[] _scatters = [
        static (xs, ys) => new ScatterSourceDoubleArray(xs, ys),
        static (xs, ys) => new ScatterSourceCoordinatesArray(Points(xs, ys)),
        static (xs, ys) => new ScatterSourceCoordinatesList([.. Points(xs, ys)]),
        static (xs, ys) => new ScatterSourceGenericArray<double, double>(xs, ys),
        static (xs, ys) => new ScatterSourceGenericList<double, double>([.. xs], [.. ys]),
        static (xs, ys) => new CacheScatterLimitsDecorator(new ScatterSourceDoubleArray(xs, ys)),
    ];

    /// <summary>Backs <see cref="Signals"/>.</summary>
    private static readonly Func<double[], double, ISignalSource>[] _signals = [
        static (ys, period) => new SignalSourceDouble(ys, period),
        static (ys, period) => new FastSignalSourceDouble(ys, period),
        static (ys, period) => new SignalSourceGenericArray<double>(ys, period),
        static (ys, period) => new SignalSourceGenericList<double>(new List<double>(ys), period),
        static (ys, period) => new SignalConstSource<double>(ys, period),
    ];

    /// <summary>Gets each way of holding points, from their coordinates.</summary>
    internal static Func<double[], double[], IScatterSource>[] Scatters => [.. _scatters];

    /// <summary>Gets each way of holding evenly spaced heights.</summary>
    internal static Func<double[], double, ISignalSource>[] Signals => [.. _signals];

    /// <summary>Checks two views hold the same values, read through the plain enumerator.</summary>
    /// <param name="first">One view.</param>
    /// <param name="second">The other.</param>
    /// <returns>Whether they do.</returns>
    internal static bool Same(IReadOnlyList<double> first, IReadOnlyList<double> second)
    {
        var one = ((IEnumerable)first).GetEnumerator();
        var two = ((IEnumerable)second).GetEnumerator();
        var index = 0;
        while (one.MoveNext() && two.MoveNext())
        {
            if (one.Current is not double left || two.Current is not double right || !Near(left, right) || !Near(left, first[index]))
            {
                return false;
            }

            index++;
        }

        return index == first.Count;
    }

    /// <summary>Draws one signal.</summary>
    /// <param name="source">The source.</param>
    /// <returns>The picture.</returns>
    internal static byte[] Picture(ISignalSource source)
    {
        using var plot = new Plot();
        _ = plot.Add.Signal(source);
        return plot.GetImage(Size, Size).GetImageBytes();
    }

    /// <summary>Counts from nought.</summary>
    /// <param name="count">The number of values.</param>
    /// <returns>The values.</returns>
    internal static double[] Counting(int count)
    {
        var values = new double[count];
        for (var index = 0; index < count; index++)
        {
            values[index] = index;
        }

        return values;
    }

    /// <summary>Pairs values as points.</summary>
    /// <param name="xs">The X values.</param>
    /// <param name="ys">The Y values.</param>
    /// <returns>The points.</returns>
    internal static Coordinates[] Points(double[] xs, double[] ys)
    {
        var points = new Coordinates[xs.Length];
        for (var index = 0; index < points.Length; index++)
        {
            points[index] = new(xs[index], ys[index]);
        }

        return points;
    }

    /// <summary>Finds the smallest and largest of part of a list.</summary>
    /// <param name="values">The list.</param>
    /// <param name="first">The first position.</param>
    /// <param name="last">The last position.</param>
    /// <returns>The smallest and largest.</returns>
    internal static Drawn<double, double> Extremes(double[] values, int first, int last)
    {
        var low = values[first];
        var high = values[first];
        for (var index = first; index <= last; index++)
        {
            low = Math.Min(low, values[index]);
            high = Math.Max(high, values[index]);
        }

        return new(low, high);
    }

    /// <summary>Checks two numbers are the same.</summary>
    /// <param name="actual">The number found.</param>
    /// <param name="expected">The number wanted.</param>
    /// <returns>Whether they are.</returns>
    internal static bool Near(double actual, double expected) => Math.Abs(actual - expected) < Tolerance;
}
