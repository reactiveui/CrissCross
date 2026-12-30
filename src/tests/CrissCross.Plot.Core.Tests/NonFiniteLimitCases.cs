// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.DataSources;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks infinite and missing values do not count towards the limits of anything that holds data.</summary>
public static class NonFiniteLimitCases
{
    /// <summary>The number of values each item holds.</summary>
    internal const int Length = 5;

    /// <summary>The largest value.</summary>
    internal const int Reach = 20;

    /// <summary>The kinds of value: finite ones are three in four of them after these three.</summary>
    internal const int Kinds = 12;

    /// <summary>The length of a signal of several blocks.</summary>
    internal const int Long = 3000;

    /// <summary>A short cache, so that cached ranges are used.</summary>
    internal const int CachePeriod = 2;

    /// <summary>A value: now and then missing or infinite.</summary>
    internal static readonly Gen<double> Value = Gen.Select(Gen.Int[0, Kinds - 1], Gen.Int[-Reach, Reach], static (kind, value) =>
        kind < Bad.Length ? Bad[kind] : value);

    /// <summary>Backs <see cref="Bad"/>.</summary>
    private static readonly double[] _bad = [double.NaN, double.PositiveInfinity, double.NegativeInfinity];

    /// <summary>Gets the values that must not count.</summary>
    internal static double[] Bad => [.. _bad];

    /// <summary>Gets items whose positions across and values up may both be bad.</summary>
    internal static Dictionary<string, Action<Plot, double[], double[]>> SamplePoints { get; } = new(StringComparer.Ordinal)
    {
        ["ScatterArrays"] = static (plot, xs, ys) => plot.Add.Scatter(xs, ys),
        ["ScatterCoordinateArray"] = static (plot, xs, ys) => plot.Add.Scatter(Pairs(xs, ys)),
        ["ScatterCoordinateList"] = static (plot, xs, ys) => plot.Add.Scatter(new List<Coordinates>(Pairs(xs, ys))),
        ["ScatterGenericArrays"] = static (plot, xs, ys) => plot.Add.Scatter(new ScatterSourceGenericArray<double, double>(xs, ys)),
        ["ScatterGenericLists"] = static (plot, xs, ys) => plot.Add.Scatter(new ScatterSourceGenericList<double, double>([.. xs], [.. ys])),
        ["Markers"] = static (plot, xs, ys) => plot.Add.Markers(xs, ys),
        ["Lollipop"] = static (plot, xs, ys) => plot.Add.Lollipop(Pairs(xs, ys)),
        ["Polygon"] = static (plot, xs, ys) => plot.Add.Polygon(Pairs(xs, ys)),
        ["StreamerXY"] = static (plot, xs, ys) =>
        {
            var streamer = plot.Add.DataStreamerXY(Length);
            for (var index = 0; index < xs.Length; index++)
            {
                streamer.Add(xs[index], ys[index]);
            }
        },
        ["Markers, one at a time"] = static (plot, xs, ys) =>
        {
            for (var index = 0; index < xs.Length; index++)
            {
                _ = plot.Add.Marker(xs[index], ys[index]);
            }
        },
        ["Lines"] = static (plot, xs, ys) =>
        {
            for (var index = 1; index < xs.Length; index++)
            {
                _ = plot.Add.Line(xs[index - 1], ys[index - 1], xs[index], ys[index]);
            }
        },
        ["Arrows"] = static (plot, xs, ys) =>
        {
            for (var index = 1; index < xs.Length; index++)
            {
                _ = plot.Add.Arrow(xs[index - 1], ys[index - 1], xs[index], ys[index]);
            }
        },
    };

    /// <summary>Gets items placed by index or by ascending positions, whose values alone may be bad.</summary>
    internal static Dictionary<string, Action<Plot, double[]>> SampleValues { get; } = new(StringComparer.Ordinal)
    {
        ["Signal"] = static (plot, ys) => plot.Add.Signal(ys),
        ["SignalFloats"] = static (plot, ys) => plot.Add.Signal(Array.ConvertAll(ys, static y => (float)y)),
        ["SignalList"] = static (plot, ys) => plot.Add.Signal((IReadOnlyList<double>)new List<double>(ys)),
        ["SignalFast"] = static (plot, ys) => plot.Add.Signal(new FastSignalSourceDouble(ys, 1, CachePeriod)),
        ["SignalConst"] = static (plot, ys) => plot.Add.SignalConst(ys),
        ["SignalXY"] = static (plot, ys) => plot.Add.SignalXY(Indexes(ys.Length), ys),
        ["Logger"] = static (plot, ys) => plot.Add.DataLogger().Add(Indexes(ys.Length), ys),
        ["Streamer"] = static (plot, ys) => plot.Add.DataStreamer(Length).Add(ys),
        ["Bars"] = static (plot, ys) => plot.Add.Bars(ys),
        ["ErrorBars"] = static (plot, ys) => plot.Add.ErrorBar(Indexes(ys.Length), ys, new double[ys.Length]),
        ["Candles"] = static (plot, ys) => plot.Add.Candlestick(Prices(ys)).Sequential = true,
        ["Ohlc"] = static (plot, ys) => plot.Add.OHLC([.. Prices(ys)]).Sequential = true,
    };

    /// <summary>Gets the items whose positions and values may both be bad.</summary>
    /// <returns>Their names.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<string> Points() => SamplePoints.Keys;

    /// <summary>Gets the items whose values may be bad.</summary>
    /// <returns>Their names.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<string> Values() => SampleValues.Keys;

    /// <summary>Fits the view to what a plot is given.</summary>
    /// <param name="fill">Adds the items.</param>
    /// <returns>The view.</returns>
    internal static AxisLimits Fit(Action<Plot> fill)
    {
        using var plot = new Plot();
        fill(plot);
        plot.Axes.AutoScale();
        return plot.Axes.GetLimits();
    }

    /// <summary>Replaces each bad value with the first, which is finite.</summary>
    /// <param name="values">The values.</param>
    /// <returns>The mended values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static double[] Mended(double[] values) => Array.ConvertAll(values, value => NumericConversion.IsReal(value) ? value : values[0]);

    /// <summary>Gets the positions of a number of values.</summary>
    /// <param name="count">The number.</param>
    /// <returns>Nought upwards.</returns>
    internal static double[] Indexes(int count)
    {
        var indexes = new double[count];
        for (var index = 0; index < count; index++)
        {
            indexes[index] = index;
        }

        return indexes;
    }

    /// <summary>Pairs positions with values.</summary>
    /// <param name="xs">The positions across.</param>
    /// <param name="ys">The values up.</param>
    /// <returns>The points.</returns>
    internal static Coordinates[] Pairs(double[] xs, double[] ys)
    {
        var points = new Coordinates[xs.Length];
        for (var index = 0; index < xs.Length; index++)
        {
            points[index] = new(xs[index], ys[index]);
        }

        return points;
    }

    /// <summary>Makes a price of each value.</summary>
    /// <param name="values">The values.</param>
    /// <returns>The prices.</returns>
    internal static OHLC[] Prices(double[] values)
    {
        var prices = new OHLC[values.Length];
        DateTime start = new(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        for (var index = 0; index < values.Length; index++)
        {
            prices[index] = new(values[index], values[index], values[index], values[index], start.AddDays(index), TimeSpan.FromDays(1));
        }

        return prices;
    }
}
