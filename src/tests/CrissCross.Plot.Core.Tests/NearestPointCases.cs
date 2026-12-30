// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Compares the point a line finds near the pointer with a search through every point.</summary>
internal static class NearestPointCases
{
    /// <summary>The largest rounding error allowed in a distance.</summary>
    internal const double Tolerance = 1e-6;

    /// <summary>The length of both axes.</summary>
    internal const int AxisLength = 100;

    /// <summary>The width of the plot, in pixels. It differs from the height, so that mixing them up shows.</summary>
    internal const int PlotWidth = 200;

    /// <summary>The height of the plot, in pixels.</summary>
    internal const int PlotHeight = 100;

    /// <summary>The most points in a line.</summary>
    internal const int MaximumCount = 12;

    /// <summary>The largest gap between two points, and how far the pointer can leave the axes.</summary>
    internal const int MaximumStep = 20;

    /// <summary>The largest offset and scale.</summary>
    internal const int MaximumOffset = 5;

    /// <summary>The largest search distance, in pixels.</summary>
    internal const int MaximumDistance = 60;

    /// <summary>Makes loggers with ties, no points, turned axes and reversed axes.</summary>
    internal static readonly Gen<LoggerView> Views =
        from steps in Gen.Int[0, MaximumStep].Array[0, MaximumCount]
        from ys in Gen.Int[0, AxisLength].Array[steps.Length]
        from start in Gen.Int[-MaximumStep, AxisLength]
        from pointerX in Gen.Int[-MaximumStep, AxisLength + MaximumStep]
        from pointerY in Gen.Int[-MaximumStep, AxisLength + MaximumStep]
        from offset in Gen.Int[-MaximumOffset, MaximumOffset]
        from scale in Gen.Int[1, MaximumOffset]
        from distance in Gen.Int[0, MaximumDistance]
        from rotated in Gen.Bool
        from reversed in Gen.Bool
        select new LoggerView(CreatePoints(start, steps, ys), new(pointerX, pointerY), offset, scale, distance, rotated, reversed);

    /// <summary>Compares a search with one through every point.</summary>
    /// <param name="view">The logger and pointer.</param>
    /// <param name="search">The search to check.</param>
    /// <param name="alongOnly">Whether only the distance along the X values counts.</param>
    /// <returns>Whether they agree.</returns>
    internal static bool Finds(LoggerView view, Func<DataLogger, LoggerView, PixelRect, DataPoint> search, bool alongOnly)
    {
        using var plot = new Plot();
        var logger = plot.Add.DataLogger();
        logger.Axes = new Axes { XAxis = plot.Axes.Bottom, YAxis = plot.Axes.Left };
        logger.Rotated = view.Rotated;
        logger.Data.XOffset = view.Offset;
        logger.Data.YOffset = -view.Offset;
        logger.Data.YScale = view.Scale;
        logger.Add(view.Points);
        var (first, last) = view.Reversed ? Drawn.Of(AxisLength, 0) : Drawn.Of(0, AxisLength);
        plot.Axes.SetLimits(first, last, first, last);

        var nearest = double.PositiveInfinity;
        for (var index = 0; index < view.Points.Length; index++)
        {
            nearest = Math.Min(nearest, view.GetDistance(index, alongOnly));
        }

        var found = search(logger, view, new(0, PlotWidth, PlotHeight, 0));
        return nearest > view.Distance
            ? found == DataPoint.None
            : found.Coordinates == view.GetPoint(found.Index) && Math.Abs(view.GetDistance(found.Index, alongOnly) - nearest) < Tolerance;
    }

    /// <summary>Makes points whose X values never go backwards.</summary>
    /// <param name="start">The value before the first step.</param>
    /// <param name="steps">The gap before each point.</param>
    /// <param name="ys">The Y values.</param>
    /// <returns>The points.</returns>
    internal static Coordinates[] CreatePoints(int start, int[] steps, int[] ys)
    {
        var points = new Coordinates[steps.Length];
        double x = start;
        for (var index = 0; index < points.Length; index++)
        {
            x += steps[index];
            points[index] = new(x, ys[index]);
        }

        return points;
    }

    /// <summary>A logger and the pointer over it.</summary>
    /// <param name="Points">The points, before they are scaled.</param>
    /// <param name="Pointer">The position of the pointer on the axes.</param>
    /// <param name="Offset">The offset of the X values. Y values use its opposite.</param>
    /// <param name="Scale">The scale of the Y values.</param>
    /// <param name="Distance">The furthest distance to accept, in pixels.</param>
    /// <param name="Rotated">Whether X values run up the vertical axis.</param>
    /// <param name="Reversed">Whether both axes run backwards.</param>
    internal sealed record LoggerView(Coordinates[] Points, Coordinates Pointer, int Offset, int Scale, int Distance, bool Rotated, bool Reversed)
    {
        /// <summary>Gets a point with its scale and offset.</summary>
        /// <param name="index">The index of the point.</param>
        /// <returns>The point.</returns>
        internal Coordinates GetPoint(int index) => new(Points[index].X + Offset, (Points[index].Y * Scale) - Offset);

        /// <summary>Measures from the pointer to a point.</summary>
        /// <param name="index">The index of the point.</param>
        /// <param name="alongOnly">Whether only the distance along the X values counts.</param>
        /// <returns>The distance, in pixels.</returns>
        internal double GetDistance(int index, bool alongOnly)
        {
            var point = GetPoint(index);
            var (x, y) = Rotated ? Drawn.Of(point.Y, point.X) : Drawn.Of(point.X, point.Y);
            var across = Math.Abs(x - Pointer.X) * PlotWidth / AxisLength;
            var up = Math.Abs(y - Pointer.Y) * PlotHeight / AxisLength;
            if (!alongOnly)
            {
                return Math.Sqrt((across * across) + (up * up));
            }

            return Rotated ? up : across;
        }
    }
}
