// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Numerics;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.GeometryCases;
using static CrissCross.Plot.Core.Tests.ValueEqualityCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Pixel</c>.</summary>
public sealed partial class PixelPropertyTests
{
    /// <summary>Checks moving, scaling and measuring pixels.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Pixels_MoveAndScale()
    {
        var checks = PropertyCheck.Holds(CoordinateMathCases.Numbers, static n =>
        {
            var pixel = new Pixel(n.Third, n.Fourth);
            var other = new Pixel((double)n.First, n.Second);
            var moves = pixel + other == new Pixel(n.Third + n.First, n.Fourth + n.Second) && Pixel.Add(pixel, other) == pixel + other
                && pixel - other == new Pixel(n.Third - n.First, n.Fourth - n.Second) && Pixel.Subtract(pixel, other) == pixel - other
                && pixel.WithOffset(n.First, n.Second) == pixel + other && pixel.WithOffset(CoordinateMathCases.Offset(n.First, n.Second)) == pixel + other
                && pixel.MovedRight(n.First) == new Pixel(n.Third + n.First, n.Fourth) && pixel.MovedLeft(n.First) == new Pixel(n.Third - n.First, n.Fourth)
                && pixel.MovedUp(n.First) == new Pixel(n.Third, n.Fourth - n.First) && pixel.MovedDown(n.First) == new Pixel(n.Third, n.Fourth + n.First);
            var scales = pixel * n.First == new Pixel(n.Third * n.First, n.Fourth * n.First) && pixel.Multiply(n.First) == pixel * n.First
                && pixel.Multiply(n.First, n.Second) == new Pixel(n.Third * n.First, n.Fourth * n.Second)
                && pixel / n.First == new Pixel((float)n.Third / n.First, (float)n.Fourth / n.First) && pixel.Divide(n.First) == pixel / n.First
                && pixel.Divide(n.First, n.Second) == new Pixel((float)n.Third / n.First, (float)n.Fourth / n.Second);
            var facts = CoordinateMathCases.Near(pixel.DistanceFrom(other), MathF.Sqrt(((n.First - n.Third) * (n.First - n.Third)) + ((n.Second - n.Fourth) * (n.Second - n.Fourth))))
                && pixel.ToSKPoint() == new SkiaSharp.SKPoint(n.Third, n.Fourth) && pixel.ToString() == $"Pixel {{ X = {(float)n.Third}, Y = {(float)n.Fourth} }}"
                && pixel.Equals((object)new Pixel(n.Third, n.Fourth)) && pixel != other == !pixel.Equals(other) && pixel.GetHashCode() == new Pixel(n.Third, n.Fourth).GetHashCode();
            return moves && scales && facts;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks pixel ranges order their ends and grow to hold a position.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task PixelRanges_OrderAndGrow()
    {
        var checks = PropertyCheck.Holds(CoordinateMathCases.Numbers, static n =>
        {
            var low = Math.Min(n.Third, n.Fourth);
            var high = Math.Max(n.Third, n.Fourth);
            var grownLow = Math.Min(low, n.First);
            var grownHigh = Math.Max(high, n.First);
            var across = new PixelRangeX(n.Third, n.Fourth);
            var up = new PixelRangeY(n.Third, n.Fourth);
            var orders = CoordinateMathCases.Near(across.Span, high - low) && across.Contains(low) && across.Contains(high) && !across.Contains(high + 1)
                && CoordinateMathCases.Near(up.Span, high - low) && up.Contains(low) && up.Contains(high) && !up.Contains(low - 1)
                && across == new PixelRangeX(n.Fourth, n.Third) && across != new PixelRangeX(low, high + 1) && up == new PixelRangeY(n.Fourth, n.Third) && up != new PixelRangeY(low, high + 1)
                && across.Equals((object)new PixelRangeX(low, high)) && across.GetHashCode() == new PixelRangeX(low, high).GetHashCode()
                && up.Equals((object)new PixelRangeY(n.Third, n.Fourth)) && up.GetHashCode() == new PixelRangeY(n.Third, n.Fourth).GetHashCode();
            across.Expand(n.First);
            up.Expand(n.First);
            return orders && across == new PixelRangeX(grownLow, grownHigh) && up == new PixelRangeY(grownLow, grownHigh)
                && across.ToString().Length > 0 && up.ToString().Length > 0;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the overlap of two pixel rectangles holds exactly the pixels in both.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PixelOverlaps_HoldThePixelsInBoth()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Fours, Fours, GeometryCases.Positions, GeometryCases.Positions, Drawn.Of), static input =>
        {
            var ((a, b, c, d), (e, f, g, h), x, y) = input;
            PixelRect first = new(a, b, c, d);
            PixelRect second = new(e, f, g, h);
            var isInBoth = first.Contains(x, y) && second.Contains(x, y);
            var union = first.Expand(second);
            return first.Intersect(second).Contains(x, y) == isInBoth
                && first.ContainsX(x) == first.WithPan(0, 1).ContainsX(x)
                && first.ContainsY(y) == first.WithDelta(1, 0).ContainsY(y)
                && union.Contains(first.TopLeft) && union.Contains(second.BottomRight)
                && first.ExpandX(x).ExpandY(y).Contains(new(x, y));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the pixel types.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Pixels_CompareEveryPart()
    {
        var checks = ValueEqualityCases.Compares(ValueEqualityCases.Third, static p => new Pixel(p[0], p[1]), static (a, b) => a == b, static (a, b) => a != b)
            + ValueEqualityCases.Compares(ValueEqualityCases.Third, static p => new PixelSize(p[0], p[1]), static (a, b) => a == b, static (a, b) => a != b)
            + ValueEqualityCases.Compares(1, static p => new PixelLength(p[0]), static (a, b) => a == b, static (a, b) => a != b)
            + ValueEqualityCases.Compares(ValueEqualityCases.Third, static p => new PixelRangeX(p[0], p[1] + Above), static (a, b) => a == b, static (a, b) => a != b)
            + ValueEqualityCases.Compares(ValueEqualityCases.Third, static p => new PixelRangeY(p[0], p[1] + Above), static (a, b) => a == b, static (a, b) => a != b)
            + ValueEqualityCases.Compares(
                ValueEqualityCases.Fifth,
                static p => new PixelRect(p[0], p[1] + Above, p[ValueEqualityCases.Third] + Above, p[Fourth]),
                static (a, b) => a == b,
                static (a, b) => a != b)
            + ValueEqualityCases.Compares(ValueEqualityCases.Fifth, static p => new PixelLine(p[0], p[1], p[ValueEqualityCases.Third], p[Fourth]), static (a, b) => a == b, static (a, b) => a != b)
            + ValueEqualityCases.Compares(ValueEqualityCases.Fifth, static p => new PixelPadding(p[0], p[1], p[ValueEqualityCases.Third], p[Fourth]), static (a, b) => a == b, static (
                a,
                b) => a != b)
            + ValueEqualityCases.Compares(
                Sixth,
                static p => new PixelColumn(p[0], p[1], p[ValueEqualityCases.Third], p[Fourth], p[ValueEqualityCases.Fifth]),
                static (a, b) => a == b,
                static (a, b) => a != b)
            + ValueEqualityCases.Compares(ValueEqualityCases.Third, static p => new PixelPath(PixelPaths[p[0]], p[1] > 0), static (a, b) => a == b, static (a, b) => a != b, 1)
            + ValueEqualityCases.Compares(
            ValueEqualityCases.Fifth,
            static p => new RootedPixelVector(new(p[0], p[1]), new Vector2(p[ValueEqualityCases.Third], p[Fourth])),
            static (
                a,
                b) => a == b,
            static (a, b) => a != b)
            + ValueEqualityCases.Compares(
            ValueEqualityCases.Fifth,
            static p => new FractionRect(
                p[0] * ValueEqualityCases.Tenth,
                p[1] * ValueEqualityCases.Tenth,
                p[ValueEqualityCases.Third] * ValueEqualityCases.Tenth,
                p[Fourth] * ValueEqualityCases.Tenth),
            static (a, b) => a == b,
            static (a, b) => a != b);

        await Assert.That(checks).IsGreaterThan(0);
    }
}
