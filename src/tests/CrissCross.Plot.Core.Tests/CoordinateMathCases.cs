// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the arithmetic of positions, angles, ranges and sizes against plain arithmetic.</summary>
internal static class CoordinateMathCases
{
    /// <summary>The largest number tried.</summary>
    internal const int Maximum = 50;

    /// <summary>The degrees in a circle.</summary>
    internal const double Circle = 360;

    /// <summary>The base of the zoom made by dragging.</summary>
    internal const double ZoomBase = 10;

    /// <summary>Halves a length.</summary>
    internal const float Half = 2;

    /// <summary>The largest rounding error allowed.</summary>
    internal const double Tolerance = 1e-4;

    /// <summary>Gets two whole numbers that are not zero, and two more.</summary>
    internal static Gen<Drawn<int, int, int, int>> Numbers { get; } =
        from a in Gen.Int[1, Maximum]
        from b in Gen.Int[1, Maximum]
        from c in Gen.Int[-Maximum, Maximum]
        from d in Gen.Int[-Maximum, Maximum]
        select Drawn.Of(a, b, c, d);

    /// <summary>Checks the points made from two numbers and two lists.</summary>
    /// <param name="a">The first coordinate of the other point, above zero.</param>
    /// <param name="b">The second coordinate of the other point, above zero.</param>
    /// <param name="c">The first coordinate of the point.</param>
    /// <param name="d">The second coordinate of the point.</param>
    /// <returns>Whether they behave.</returns>
    internal static bool Flat(int a, int b, int c, int d)
    {
        var point = new Coordinates(c, d);
        var other = new Coordinates(a, b);
        var squared = (double)((c - a) * (c - a)) + ((d - b) * (d - b));
        var rect = point.ToRect(a, b);
        var (x, y) = point;
        return Drawn.Of(x, y).Equals(Drawn.Of<double, double>(c, d)) && Moves(point, other)
            && Near(point.DistanceSquared(other), squared) && Near(point.Distance(other), Math.Sqrt(squared))
            && Drawn.Of(rect.Left, rect.Right, rect.Bottom, rect.Top).Equals(Drawn.Of<double, double, double, double>(c - a, c + a, d - b, d + b)) && point.ToRect(a) == point.ToRect(a, a)
            && Zips(point, other) && Compares(point, other);
    }

    /// <summary>Checks adding and turning points.</summary>
    /// <param name="point">A point.</param>
    /// <param name="other">A second point.</param>
    /// <returns>Whether they behave.</returns>
    internal static bool Moves(Coordinates point, Coordinates other)
    {
        var sum = new Coordinates(point.X + other.X, point.Y + other.Y);
        return point.Rotated == new Coordinates(point.Y, point.X) && point + other == sum
            && Coordinates.Add(point, other) == sum && point.WithDelta(other.X, other.Y) == sum;
    }

    /// <summary>Checks two lists of numbers become points.</summary>
    /// <param name="point">A point.</param>
    /// <param name="other">A second point.</param>
    /// <returns>Whether they do.</returns>
    internal static bool Zips(Coordinates point, Coordinates other)
    {
        Coordinates[] expected = [point, other];
        return Coordinates.Zip([point.X, other.X], [point.Y, other.Y]).AsSpan().SequenceEqual(expected);
    }

    /// <summary>Checks points compare and describe themselves by their numbers.</summary>
    /// <param name="point">A point.</param>
    /// <param name="other">A second point.</param>
    /// <returns>Whether they do.</returns>
    internal static bool Compares(Coordinates point, Coordinates other)
    {
        var copy = new Coordinates(point.X, point.Y);
        return point.AreReal && point.Equals((object)copy) && point != other == !point.Equals(other)
            && point.GetHashCode() == copy.GetHashCode() && point.ToString() == $"Coordinates {{ X = {point.X}, Y = {point.Y} }}";
    }

    /// <summary>Checks points with a height.</summary>
    /// <param name="a">The height of the point, which is also the first coordinate of the other.</param>
    /// <param name="b">The second coordinate of the other point.</param>
    /// <param name="c">The first coordinate of the point, which is also the height of the other.</param>
    /// <param name="d">The second coordinate of the point.</param>
    /// <returns>Whether they behave.</returns>
    internal static bool Solid(int a, int b, int c, int d)
    {
        var point = new Coordinates3d(c, d, a);
        var other = new Coordinates3d(a, b, c);
        var squared = (double)((c - a) * (c - a)) + ((d - b) * (d - b)) + ((a - c) * (a - c));
        return Near(point.DistanceSquared(other), squared) && Near(point.Distance(other), Math.Sqrt(squared))
            && point.WithDelta(a, b, c) == new Coordinates3d(c + a, d + b, a + c) && point.Coordinates2d() == new Coordinates(c, d)
            && point.Equals((object)new Coordinates3d(c, d, a)) && point != other == !point.Equals(other)
            && point.GetHashCode() == new Coordinates3d(c, d, a).GetHashCode() && point.ToString().Contains("Z = ", StringComparison.Ordinal);
    }

    /// <summary>Checks a range grows to hold values and other ranges, and can be emptied.</summary>
    /// <param name="low">The low end.</param>
    /// <param name="span">The length.</param>
    /// <param name="value">A value to hold.</param>
    /// <returns>Whether it does.</returns>
    internal static bool Grows(int low, int span, int value)
    {
        var expected = new CoordinateRange(Math.Min(low, value), Math.Max(low + span, value));
        var start = new CoordinateRange(low, low + span);
        return start.Including(value).Including(double.NaN) == expected
            && start.Including(new CoordinateRange(value, value)) == expected
            && CoordinateRange.NoLimits.Including(value) == new CoordinateRange(value, value);
    }

    /// <summary>Checks a range moves and zooms about its middle.</summary>
    /// <param name="low">The low end.</param>
    /// <param name="span">The length.</param>
    /// <param name="factor">The zoom.</param>
    /// <returns>Whether it does.</returns>
    internal static bool Zooms(int low, int span, int factor)
    {
        var center = low + (span / (double)Half);
        var start = new CoordinateRange(low, low + span);
        var moved = start.Panned(factor);
        var dragged = start.PannedByMouse(factor, span);
        var zoomed = start.ZoomedByFraction(factor);
        var widened = start.ZoomedOut(factor);
        var wheeled = start.ZoomedByMouse(factor, span);
        var frac = Math.Pow(ZoomBase, (double)((float)factor / (factor + span)));
        return Near(moved.Value1, low + factor) && Near(moved.Span, span)
            && Near(dragged.Value1, low + (factor / (span / (double)span))) && Near(dragged.Span, span)
            && Near(zoomed.Center, center) && Near(zoomed.Span, (double)span / factor)
            && Near(widened.Center, center) && Near(widened.Span, (double)span * factor)
            && Near(wheeled.Center, center) && Near(wheeled.Span, span / frac);
    }

    /// <summary>Checks padding.</summary>
    /// <param name="a">The padding at the left and right.</param>
    /// <param name="b">The padding at the bottom and top.</param>
    /// <returns>Whether it adds up.</returns>
    internal static bool Padding(int a, int b)
    {
        var even = new PixelPadding(a);
        var paired = new PixelPadding(a, b);
        var each = new PixelPadding(a, b, a + 1, b + 1);
        var around = new PixelPadding(new PixelSize(a + b + Maximum, a + b + Maximum), new PixelRect(a, Maximum + b, Maximum + a, b));
        var grown = even;
        grown = even.Expanded(b);
        var shrunk = grown;
        shrunk = grown.Contracted(b);
        return Drawn.Of(even.Horizontal, even.Vertical).Equals(Drawn.Of<float, float>(a + a, a + a))
            && Drawn.Of(paired.Left, paired.Right, paired.Bottom, paired.Top).Equals(Drawn.Of<float, float, float, float>(a, a, b, b))
            && Drawn.Of(each.Horizontal, each.Vertical).Equals(Drawn.Of<float, float>(a + b, a + b + Half))
            && Drawn.Of(around.Left, around.Top).Equals(Drawn.Of<float, float>(a, b))
            && grown == new PixelPadding(a + b) && shrunk == even && shrunk != grown && even.Equals((object)shrunk)
            && even.GetHashCode() == shrunk.GetHashCode();
    }

    /// <summary>Checks sizes.</summary>
    /// <param name="a">The width.</param>
    /// <param name="b">The height.</param>
    /// <returns>Whether they add up.</returns>
    internal static bool Sizes(int a, int b)
    {
        var size = new PixelSize(a, b);
        var turned = new PixelSize((double)b, a);
        var padding = new PixelPadding(a, b, a, b);
        var largest = size.Max(turned);
        var side = Math.Max(a, b);
        Pixel corner = new(a, b);
        var placed = size.ToPixelRect(corner, Alignment.UpperLeft);
        return Drawn.Of(size.Area, size.Diagonal).Equals(Drawn.Of<float, float>(a * b, MathF.Sqrt((a * a) + (b * b))))
            && largest == new PixelSize(side, side) && largest.Contains(size) && size.Contains(largest) == (a == b)
            && size.Expanded(padding).Contracted(padding) == size && size.Expanded(padding) == new PixelSize(a + a + b, b + a + b)
            && Drawn.Of(size.ToPixelRect().Width, size.ToPixelRect().Height).Equals(Drawn.Of<float, float>(a, b))
            && Drawn.Of(placed.Left, placed.Top, placed.Width, placed.Height).Equals(Drawn.Of<float, float, float, float>(a, b, a, b))
            && SameSize(size, a, b);
    }

    /// <summary>Checks a size equals one made from the same numbers, and no other.</summary>
    /// <param name="size">The size.</param>
    /// <param name="width">Its width.</param>
    /// <param name="height">Its height.</param>
    /// <returns>Whether it does.</returns>
    internal static bool SameSize(in PixelSize size, int width, int height) =>
        size.Equals((object)new PixelSize(width, height)) && size != new PixelSize(width + 1, height)
        && size.GetHashCode() == new PixelSize(width, height).GetHashCode() && size.ToString().StartsWith("PixelSize", StringComparison.Ordinal);

    /// <summary>Makes a shift on screen.</summary>
    /// <param name="x">The shift across.</param>
    /// <param name="y">The shift down.</param>
    /// <returns>The shift.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static PixelOffset Offset(float x, float y) => new(x, y);

    /// <summary>Checks a price bar refuses each price that does not fit.</summary>
    /// <param name="low">A low price.</param>
    /// <param name="high">A higher price.</param>
    /// <returns>Whether they were all refused.</returns>
    internal static bool RefusesBadPrices(int low, int high) =>
        IsRefused(open: low, high: low, low: high) && IsRefused(low - 1, high, low) && IsRefused(high + 1, high, low);

    /// <summary>Checks the measurements of growing limits.</summary>
    /// <param name="limits">The growing limits.</param>
    /// <param name="expected">The limits they should match.</param>
    /// <returns>Whether they do.</returns>
    internal static bool Measures(in ExpandingAxisLimits limits, in AxisLimits expected) =>
        limits.IsReal && limits.HasArea == (!Exactly.Same(expected.Left, expected.Right) && !Exactly.Same(expected.Bottom, expected.Top))
        && Near(limits.HorizontalSpan, expected.HorizontalSpan) && Near(limits.VerticalSpan, expected.VerticalSpan)
        && limits.ToString().StartsWith("Expanding Limits", StringComparison.Ordinal);

    /// <summary>Checks prices that do not fit together are refused.</summary>
    /// <param name="open">The first price.</param>
    /// <param name="high">The highest price.</param>
    /// <param name="low">The lowest price.</param>
    /// <returns>Whether they were refused.</returns>
    internal static bool IsRefused(double open, double high, double low)
    {
        try
        {
            return new OHLC(open, high, low, open).High.CompareTo(high) != 0;
        }
        catch (ArgumentException)
        {
            return true;
        }
    }

    /// <summary>Checks an angle's degrees.</summary>
    /// <param name="angle">The angle.</param>
    /// <param name="expected">The degrees expected.</param>
    /// <returns>Whether they match.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool Degrees(Angle angle, double expected) => Near(angle.Degrees, expected);

    /// <summary>Checks two numbers are the same, allowing for rounding.</summary>
    /// <param name="actual">The number found.</param>
    /// <param name="expected">The number expected.</param>
    /// <returns>Whether they match.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool Near(double actual, double expected) => Math.Abs(actual - expected) <= Tolerance * Math.Max(1, Math.Abs(expected));
}
