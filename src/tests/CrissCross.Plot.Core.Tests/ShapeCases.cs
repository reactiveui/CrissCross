// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks rectangles, ranges and limits against their formulas written out.</summary>
internal static class ShapeCases
{
    /// <summary>The largest value, in halves.</summary>
    internal const int Reach = 12;

    /// <summary>The number of halves in one.</summary>
    internal const float Halves = 2;

    /// <summary>A half.</summary>
    internal const float Half = 0.5F;

    /// <summary>The number of alignments.</summary>
    internal const int Alignments = 9;

    /// <summary>One in this many limits is missing.</summary>
    internal const int Missing = 3;

    /// <summary>The share by which two numbers may differ and still be the same.</summary>
    internal const double Close = 1e-4;

    /// <summary>Generates a value.</summary>
    internal static readonly Gen<float> Value = Gen.Int[-Reach, Reach].Select(static halves => halves / Halves);

    /// <summary>Generates four values.</summary>
    internal static readonly Gen<Drawn<float, float, float, float>> Four =
        Gen.Select(Value, Value, Value, Value, Drawn.Of).Select(static input => Drawn.Of(input.First, input.Second, input.Third, input.Fourth));

    /// <summary>Gets the share of the way a name puts something.</summary>
    /// <param name="near">Whether it is named for the near side.</param>
    /// <param name="far">Whether it is named for the far side.</param>
    /// <returns>None, all or half.</returns>
    internal static float Share(bool near, bool far)
    {
        if (near)
        {
            return 0;
        }

        return far ? 1 : Half;
    }

    /// <summary>Checks rectangles made from edges, corners, points and a radius.</summary>
    /// <param name="four">Four values.</param>
    /// <param name="e">A fifth.</param>
    /// <returns>Whether their edges are ordered.</returns>
    internal static bool OrdersCorners(Drawn<float, float, float, float> four, float e)
    {
        var (a, b, c, d) = four;
        var made = new PixelRect(a, b, c, d);
        Pixel first = new(a, c);
        Pixel second = new(b, d);
        PixelRect corners = new(first, second);
        Pixel middle = new(a, b);
        PixelRect round = new(middle, Math.Abs(e));
        PixelRect cloud = new([middle, new(c, d), new(e, a)]);
        return Edges(made, Math.Min(a, b), Math.Max(a, b), Math.Max(c, d), Math.Min(c, d))
            && corners == made
            && Edges(round, a - Math.Abs(e), a + Math.Abs(e), b + Math.Abs(e), b - Math.Abs(e))
            && Edges(cloud, Math.Min(a, Math.Min(c, e)), Math.Max(a, Math.Max(c, e)), Math.Max(b, Math.Max(d, a)), Math.Min(b, Math.Min(d, a)));
    }

    /// <summary>Checks rectangles made from a size and a place.</summary>
    /// <param name="four">Four values.</param>
    /// <returns>Whether their edges are where the size puts them.</returns>
    internal static bool PlacesSizes(Drawn<float, float, float, float> four)
    {
        var (a, b, c, d) = four;
        var width = Math.Abs(c);
        var height = Math.Abs(d);
        PixelSize size = new(width, height);
        PixelOffset offset = new(a, b);
        Pixel at = new(a, b);
        var right = a + width;
        var bottom = b + height;
        return Edges(new(at, size), a, right, bottom, b)
            && Edges(new(at, width, height), a, right, bottom, b)
            && Edges(new(offset, size), a, right, bottom, b)
            && Edges(new(size), 0, width, height, 0)
            && Edges(new(width, height), 0, width, height, 0)
            && Edges(new(size, at), a, right, bottom, b)
            && Edges(new(size, offset), a, right, bottom, b);
    }

    /// <summary>Checks the sizes and points of a rectangle.</summary>
    /// <param name="rect">The rectangle.</param>
    /// <returns>Whether they follow from its edges.</returns>
    internal static bool Measures(PixelRect rect)
    {
        var left = rect.Left;
        var right = rect.Right;
        var bottom = rect.Bottom;
        var top = rect.Top;
        var middle = (left + right) * Half;
        var level = (top + bottom) * Half;
        return All(
            Near(rect.Width, right - left),
            Near(rect.Height, bottom - top),
            rect.HasArea == (right > left && bottom > top),
            At(rect.Center, middle, level),
            At(rect.TopLeft, left, top),
            At(rect.BottomRight, right, bottom),
            At(rect.TopRight, right, top),
            At(rect.BottomLeft, left, bottom),
            At(rect.LeftCenter, left, level),
            At(rect.RightCenter, right, level),
            At(rect.TopCenter, middle, top),
            At(rect.BottomCenter, middle, bottom));
    }

    /// <summary>Checks the four sides of a rectangle.</summary>
    /// <param name="rect">The rectangle.</param>
    /// <returns>Whether each runs along its edge.</returns>
    internal static bool Draws(PixelRect rect)
    {
        var left = rect.Left;
        var right = rect.Right;
        var bottom = rect.Bottom;
        var top = rect.Top;
        return Line(rect.BottomLine, left, bottom, right, bottom) && Line(rect.TopLine, left, top, right, top)
            && Line(rect.LeftLine, left, top, left, bottom) && Line(rect.RightLine, right, top, right, bottom);
    }

    /// <summary>Checks moving, growing to points and containment.</summary>
    /// <param name="rect">The rectangle.</param>
    /// <param name="x">A place across.</param>
    /// <param name="y">A place down.</param>
    /// <returns>Whether each follows.</returns>
    internal static bool Moves(PixelRect rect, float x, float y)
    {
        var left = rect.Left;
        var right = rect.Right;
        var bottom = rect.Bottom;
        var top = rect.Top;
        var panned = rect.WithPan(x, y);
        PixelOffset offset = new(x, y);
        Pixel point = new(x, y);
        var across = x >= left && x <= right;
        var down = y >= top && y <= bottom;
        return All(
            Edges(panned, left + x, right + x, bottom + y, top + y),
            rect.WithDelta(x, y) == panned,
            rect.WithOffset(offset) == panned,
            Edges(rect.ExpandX(x), Math.Min(left, x), Math.Max(right, x), bottom, top),
            Edges(rect.ExpandY(x), left, right, Math.Max(bottom, x), Math.Min(top, x)),
            rect.Contains(x, y) == (across && down),
            rect.Contains(point) == rect.Contains(x, y),
            rect.ContainsX(x) == across,
            rect.ContainsY(y) == down);
    }

    /// <summary>Checks shrinking a rectangle, which stops at its middle.</summary>
    /// <param name="rect">The rectangle.</param>
    /// <param name="x">The shrink across.</param>
    /// <param name="y">The shrink down.</param>
    /// <returns>Whether it follows.</returns>
    internal static bool Shrinks(PixelRect rect, float x, float y)
    {
        var middle = (rect.Left + rect.Right) * Half;
        var level = (rect.Top + rect.Bottom) * Half;
        var one = Math.Min(rect.Left + x, middle);
        var two = Math.Max(rect.Right - x, middle);
        var low = Math.Max(rect.Bottom - y, level);
        var high = Math.Min(rect.Top + y, level);
        return Edges(rect.Contract(x, y), Math.Min(one, two), Math.Max(one, two), Math.Max(low, high), Math.Min(low, high))
            && rect.Contract(x) == rect.Contract(x, x) && rect.Expand(x) == rect.Contract(-x, -x);
    }

    /// <summary>Checks padding a rectangle in and out, and joining two.</summary>
    /// <param name="rect">The rectangle.</param>
    /// <param name="other">Another.</param>
    /// <returns>Whether each follows.</returns>
    internal static bool Pads(PixelRect rect, PixelRect other)
    {
        var left = rect.Left;
        var right = rect.Right;
        var bottom = rect.Bottom;
        var top = rect.Top;
        var middle = (left + right) * Half;
        var level = (top + bottom) * Half;
        var padding = new PixelPadding(Math.Abs(other.Left), Math.Abs(other.Right), Math.Abs(other.Bottom), Math.Abs(other.Top));
        var inside = rect.Contract(padding);
        return Near(inside.Left, Math.Min(Math.Min(left + padding.Left, middle), Math.Max(right - padding.Right, middle)))
            && Near(inside.Top, Math.Min(Math.Min(top + padding.Top, level), Math.Max(bottom - padding.Bottom, level)))
            && Edges(rect.Expand(padding), left - padding.Left, right + padding.Right, bottom + padding.Bottom, top - padding.Top)
            && Edges(rect.Expand(other), Math.Min(left, other.Left), Math.Max(right, other.Right), Math.Max(bottom, other.Bottom), Math.Min(top, other.Top))
            && rect.Equals(other) == (At(rect.TopLeft, other.Left, other.Top) && At(rect.BottomRight, other.Right, other.Bottom));
    }

    /// <summary>Checks the part two rectangles share.</summary>
    /// <param name="rect">The rectangle.</param>
    /// <param name="other">Another.</param>
    /// <returns>Whether it is the overlap, or not a rectangle when they are apart.</returns>
    internal static bool Crosses(PixelRect rect, PixelRect other)
    {
        var left = Math.Max(rect.Left, other.Left);
        var right = Math.Min(rect.Right, other.Right);
        var bottom = Math.Min(rect.Bottom, other.Bottom);
        var top = Math.Max(rect.Top, other.Top);
        var cross = rect.Intersect(other);
        return left > right || top > bottom ? float.IsNaN(cross.Left) : Edges(cross, left, right, bottom, top);
    }

    /// <summary>Checks the sizes and points of a coordinate rectangle.</summary>
    /// <param name="four">Its edges.</param>
    /// <returns>Whether they follow from them.</returns>
    internal static bool Reads(Drawn<float, float, float, float> four)
    {
        var (a, b, c, d) = four;
        var rect = new CoordinateRect(a, b, c, d);
        CoordinateRange across = new(a, b);
        CoordinateRange up = new(c, d);
        return All(
            Near(rect.Width, b - a),
            Near(rect.Height, d - c),
            Near(rect.Area, (b - a) * (d - c)),
            rect.HasArea == (!Near(a, b) && !Near(c, d)),
            rect.IsInvertedX == a > b,
            rect.IsInvertedY == d < c,
            At(rect.Center, (a + b) * Half, (c + d) * Half),
            At(rect.TopLeft, a, d),
            At(rect.BottomRight, b, c),
            At(rect.TopRight, b, d),
            At(rect.BottomLeft, a, c),
            rect.XRange == across,
            rect.YRange == up);
    }

    /// <summary>Checks containment, moving and growing of a coordinate rectangle.</summary>
    /// <param name="four">Its edges.</param>
    /// <param name="point">A point.</param>
    /// <returns>Whether each follows, keeping a reversed side reversed.</returns>
    internal static bool Grows(Drawn<float, float, float, float> four, Coordinates point)
    {
        var (a, b, c, d) = four;
        var rect = new CoordinateRect(a, b, c, d);
        var (e, f) = point;
        var grown = rect.Expanded(point);
        CoordinateRect moved = new(a + e, b + e, c + f, d + f);
        return All(
            rect.Contains(e, f) == (rect.XRange.Contains(e) && rect.YRange.Contains(f)),
            rect.Contains(point) == rect.Contains(e, f),
            Near(grown.Left, a > b ? Math.Max(a, e) : Math.Min(a, e)),
            Near(grown.Right, a > b ? Math.Min(b, e) : Math.Max(b, e)),
            Near(grown.Bottom, c > d ? Math.Max(c, f) : Math.Min(c, f)),
            Near(grown.Top, c > d ? Math.Min(d, f) : Math.Max(d, f)),
            rect.WithTranslation(point) == moved,
            rect.WithTranslation(e, f) == moved);
    }

    /// <summary>Checks a coordinate rectangle made from a point and a size, or two points.</summary>
    /// <param name="point">The point.</param>
    /// <param name="width">The width, or the other point across.</param>
    /// <param name="height">The height, or the other point up.</param>
    /// <returns>Whether its edges are ordered.</returns>
    internal static bool Sizes(Coordinates point, float width, float height)
    {
        var (x, y) = point;
        CoordinateSize size = new(width, height);
        Coordinates other = new(width, height);
        CoordinateRect sized = new(point, size);
        CoordinateRect pair = new(point, other);
        CoordinateRect expectedSize = new(Math.Min(x, x + width), Math.Max(x, x + width), Math.Min(y, y + height), Math.Max(y, y + height));
        CoordinateRect expectedPair = new(Math.Min(x, width), Math.Max(x, width), Math.Min(y, height), Math.Max(y, height));
        return sized == expectedSize && pair == expectedPair;
    }

    /// <summary>Checks limits grown to a point and moved.</summary>
    /// <param name="limits">The limits.</param>
    /// <param name="x">A place across.</param>
    /// <param name="y">A place up.</param>
    /// <returns>Whether each follows.</returns>
    internal static bool Includes(in AxisLimits limits, float x, float y)
    {
        var a = limits.Left;
        var b = limits.Right;
        var c = limits.Bottom;
        var d = limits.Top;
        Coordinates point = new(x, y);
        return Equal(limits.Expanded(x, y), Least(a, x), Most(b, x), Least(c, y), Most(d, y))
            && limits.Expanded(point).Equals(limits.Expanded(x, y))
            && Equal(limits.WithPan(x, y), a + x, b + x, c + y, d + y);
    }

    /// <summary>Checks limits grown to other limits and rectangles.</summary>
    /// <param name="limits">The limits.</param>
    /// <param name="other">The others.</param>
    /// <returns>Whether each follows.</returns>
    internal static bool Unites(in AxisLimits limits, in AxisLimits other)
    {
        var a = limits.Left;
        var b = limits.Right;
        var c = limits.Bottom;
        var d = limits.Top;
        var e = other.Left;
        var f = other.Right;
        var g = other.Bottom;
        var h = other.Top;
        var growing = new ExpandingAxisLimits(limits);
        var start = growing.AxisLimits;
        growing = growing.Including(other);
        CoordinateRect rect = new(e, f, g, h);
        return Equal(limits.Expanded(other), Least(Least(e, a), b), Most(Most(f, a), b), Least(Least(g, c), d), Most(Most(h, c), d))
            && limits.Expanded(rect).Equals(limits.Expanded(e, h).Expanded(f, g))
            && Equal(start, Least(a, b), Most(a, b), Least(c, d), Most(c, d))
            && Equal(growing.AxisLimits, Least(Least(Least(a, b), e), f), Most(Most(Most(a, b), e), f), Least(Least(Least(c, d), g), h), Most(Most(Most(c, d), g), h))
            && limits.ExpandedToInclude(other).Equals(growing.AxisLimits);
    }

    /// <summary>Checks zooming about a point and about the middle.</summary>
    /// <param name="limits">The limits.</param>
    /// <param name="x">A place across.</param>
    /// <param name="y">A place up.</param>
    /// <returns>Whether each follows.</returns>
    internal static bool Zooms(in AxisLimits limits, float x, float y)
    {
        var a = limits.Left;
        var b = limits.Right;
        var c = limits.Bottom;
        var d = limits.Top;
        var zoomX = Math.Abs(x) + 1D;
        var zoomY = Math.Abs(y) + 1D;
        var middle = limits.WithZoom(zoomX, zoomY, limits.HorizontalCenter, limits.VerticalCenter);
        return Equal(limits.WithZoom(zoomX, zoomY, x, y), x - ((x - a) / zoomX), x + ((b - x) / zoomX), y - ((y - c) / zoomY), y + ((d - y) / zoomY))
            && limits.WithZoom(zoomX, zoomY).Equals(middle);
    }

    /// <summary>Checks what limits say about themselves.</summary>
    /// <param name="limits">The limits.</param>
    /// <param name="x">A place across.</param>
    /// <param name="y">A place up.</param>
    /// <returns>Whether each follows.</returns>
    internal static bool Describes(in AxisLimits limits, float x, float y)
    {
        var a = limits.Left;
        var b = limits.Right;
        var c = limits.Bottom;
        var d = limits.Top;
        var real = !double.IsNaN(a) && !double.IsNaN(b) && !double.IsNaN(c) && !double.IsNaN(d);
        CoordinateRect rect = new(a, b, c, d);
        return All(
            Same(limits.HorizontalCenter, (a + b) * Half),
            Same(limits.VerticalCenter, (c + d) * Half),
            Same(limits.HorizontalSpan, b - a),
            Same(limits.VerticalSpan, d - c),
            Equal(limits.InvertedHorizontally(), b, a, c, d),
            Equal(limits.InvertedVertically(), a, b, d, c),
            limits.IsReal == real,
            limits.HasArea == (real && !Near(a, b) && !Near(c, d)),
            limits.Contains(x, y) == rect.Contains(x, y));
    }

    /// <summary>Gets whether every check passed.</summary>
    /// <param name="checks">The checks.</param>
    /// <returns><see langword="true"/> when all did.</returns>
    internal static bool All(params ReadOnlySpan<bool> checks) => !checks.Contains(false);

    /// <summary>Gets the lesser of a limit and a value, where no limit gives way.</summary>
    /// <param name="limit">The limit.</param>
    /// <param name="value">The value.</param>
    /// <returns>The lesser.</returns>
    internal static double Least(double limit, double value)
    {
        if (double.IsNaN(value))
        {
            return limit;
        }

        return double.IsNaN(limit) ? value : Math.Min(limit, value);
    }

    /// <summary>Gets the greater of a limit and a value, where no limit gives way.</summary>
    /// <param name="limit">The limit.</param>
    /// <param name="value">The value.</param>
    /// <returns>The greater.</returns>
    internal static double Most(double limit, double value)
    {
        if (double.IsNaN(value))
        {
            return limit;
        }

        return double.IsNaN(limit) ? value : Math.Max(limit, value);
    }

    /// <summary>Checks the edges of a pixel rectangle.</summary>
    /// <param name="rect">The rectangle.</param>
    /// <param name="left">Its left.</param>
    /// <param name="right">Its right.</param>
    /// <param name="bottom">Its bottom.</param>
    /// <param name="top">Its top.</param>
    /// <returns>Whether they are these.</returns>
    internal static bool Edges(PixelRect rect, float left, float right, float bottom, float top) =>
        Near(rect.Left, left) && Near(rect.Right, right) && Near(rect.Bottom, bottom) && Near(rect.Top, top);

    /// <summary>Checks where a pixel is.</summary>
    /// <param name="pixel">The pixel.</param>
    /// <param name="x">Across.</param>
    /// <param name="y">Down.</param>
    /// <returns>Whether it is there.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static bool At(Pixel pixel, float x, float y) => Near(pixel.X, x) && Near(pixel.Y, y);

    /// <summary>Checks where a coordinate is.</summary>
    /// <param name="point">The coordinate.</param>
    /// <param name="x">Across.</param>
    /// <param name="y">Up.</param>
    /// <returns>Whether it is there.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static bool At(Coordinates point, double x, double y) => Near(point.X, x) && Near(point.Y, y);

    /// <summary>Checks the ends of a line.</summary>
    /// <param name="line">The line.</param>
    /// <param name="x1">The first end, across.</param>
    /// <param name="y1">The first end, down.</param>
    /// <param name="x2">The second end, across.</param>
    /// <param name="y2">The second end, down.</param>
    /// <returns>Whether they are these.</returns>
    internal static bool Line(PixelLine line, float x1, float y1, float x2, float y2) =>
        Near(line.X1, x1) && Near(line.Y1, y1) && Near(line.X2, x2) && Near(line.Y2, y2);

    /// <summary>Checks the edges of axis limits.</summary>
    /// <param name="limits">The limits.</param>
    /// <param name="left">Their left.</param>
    /// <param name="right">Their right.</param>
    /// <param name="bottom">Their bottom.</param>
    /// <param name="top">Their top.</param>
    /// <returns>Whether they are these.</returns>
    internal static bool Equal(in AxisLimits limits, double left, double right, double bottom, double top) =>
        Same(limits.Left, left) && Same(limits.Right, right) && Same(limits.Bottom, bottom) && Same(limits.Top, top);

    /// <summary>Gets whether two numbers are the same, or both not numbers.</summary>
    /// <param name="first">One number.</param>
    /// <param name="second">The other.</param>
    /// <returns><see langword="true"/> when they are.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static bool Same(double first, double second) => (double.IsNaN(first) && double.IsNaN(second)) || Near(first, second);

    /// <summary>Gets whether two numbers are the same but for rounding.</summary>
    /// <param name="first">One number.</param>
    /// <param name="second">The other.</param>
    /// <returns><see langword="true"/> when close.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static bool Near(double first, double second) => Math.Abs(first - second) <= Close;
}
