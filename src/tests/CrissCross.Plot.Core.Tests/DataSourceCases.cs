// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.DataSources;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks every data source against a plain list of its points.</summary>
internal static class DataSourceCases
{
    /// <summary>The largest value tried.</summary>
    internal const int Maximum = 20;

    /// <summary>The most points tried.</summary>
    internal const int Length = 8;

    /// <summary>The largest rounding error allowed.</summary>
    internal const double Tolerance = 1e-6;

    /// <summary>Gets points in order along X, with the first and last index to show.</summary>
    internal static Gen<Drawn<Coordinates[], int, int>> Sorted { get; } =
        from count in Gen.Int[1, Length]
        from steps in Gen.Int[0, Maximum].Array[count]
        from ys in Gen.Int[-Maximum, Maximum].Array[count]
        from first in Gen.Int[0, count - 1]
        from last in Gen.Int[first, count - 1]
        select Drawn.Of(ToPoints(steps, ys), first, last);

    /// <summary>Makes points from steps along X and values.</summary>
    /// <param name="steps">The steps from one X to the next.</param>
    /// <param name="ys">The Y values.</param>
    /// <returns>The points.</returns>
    internal static Coordinates[] ToPoints(int[] steps, int[] ys)
    {
        var points = new Coordinates[steps.Length];
        var x = 0;
        for (var i = 0; i < points.Length; i++)
        {
            x += steps[i];
            points[i] = new(x, ys[i]);
        }

        return points;
    }

    /// <summary>Makes one of each scatter source.</summary>
    /// <param name="points">The points.</param>
    /// <returns>The sources.</returns>
    internal static IScatterSource[] Scatters(Coordinates[] points)
    {
        var xs = Array.ConvertAll(points, static point => point.X);
        var ys = Array.ConvertAll(points, static point => point.Y);
        var wholeXs = Array.ConvertAll(points, static point => (int)point.X);
        var wholeYs = Array.ConvertAll(points, static point => (int)point.Y);
        return
        [
            new ScatterSourceCoordinatesArray(points),
            new ScatterSourceCoordinatesList([.. points]),
            new ScatterSourceDoubleArray(xs, ys),
            new ScatterSourceGenericArray<int, int>(wholeXs, wholeYs),
            new ScatterSourceGenericList<int, int>([.. wholeXs], [.. wholeYs]),
        ];
    }

    /// <summary>Makes one of each evenly spaced source.</summary>
    /// <param name="whole">The values.</param>
    /// <param name="period">The distance between values.</param>
    /// <returns>The sources.</returns>
    internal static ISampledSignalSource[] Signals(int[] whole, double period)
    {
        var values = Array.ConvertAll(whole, static value => (double)value);
        return
        [
            new SignalSourceDouble(values, period),
            new FastSignalSourceDouble(values, period),
            new SignalSourceGenericArray<int>(whole, period),
            new SignalSourceGenericList<int>(whole, period),
            new SignalConstSource<int>(whole, period),
        ];
    }

    /// <summary>Checks a source gives each point, plain and scaled.</summary>
    /// <param name="source">The source.</param>
    /// <param name="points">The points.</param>
    /// <param name="scale">The scale of both axes.</param>
    /// <param name="offset">The offset of both axes.</param>
    /// <returns>Whether it does.</returns>
    internal static bool ReadsPoints(IDataSource source, Coordinates[] points, double scale, double offset)
    {
        var matches = source.Length == points.Length && source.IsSorted();
        for (var i = 0; matches && i < points.Length; i++)
        {
            var scaled = new Coordinates((points[i].X * scale) + offset, (points[i].Y * scale) + offset);
            matches = source.GetCoordinate(i) == points[i] && source.GetCoordinateScaled(i) == scaled
                && Near(source.GetX(i), points[i].X) && Near(source.GetY(i), points[i].Y)
                && Near(source.GetXScaled(i), scaled.X) && Near(source.GetYScaled(i), scaled.Y);
        }

        return matches;
    }

    /// <summary>Checks a sorted pair source, which may be turned on its side.</summary>
    /// <param name="source">The source.</param>
    /// <param name="points">The points.</param>
    /// <param name="scale">The scale of both axes.</param>
    /// <param name="offset">The offset of both axes.</param>
    /// <returns>Whether it matches.</returns>
    internal static bool ReadsTurned(ISignalXYSource source, Coordinates[] points, double scale, double offset)
    {
        var data = (IDataSource)source;
        var matches = Describes(data, points.Length) && source.Count == points.Length;
        for (var i = 0; matches && i < points.Length; i++)
        {
            var scaled = new Coordinates((points[i].X * scale) + offset, (points[i].Y * scale) + offset);
            matches = data.GetCoordinate(i) == points[i] && data.GetCoordinateScaled(i) == scaled
                && ReadsAcross(data, i, points[i], scaled, source.Rotated)
                && points[data.GetXClosestIndex(source.Rotated ? new(0, scaled.X) : new(scaled.X, 0))].X.CompareTo(points[i].X) == 0;
        }

        return matches;
    }

    /// <summary>Checks a source says it holds sorted values that are all shown.</summary>
    /// <param name="source">The source.</param>
    /// <param name="length">The number of points.</param>
    /// <returns>Whether it does.</returns>
    internal static bool Describes(IDataSource source, int length) =>
        source.Length == length && source.IsSorted() && !source.PreferCoordinates
        && source.MinRenderIndex == 0 && source.MaxRenderIndex == length - 1;

    /// <summary>Checks the values along and up the screen of a point.</summary>
    /// <param name="source">The source.</param>
    /// <param name="index">The index of the point.</param>
    /// <param name="plain">The point.</param>
    /// <param name="scaled">The point after scaling.</param>
    /// <param name="rotated">Whether the source is turned on its side.</param>
    /// <returns>Whether they match.</returns>
    internal static bool ReadsAcross(IDataSource source, int index, Coordinates plain, Coordinates scaled, bool rotated)
    {
        var (across, up) = rotated ? Drawn.Of(plain.Y, plain.X) : Drawn.Of(plain.X, plain.Y);
        var (scaledAcross, scaledUp) = rotated ? Drawn.Of(scaled.Y, scaled.X) : Drawn.Of(scaled.X, scaled.Y);
        return Near(source.GetX(index), across) && Near(source.GetY(index), up)
            && Near(source.GetXScaled(index), scaledAcross) && Near(source.GetYScaled(index), scaledUp);
    }

    /// <summary>Checks the point found for a pointer between two X values is the next one shown.</summary>
    /// <param name="source">The source.</param>
    /// <param name="points">The points.</param>
    /// <param name="first">The first index shown.</param>
    /// <param name="last">The last index shown.</param>
    /// <returns>Whether it is.</returns>
    internal static bool FindsNext(IDataSource source, Coordinates[] points, int first, int last)
    {
        var matches = true;
        for (var i = first; matches && i <= last; i++)
        {
            var found = source.GetXClosestIndex(points[i]);
            matches = found >= first && found <= last && points[found].X.CompareTo(points[i].X) == 0;
        }

        return matches;
    }

    /// <summary>Checks two lists hold the same points.</summary>
    /// <param name="actual">The points found.</param>
    /// <param name="expected">The points expected.</param>
    /// <returns>Whether they match.</returns>
    internal static bool Same(IReadOnlyList<Coordinates> actual, Coordinates[] expected)
    {
        var matches = actual.Count == expected.Length;
        for (var i = 0; matches && i < expected.Length; i++)
        {
            matches = actual[i] == expected[i];
        }

        return matches;
    }

    /// <summary>Checks limits just hold some points.</summary>
    /// <param name="limits">The limits.</param>
    /// <param name="points">The points.</param>
    /// <returns>Whether they do.</returns>
    internal static bool Holds(in AxisLimits limits, Coordinates[] points)
    {
        var left = points[0].X;
        var right = points[0].X;
        var bottom = points[0].Y;
        var top = points[0].Y;
        foreach (var point in points)
        {
            left = Math.Min(left, point.X);
            right = Math.Max(right, point.X);
            bottom = Math.Min(bottom, point.Y);
            top = Math.Max(top, point.Y);
        }

        return Near(limits.Left, left) && Near(limits.Right, right) && Near(limits.Bottom, bottom) && Near(limits.Top, top);
    }

    /// <summary>Finds the price and date extremes of part of a list.</summary>
    /// <param name="prices">The prices.</param>
    /// <param name="first">The first index.</param>
    /// <param name="last">The last index.</param>
    /// <returns>The lowest and highest price, and the earliest and latest date.</returns>
    internal static Drawn<double, double, double, double> Extremes(OHLC[] prices, int first, int last)
    {
        var low = double.MaxValue;
        var high = double.MinValue;
        var start = double.MaxValue;
        var end = double.MinValue;
        for (var i = first; i <= last; i++)
        {
            low = Math.Min(low, prices[i].Low);
            high = Math.Max(high, prices[i].High);
            var date = prices[i].DateTime.DateTime.ToOADate();
            start = Math.Min(start, date);
            end = Math.Max(end, date);
        }

        return new(low, high, start, end);
    }

    /// <summary>Checks two numbers are the same, allowing for rounding.</summary>
    /// <param name="actual">The number found.</param>
    /// <param name="expected">The number expected.</param>
    /// <returns>Whether they match.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool Near(double actual, double expected) => Math.Abs(actual - expected) < Tolerance;
}
