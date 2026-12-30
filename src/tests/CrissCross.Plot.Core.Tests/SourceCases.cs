// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks each data source against the plain arrays it was made from.</summary>
internal static class SourceCases
{
    /// <summary>The most points.</summary>
    internal const int Most = 9;

    /// <summary>The largest value, in halves.</summary>
    internal const int Reach = 12;

    /// <summary>The number of halves in one.</summary>
    internal const float Halves = 2;

    /// <summary>The number of halves in a whole.</summary>
    internal const int HalvesInOne = 2;

    /// <summary>The ends of the view on both axes.</summary>
    internal const double View = 10;

    /// <summary>The number of kinds of source made from points.</summary>
    internal const int ScatterKinds = 6;

    /// <summary>The number of kinds of evenly spaced source.</summary>
    internal const int SignalKinds = 5;

    /// <summary>The number of kinds of source with sorted positions.</summary>
    internal const int SortedKinds = 3;

    /// <summary>The points kept by each step of the fast signal cache.</summary>
    internal const int CachePeriod = 2;

    /// <summary>The share by which two numbers may differ and still be the same.</summary>
    internal const double Close = 1e-9;

    /// <summary>Generates a value.</summary>
    internal static readonly Gen<float> Value = Gen.Int[-Reach, Reach].Select(static halves => halves / Halves);

    /// <summary>Generates a list of points.</summary>
    internal static readonly Gen<Drawn<float, float>[]> SamplePoints = Gen.Select(Value, Value, Drawn.Of).Array[1, Most];

    /// <summary>Generates a place and reach to search from, and the two ends of the part shown.</summary>
    internal static readonly Gen<Drawn<float, float, int, int, int>> SampleSearch =
        Gen.Select(Value, Value, Gen.Int[0, 3], Gen.Int[0, Most - 1], Gen.Int[0, Most - 1], Drawn.Of);

    /// <summary>Generates scales and offsets.</summary>
    internal static readonly Gen<Drawn<int, int, float, float>> Placed =
        Gen.Select(Gen.Int[0, 3], Gen.Int[0, 3], Value, Value, Drawn.Of).Select(static input => Drawn.Of(input.First, input.Second, input.Third, input.Fourth));

    /// <summary>Backs <see cref="Scales"/>.</summary>
    private static readonly double[] _scales = [1, 2, -1, 0.5];

    /// <summary>Backs <see cref="Reaches"/>.</summary>
    private static readonly float[] _reaches = [3.14159F, 37.73F, 191.3F, 4000.7F];

    /// <summary>Gets scales an axis.</summary>
    internal static double[] Scales => [.. _scales];

    /// <summary>Gets the reaches of a search, in pixels, none of which a point falls on exactly.</summary>
    internal static float[] Reaches => [.. _reaches];

    /// <summary>Draws an empty plot to learn how many pixels a unit takes.</summary>
    /// <returns>The render.</returns>
    internal static RenderDetails Details()
    {
        using var plot = new Plot();
        plot.Axes.SetLimits(-View, View, -View, View);
        plot.RenderInMemory();
        return plot.LastRender;
    }

    /// <summary>Orders two indexes and keeps them inside the data.</summary>
    /// <param name="count">The number of points.</param>
    /// <param name="first">One index.</param>
    /// <param name="second">The other.</param>
    /// <returns>The first and last shown.</returns>
    internal static Drawn<int, int> Shown(int count, int first, int second) =>
        new(Math.Min(first % count, second % count), Math.Max(first % count, second % count));

    /// <summary>Finds the extremes of points by looking at each.</summary>
    /// <param name="points">The points.</param>
    /// <returns>The least and greatest of each coordinate.</returns>
    internal static Drawn<double, double, double, double> Extremes(Drawn<double, double>[] points)
    {
        var left = double.PositiveInfinity;
        var right = double.NegativeInfinity;
        var bottom = double.PositiveInfinity;
        var top = double.NegativeInfinity;
        foreach (var (x, y) in points)
        {
            left = Math.Min(left, x);
            right = Math.Max(right, x);
            bottom = Math.Min(bottom, y);
            top = Math.Max(top, y);
        }

        return new(left, right, bottom, top);
    }

    /// <summary>Makes a source of points.</summary>
    /// <param name="kind">Which kind.</param>
    /// <param name="points">The points.</param>
    /// <returns>The source.</returns>
    internal static IScatterSource Points(int kind, Drawn<float, float>[] points)
    {
        var xs = new double[points.Length];
        var ys = new double[points.Length];
        var narrow = new float[points.Length];
        var tall = new float[points.Length];
        var pairs = new Coordinates[points.Length];
        for (var index = 0; index < points.Length; index++)
        {
            xs[index] = points[index].First;
            ys[index] = points[index].Second;
            narrow[index] = points[index].First;
            tall[index] = points[index].Second;
            pairs[index] = new(xs[index], ys[index]);
        }

        return kind switch
        {
            0 => new ScatterSourceDoubleArray(xs, ys),
            1 => new ScatterSourceCoordinatesArray(pairs),
            CachePeriod => new ScatterSourceCoordinatesList([.. pairs]),
            SortedKinds => new ScatterSourceGenericArray<float, double>(narrow, ys),
            SignalKinds - 1 => new ScatterSourceGenericList<double, float>([.. xs], [.. tall]),
            _ => new CacheScatterLimitsDecorator(new ScatterSourceDoubleArray(xs, ys)),
        };
    }

    /// <summary>Makes an evenly spaced source.</summary>
    /// <param name="kind">Which kind.</param>
    /// <param name="values">The values.</param>
    /// <param name="period">The distance between them.</param>
    /// <returns>The source.</returns>
    internal static ISampledSignalSource Signal(int kind, double[] values, double period)
    {
        var narrow = new float[values.Length];
        for (var index = 0; index < values.Length; index++)
        {
            narrow[index] = (float)values[index];
        }

        return kind switch
        {
            0 => new SignalSourceDouble(values, period),
            1 => new SignalSourceGenericArray<float>(narrow, period),
            CachePeriod => new SignalSourceGenericList<float>(narrow, period),
            SortedKinds => new FastSignalSourceDouble(values, period, CachePeriod),
            _ => new SignalConstSource<double>(values, period),
        };
    }

    /// <summary>Makes a source with sorted positions.</summary>
    /// <param name="kind">Which kind.</param>
    /// <param name="xs">The positions.</param>
    /// <param name="ys">The values.</param>
    /// <returns>The source.</returns>
    internal static ISignalXYSource Sorted(int kind, double[] xs, double[] ys)
    {
        var narrow = new float[ys.Length];
        for (var index = 0; index < ys.Length; index++)
        {
            narrow[index] = (float)ys[index];
        }

        return kind switch
        {
            0 => new SignalXYSourceDoubleArray(xs, ys),
            1 => new SignalXYSourceGenericArray<double, float>(xs, narrow),
            _ => new SignalXYSourceGenericList<double, float>(xs, narrow),
        };
    }

    /// <summary>Checks index and range lookups against a walk along the arrays.</summary>
    /// <param name="source">The source.</param>
    /// <param name="xs">The positions.</param>
    /// <param name="ys">The values.</param>
    /// <param name="shown">The first and last shown.</param>
    /// <param name="search">The search.</param>
    /// <param name="placed">The scales and offsets.</param>
    /// <returns>Whether they agree.</returns>
    internal static bool Looks(
        ISignalXYSource source,
        double[] xs,
        double[] ys,
        Drawn<int, int> shown,
        Drawn<float, float, int, int, int> search,
        Drawn<int, int, float, float> placed)
    {
        var found = shown.First;
        while (found < shown.Second && (xs[found] * Math.Abs(Scales[placed.First])) + placed.Third < search.First)
        {
            found++;
        }

        var (from, to) = Shown(xs.Length, search.Fourth, search.Fifth);
        var low = double.MaxValue;
        var high = double.MinValue;
        for (var index = from; index <= to; index++)
        {
            low = Math.Min(low, ys[index]);
            high = Math.Max(high, ys[index]);
        }

        var (index2, range) = LookUp(source, search.First, from, to);
        return index2 == found
            && Near(range.Value1, (low * Scales[placed.Second]) + placed.Fourth)
            && Near(range.Value2, (high * Scales[placed.Second]) + placed.Fourth);
    }

    /// <summary>Asks a sorted source for the point at a position, and for the values between two points.</summary>
    /// <param name="source">The source, of one of the kinds that <see cref="Sorted"/> makes.</param>
    /// <param name="x">The position.</param>
    /// <param name="from">The first point.</param>
    /// <param name="to">The last point.</param>
    /// <returns>The index and the range.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The source is of another kind.</exception>
    internal static Drawn<int, CoordinateRange> LookUp(ISignalXYSource source, double x, int from, int to) => source switch
    {
        SignalXYSourceDoubleArray doubles => new(doubles.GetIndex(x), doubles.GetRangeY(from, to)),
        SignalXYSourceGenericArray<double, float> array => new(array.GetIndex(x), array.GetRangeY(from, to)),
        SignalXYSourceGenericList<double, float> list => new(list.GetIndex(x), list.GetRangeY(from, to)),
        _ => throw new ArgumentOutOfRangeException(nameof(source)),
    };

    /// <summary>Checks a source finds the nearest point both ways.</summary>
    /// <param name="source">The source.</param>
    /// <param name="shown">The points shown.</param>
    /// <param name="first">The index of the first of them.</param>
    /// <param name="search">The search.</param>
    /// <param name="details">The render.</param>
    /// <returns>Whether both agree with a search of every point.</returns>
    internal static bool Nearest(
        IGetNearest source,
        Drawn<double, double>[] shown,
        int first,
        Drawn<float, float, int, int, int> search,
        in RenderDetails details)
    {
        var location = new Coordinates(search.First, search.Second);
        return Agrees(source.GetNearest(location, details, Reaches[search.Third]), shown, first, search, details, false)
            && Agrees(source.GetNearestX(location, details, Reaches[search.Third]), shown, first, search, details, true);
    }

    /// <summary>Checks an answer is as near as the nearest point found by measuring every one.</summary>
    /// <param name="found">The answer.</param>
    /// <param name="shown">The points shown.</param>
    /// <param name="first">The index of the first of them.</param>
    /// <param name="search">The search.</param>
    /// <param name="details">The render.</param>
    /// <param name="across">Whether only the horizontal distance counts.</param>
    /// <returns>Whether they agree.</returns>
    internal static bool Agrees(
        DataPoint found,
        Drawn<double, double>[] shown,
        int first,
        Drawn<float, float, int, int, int> search,
        in RenderDetails details,
        bool across)
    {
        var wide = details.DataRect.Width / (View + View);
        var high = details.DataRect.Height / (View + View);
        var best = double.PositiveInfinity;
        foreach (var (x, y) in shown)
        {
            best = Math.Min(best, Distance((x - search.First) * wide, across ? 0 : (y - search.Second) * high));
        }

        if (best > Reaches[search.Third])
        {
            return found.Index < 0;
        }

        if (found.Index < first || found.Index >= first + shown.Length)
        {
            return false;
        }

        var (atX, atY) = shown[found.Index - first];
        return Near(found.X, atX) && Near(found.Y, atY) && Near(Distance((atX - search.First) * wide, across ? 0 : (atY - search.Second) * high), best);
    }

    /// <summary>Gets the length of an offset.</summary>
    /// <param name="x">The horizontal part.</param>
    /// <param name="y">The vertical part.</param>
    /// <returns>The length.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static double Distance(double x, double y) => Math.Sqrt((x * x) + (y * y));

    /// <summary>Gets whether limits are exactly the extremes given.</summary>
    /// <param name="limits">The limits.</param>
    /// <param name="left">The least across.</param>
    /// <param name="right">The greatest across.</param>
    /// <param name="bottom">The least up.</param>
    /// <param name="top">The greatest up.</param>
    /// <returns><see langword="true"/> when they are.</returns>
    internal static bool Exact(in AxisLimits limits, double left, double right, double bottom, double top) =>
        limits.Left.CompareTo(left) == 0 && limits.Right.CompareTo(right) == 0
        && limits.Bottom.CompareTo(bottom) == 0 && limits.Top.CompareTo(top) == 0;

    /// <summary>Gets whether two numbers are the same but for rounding.</summary>
    /// <param name="first">One number.</param>
    /// <param name="second">The other.</param>
    /// <returns><see langword="true"/> when close.</returns>
    internal static bool Near(double first, double second) => Math.Abs(first - second) <= Close * Math.Max(1, Math.Abs(second));
}
