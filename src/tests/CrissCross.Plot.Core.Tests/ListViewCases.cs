// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the list views and uneven sources against the plain arrays they read.</summary>
internal static class ListViewCases
{
    /// <summary>The most values.</summary>
    internal const int Most = 6;

    /// <summary>The largest value.</summary>
    internal const int Reach = 20;

    /// <summary>Generates arrays, which may differ in length.</summary>
    internal static readonly Gen<double[]> SampleValues = Gen.Int[-Reach, Reach].Select(static value => (double)value).Array[0, Most];

    /// <summary>Gets whether a view holds the values of an array, by count, by index and in order.</summary>
    /// <typeparam name="T">The type of the values.</typeparam>
    /// <param name="view">The view.</param>
    /// <param name="expected">The array.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    internal static bool Same<T>(IReadOnlyList<T> view, T[] expected)
    {
        if (view.Count != expected.Length)
        {
            return false;
        }

        var walked = 0;
        foreach (var value in view)
        {
            if (walked >= expected.Length
                || !EqualityComparer<T>.Default.Equals(value, expected[walked])
                || !EqualityComparer<T>.Default.Equals(view[walked], expected[walked]))
            {
                return false;
            }

            walked++;
        }

        return walked == expected.Length;
    }

    /// <summary>Gets whether a view refuses an index.</summary>
    /// <param name="view">The view.</param>
    /// <param name="index">The index.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    internal static bool Refuses(IReadOnlyList<double> view, int index)
    {
        try
        {
            _ = view[index];
            return false;
        }
        catch (Exception exception) when (exception is ArgumentOutOfRangeException or IndexOutOfRangeException)
        {
            return true;
        }
    }

    /// <summary>Gets whether a source holds the pairs of two arrays.</summary>
    /// <param name="source">The source.</param>
    /// <param name="xs">The positions across.</param>
    /// <param name="ys">The positions up.</param>
    /// <param name="pairs">The number of pairs.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    internal static bool Holds(IScatterSource source, double[] xs, double[] ys, int pairs)
    {
        var data = (IDataSource)source;
        var points = source.GetScatterPoints();
        if (data.Length != pairs || data.PreferCoordinates || points.Count != pairs)
        {
            return false;
        }

        for (var index = 0; index < pairs; index++)
        {
            Coordinates pair = new(xs[index], ys[index]);
            if (points[index] != pair)
            {
                return false;
            }
        }

        return true;
    }
}
