// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Drags every part of every interactive item to random places.</summary>
public static class InteractiveItemCases
{
    /// <summary>The start of each item on both axes.</summary>
    internal const double Low = 2;

    /// <summary>The middle of each item.</summary>
    internal const double Middle = 5;

    /// <summary>The end of each item on the horizontal axis.</summary>
    internal const double High = 8;

    /// <summary>The end of each item on the vertical axis. It differs from the horizontal one, so that mixing them up shows.</summary>
    internal const double Top = 6;

    /// <summary>The middle of each item between its start and top.</summary>
    internal const double Center = 4;

    /// <summary>Half of the width of the rectangle.</summary>
    internal const double HalfWidth = 3;

    /// <summary>A position that no item reaches.</summary>
    internal const double Outside = 100;

    /// <summary>How far the pointer reaches in each direction.</summary>
    internal const double Reach = 0.1;

    /// <summary>The largest position to drag to.</summary>
    internal const int MaximumPosition = 50;

    /// <summary>The size of the area that trend lines are drawn in.</summary>
    internal const int AreaSize = 100;

    /// <summary>How far outside the area a trend line's points can be.</summary>
    internal const int AreaMargin = 20;

    /// <summary>The largest rounding error allowed in a pixel position.</summary>
    internal const double Tolerance = 0.01;

    /// <summary>The least depth of the middle of a line that crosses the area. Points are whole numbers, so none is shallower.</summary>
    internal const double MinimumDepth = 0.001;

    /// <summary>Adds a level line segment.</summary>
    internal static readonly Func<Plot, IPlottable> AddHorizontalSegment = static plot => plot.Add.InteractiveHorizontalLineSegment(Low, High, Middle);

    /// <summary>Adds an upright line segment.</summary>
    internal static readonly Func<Plot, IPlottable> AddVerticalSegment = static plot => plot.Add.InteractiveVerticalLineSegment(Middle, Low, High);

    /// <summary>Adds a span along the horizontal axis.</summary>
    internal static readonly Func<Plot, IPlottable> AddHorizontalSpan = static plot => plot.Add.InteractiveHorizontalSpan(Low, High);

    /// <summary>Adds a span along the vertical axis.</summary>
    internal static readonly Func<Plot, IPlottable> AddVerticalSpan = static plot => plot.Add.InteractiveVerticalSpan(Low, High);

    /// <summary>Adds a sloping line segment.</summary>
    internal static readonly Func<Plot, IPlottable> AddLineSegment = static plot => plot.Add.InteractiveLineSegment(new(Low, Low, High, Top));

    /// <summary>Adds a rectangle.</summary>
    internal static readonly Func<Plot, IPlottable> AddRectangle = static plot => plot.Add.InteractiveRectangle(new(Low, High, Low, Top));

    /// <summary>Adds a sloping trend line.</summary>
    internal static readonly Func<Plot, IPlottable> AddTrendLine = static plot => plot.Add.InteractiveTrendLine(new(Low, Low, High, Top));

    /// <summary>Gets every part that can be dragged, with the limits its item has afterwards.</summary>
    internal static Dictionary<string, Grab> Grabs { get; } = new(StringComparer.Ordinal)
    {
        ["Horizontal line"] = new(static plot => plot.Add.InteractiveHorizontalLine(Middle), new(Outside, Middle), static to => AxisLimits.VerticalOnly(to.Y, to.Y)),
        ["Vertical line"] = new(static plot => plot.Add.InteractiveVerticalLine(Middle), new(Middle, Outside), static to => AxisLimits.HorizontalOnly(to.X, to.X)),
        ["Marker"] = new(static plot => plot.Add.InteractiveMarker(new(Middle, Middle)), new(Middle, Middle), static to => Box(to.X, to.X, to.Y, to.Y)),
        ["Horizontal segment start"] = new(AddHorizontalSegment, new(Low, Middle), static to => Box(to.X, High, Middle, Middle)),
        ["Horizontal segment end"] = new(AddHorizontalSegment, new(High, Middle), static to => Box(Low, to.X, Middle, Middle)),
        ["Horizontal segment body"] = new(AddHorizontalSegment, new(Center, Middle), static to => Box(Low, High, to.Y, to.Y)),
        ["Vertical segment start"] = new(AddVerticalSegment, new(Middle, Low), static to => Box(Middle, Middle, to.Y, High)),
        ["Vertical segment end"] = new(AddVerticalSegment, new(Middle, High), static to => Box(Middle, Middle, Low, to.Y)),
        ["Vertical segment body"] = new(AddVerticalSegment, new(Middle, Center), static to => Box(to.X, to.X, Low, High)),
        ["Horizontal span start"] = new(AddHorizontalSpan, new(Low, Outside), static to => AxisLimits.HorizontalOnly(Math.Min(to.X, High), Math.Max(to.X, High))),
        ["Horizontal span end"] = new(AddHorizontalSpan, new(High, Outside), static to => AxisLimits.HorizontalOnly(Math.Min(Low, to.X), Math.Max(Low, to.X))),
        ["Horizontal span body"] = new(AddHorizontalSpan, new(Center, Outside), static to => AxisLimits.HorizontalOnly(to.X - HalfWidth, to.X + HalfWidth)),
        ["Vertical span start"] = new(AddVerticalSpan, new(Outside, Low), static to => AxisLimits.VerticalOnly(Math.Min(to.Y, High), Math.Max(to.Y, High))),
        ["Vertical span end"] = new(AddVerticalSpan, new(Outside, High), static to => AxisLimits.VerticalOnly(Math.Min(Low, to.Y), Math.Max(Low, to.Y))),
        ["Vertical span body"] = new(AddVerticalSpan, new(Outside, Center), static to => AxisLimits.VerticalOnly(to.Y - HalfWidth, to.Y + HalfWidth)),
        ["Line segment start"] = new(AddLineSegment, new(Low, Low), static to => Box(to.X, High, to.Y, Top)),
        ["Line segment end"] = new(AddLineSegment, new(High, Top), static to => Box(Low, to.X, Low, to.Y)),
        ["Rectangle left"] = new(AddRectangle, new(Low, Center), static to => Box(to.X, High, Low, Top)),
        ["Rectangle right"] = new(AddRectangle, new(High, Center), static to => Box(Low, to.X, Low, Top)),
        ["Rectangle top"] = new(AddRectangle, new(Middle, Top), static to => Box(Low, High, Low, to.Y)),
        ["Rectangle bottom"] = new(AddRectangle, new(Middle, Low), static to => Box(Low, High, to.Y, Top)),
        ["Rectangle body"] = new(AddRectangle, new(Middle, Center), static to => Box(to.X - HalfWidth, to.X + HalfWidth, to.Y - Low, to.Y + Low)),
        ["Trend line start"] = new(AddTrendLine, new(Low, Low), static to => Box(to.X, High, to.Y, Top)),
        ["Trend line end"] = new(AddTrendLine, new(High, Top), static to => Box(Low, to.X, Low, to.Y)),
        ["Trend line before its start"] = new(AddTrendLine, new(-1, 0), static to => Box(to.X, High, to.Y, Top)),
        ["Trend line past its end"] = new(AddTrendLine, new(High + HalfWidth, High), static to => Box(Low, to.X, Low, to.Y)),
        ["Flat trend line"] = new(static plot => plot.Add.InteractiveTrendLine(new(Low, Middle, High, Middle)), new(Outside, Middle), static to => Box(Low, to.X, Middle, to.Y)),
        ["Upright trend line"] = new(static plot => plot.Add.InteractiveTrendLine(new(Middle, Low, Middle, High)), new(Middle, Outside), static to => Box(Middle, to.X, Low, to.Y)),
    };

    /// <summary>Gets the name of each part.</summary>
    /// <returns>The names.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string[] GetNames() => [.. Grabs.Keys];

    /// <summary>Checks a line runs through the area from one edge to another.</summary>
    /// <param name="line">The line.</param>
    /// <returns>Whether both ends are on an edge and the middle is inside.</returns>
    internal static bool Spans(PixelLine line) =>
        Math.Abs(GetDepth(line.X1, line.Y1)) < Tolerance
        && Math.Abs(GetDepth(line.X2, line.Y2)) < Tolerance
        && GetDepth(double.Lerp(line.X1, line.X2, HalfWidth / Top), double.Lerp(line.Y1, line.Y2, HalfWidth / Top)) > MinimumDepth;

    /// <summary>Measures how far a position is inside the area.</summary>
    /// <param name="x">The horizontal position.</param>
    /// <param name="y">The vertical position.</param>
    /// <returns>The distance to the nearest edge, which is negative outside.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static double GetDepth(double x, double y) => Math.Min(Math.Min(x, AreaSize - x), Math.Min(y, AreaSize - y));

    /// <summary>Makes the area that the pointer reaches.</summary>
    /// <param name="point">The position of the pointer.</param>
    /// <returns>The area.</returns>
    internal static CoordinateRect Around(Coordinates point) => new(point.X - Reach, point.X + Reach, point.Y - Reach, point.Y + Reach);

    /// <summary>Makes limits from two pairs of edges in either order.</summary>
    /// <param name="x1">One horizontal edge.</param>
    /// <param name="x2">The other horizontal edge.</param>
    /// <param name="y1">One vertical edge.</param>
    /// <param name="y2">The other vertical edge.</param>
    /// <returns>The limits.</returns>
    internal static AxisLimits Box(double x1, double x2, double y1, double y2) => new(Math.Min(x1, x2), Math.Max(x1, x2), Math.Min(y1, y2), Math.Max(y1, y2));

    /// <summary>Compares limits, where an axis can have none.</summary>
    /// <param name="actual">The first limits.</param>
    /// <param name="expected">The second limits.</param>
    /// <returns>Whether they are the same.</returns>
    internal static bool IsSame(in AxisLimits actual, in AxisLimits expected) =>
        Exactly.Same(actual.Left, expected.Left)
        && Exactly.Same(actual.Right, expected.Right)
        && Exactly.Same(actual.Bottom, expected.Bottom)
        && Exactly.Same(actual.Top, expected.Top);

    /// <summary>A part of an item that can be dragged.</summary>
    /// <param name="Add">Adds the item.</param>
    /// <param name="At">Where to grab it.</param>
    /// <param name="GetExpected">Gets the limits of the item after a drag.</param>
    internal sealed record Grab(Func<Plot, IPlottable> Add, Coordinates At, Func<Coordinates, AxisLimits> GetExpected);
}
