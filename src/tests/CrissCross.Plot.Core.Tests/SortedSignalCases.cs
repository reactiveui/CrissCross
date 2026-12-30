// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Models of the sources of signals whose positions are sorted.</summary>
internal static class SortedSignalCases
{
    /// <summary>The width and height of the figure.</summary>
    private const int Side = 160;

    /// <summary>The largest step between positions.</summary>
    private const int Step = 3;

    /// <summary>The furthest a value is from nought.</summary>
    private const int Reach = 20;

    /// <summary>The most samples.</summary>
    private const int Most = 60;

    /// <summary>A distance no point of the figure is further than.</summary>
    private const float Anywhere = 100_000;

    /// <summary>How close two distances must be.</summary>
    private const double Close = 1e-3;

    /// <summary>Gets sorted positions with values, how they are placed and somewhere to look.</summary>
    internal static Gen<Sample> Samples { get; } = Gen.Select(
        Gen.Select(Gen.Int[1, Step], Gen.Int[-Reach, Reach], Drawn.Of).Array[1, Most],
        Gen.Int[1, Step],
        Gen.Int[-Reach, Reach],
        Gen.Int[-Reach, Reach],
        Gen.Int[-Reach, Reach],
        static (points, scale, offset, lookX, lookY) =>
        {
            var xs = new double[points.Length];
            var ys = new double[points.Length];
            var x = 0;
            for (var i = 0; i < points.Length; i++)
            {
                var (step, value) = points[i];
                x += step;
                xs[i] = x;
                ys[i] = value;
            }

            return new Sample(xs, ys, scale, offset, new(lookX, lookY));
        });

    /// <summary>Lays out a plot that shows every placed point, and checks a rule about it.</summary>
    /// <param name="sample">The points.</param>
    /// <param name="rotated">Whether positions run up the plot.</param>
    /// <param name="rule">The rule.</param>
    /// <returns>Whether it holds.</returns>
    internal static bool OnPlot(in Sample sample, bool rotated, Func<Plot, RenderPack, IAxes, bool> rule)
    {
        var first = Placed(sample, 0).X;
        var last = Placed(sample, sample.Xs.Length - 1).X;
        var reach = (Reach * sample.Scale) + Reach;
        using var plot = new Plot();
        var along = new CoordinateRange(first - 1, last + 1);
        var up = new CoordinateRange(-reach - 1, reach + 1);
        var x = rotated ? up : along;
        var y = rotated ? along : up;
        plot.Axes.SetLimits(x.Value1, x.Value2, y.Value1, y.Value2);
        _ = plot.GetImage(Side, Side);
        using SKNoDrawCanvas canvas = new(Side, Side);
        using RenderPack pack = new(plot, new(0, Side, Side, 0), canvas);
        RenderActionChecks.LayOut(pack);
        var axes = new Axes { XAxis = plot.Axes.Bottom, YAxis = plot.Axes.Left, DataRect = pack.DataRect };
        return rule(plot, pack, axes);
    }

    /// <summary>Checks the pixels of a whole line are those of each pixel column in turn.</summary>
    /// <param name="whole">The pixels of the whole line.</param>
    /// <param name="column">The pixels of one column.</param>
    /// <param name="columns">The number of columns.</param>
    /// <returns>Whether they are.</returns>
    internal static bool AreTheColumns(IReadOnlyList<Pixel> whole, Func<int, IEnumerable<Pixel>> column, float columns)
    {
        List<Pixel> joined = [];
        for (var line = 0; line < (int)Math.Ceiling(columns); line++)
        {
            joined.AddRange(column(line));
        }

        if (joined.Count != whole.Count)
        {
            return false;
        }

        for (var i = 0; i < joined.Count; i++)
        {
            if (joined[i] != whole[i])
            {
                return false;
            }
        }

        return joined.Count > 0;
    }

    /// <summary>Checks the lowest and highest value between two indexes.</summary>
    /// <param name="sample">The points.</param>
    /// <param name="range">The range the source gives.</param>
    /// <param name="from">One index.</param>
    /// <param name="to">The other.</param>
    /// <returns>Whether it is right.</returns>
    internal static bool RangeIs(in Sample sample, in CoordinateRange range, int from, int to)
    {
        var low = double.MaxValue;
        var high = double.MinValue;
        for (var i = Math.Min(from, to); i <= Math.Max(from, to); i++)
        {
            low = Math.Min(low, Placed(sample, i).Y);
            high = Math.Max(high, Placed(sample, i).Y);
        }

        return Exactly.Same(range.Min, Math.Min(low, high)) && Exactly.Same(range.Max, Math.Max(low, high));
    }

    /// <summary>Gets the index of the first placed position at or past a position, or the last.</summary>
    /// <param name="sample">The points.</param>
    /// <param name="x">The position.</param>
    /// <returns>The index.</returns>
    internal static int IndexOf(in Sample sample, double x)
    {
        var index = 0;
        while (index < sample.Xs.Length - 1 && Placed(sample, index).X < x)
        {
            index++;
        }

        return index;
    }

    /// <summary>Checks the limits hold exactly the placed points.</summary>
    /// <param name="sample">The points.</param>
    /// <param name="limits">The limits the source gives.</param>
    /// <param name="rotated">Whether positions run up the plot.</param>
    /// <returns>Whether they do.</returns>
    internal static bool LimitsAre(in Sample sample, in AxisLimits limits, bool rotated)
    {
        var along = rotated ? limits.YRange : limits.XRange;
        var up = rotated ? limits.XRange : limits.YRange;
        return Exactly.Same(along.Min, Placed(sample, 0).X) && Exactly.Same(along.Max, Placed(sample, sample.Xs.Length - 1).X)
            && RangeIs(sample, up, 0, sample.Xs.Length - 1);
    }

    /// <summary>Checks a nearest point against every point measured one by one.</summary>
    /// <param name="sample">The points.</param>
    /// <param name="render">The render that says how long a unit is.</param>
    /// <param name="rotated">Whether positions run up the plot.</param>
    /// <param name="alongOnly">Whether only the distance across the plot counts.</param>
    /// <param name="find">Finds the nearest point within a distance.</param>
    /// <returns>Whether it is right.</returns>
    internal static bool NearestIs(in Sample sample, in RenderDetails render, bool rotated, bool alongOnly, Func<Coordinates, RenderDetails, float, DataPoint> find)
    {
        var pixelsAcross = render.PxPerUnitX;
        var pixelsUp = render.PxPerUnitY;
        var best = double.MaxValue;
        for (var i = 0; i < sample.Xs.Length; i++)
        {
            best = Math.Min(best, Distance(sample, i, rotated, alongOnly, pixelsAcross, pixelsUp));
        }

        var found = find(sample.Look, render, Anywhere);
        var none = find(sample.Look, render, 0);
        return found.IsReal && none.IsReal == (alongOnly && Exactly.Same(best, 0)) && Math.Abs(Distance(sample, found.Index, rotated, alongOnly, pixelsAcross, pixelsUp) - best) < Close;
    }

    /// <summary>Gets where a sample is placed: its position across and its value up, before any turn.</summary>
    /// <param name="sample">The points.</param>
    /// <param name="index">The sample.</param>
    /// <returns>The place.</returns>
    private static Coordinates Placed(in Sample sample, int index) =>
        new((sample.Xs[index] * sample.Scale) + sample.Offset, (sample.Ys[index] * sample.Scale) - sample.Offset);

    /// <summary>Gets how far a sample is from where the sample looks, in pixels.</summary>
    /// <param name="sample">The points.</param>
    /// <param name="index">The sample.</param>
    /// <param name="rotated">Whether positions run up the plot.</param>
    /// <param name="alongOnly">Whether only the distance across the plot counts.</param>
    /// <param name="pixelsAcross">The pixels in a unit across.</param>
    /// <param name="pixelsUp">The pixels in a unit up.</param>
    /// <returns>The distance.</returns>
    private static double Distance(in Sample sample, int index, bool rotated, bool alongOnly, double pixelsAcross, double pixelsUp)
    {
        var place = Placed(sample, index);
        var x = rotated ? place.Y : place.X;
        var y = rotated ? place.X : place.Y;
        var across = (x - sample.Look.X) * pixelsAcross;
        var up = alongOnly ? 0 : (y - sample.Look.Y) * pixelsUp;
        return Math.Sqrt((across * across) + (up * up));
    }

    /// <summary>Sorted positions with values, how they are placed and somewhere to look.</summary>
    /// <param name="Xs">The positions, rising.</param>
    /// <param name="Ys">The values.</param>
    /// <param name="Scale">Both scales.</param>
    /// <param name="Offset">The offset across, and its opposite up.</param>
    /// <param name="Look">Somewhere to look.</param>
    internal readonly record struct Sample(double[] Xs, double[] Ys, int Scale, int Offset, Coordinates Look);
}
