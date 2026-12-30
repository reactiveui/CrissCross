// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.GeometryCases;
using static CrissCross.Plot.Core.Tests.GeometryModelCases;
using static CrissCross.Plot.Core.Tests.ShapeCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>PixelRect</c>.</summary>
public sealed partial class PixelRectPropertyTests
{
    /// <summary>Checks the derived points of a pixel rectangle lie where its edges put them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PixelRect_DerivesItsPointsFromItsEdges()
    {
        var checks = PropertyCheck.Holds(GeometryModelCases.Four, static input =>
        {
            var (left, top, width, height) = input;
            var rect = new PixelRect(left, left + width, top + height, top);
            var fromCorner = new PixelRect(new Pixel(left, top), width, height);
            var x = left + (width / (float)GeometryModelCases.Two);
            var y = top + (height / (float)GeometryModelCases.Two);
            var smaller = rect.Contract(Sliver, Sliver + Sliver);
            return rect == fromCorner
                && (rect != fromCorner) is false
                && GeometryModelCases.Near(rect.HorizontalCenter, x) && GeometryModelCases.Near(rect.VerticalCenter, y)
                && rect.LeftCenter == new Pixel(left, y) && rect.RightCenter == new Pixel(left + width, y)
                && rect.TopCenter == new Pixel(x, top) && rect.BottomCenter == new Pixel(x, top + height)
                && GeometryModelCases.Near(smaller.Width, width - (GeometryModelCases.Two * Sliver))
                && GeometryModelCases.Near(smaller.Height, height - (GeometryModelCases.Two * (Sliver + Sliver)))
                && double.IsNaN(PixelRect.NaN.Width)
                && GeometryModelCases.Near(new PixelRect(new Pixel(left, top), 1).Width, GeometryModelCases.Two);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks an aligned move goes inwards from the side it is aligned to, and not at all along a centered direction.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PixelRect_MovesInwardsFromItsAlignment()
    {
        var checks = PropertyCheck.Holds(
            Gen.Select(
            GeometryModelCases.Four,
            Gen.Int[1, GeometryModelCases.Largest],
            Gen.Int[1, GeometryModelCases.Largest],
            Gen.Int[0, GeometryModelCases.Alignments - 1],
            Drawn.Of),
            static input =>
        {
            var ((left, top, width, height), x, y, which) = input;
            var rect = new PixelRect(left, left + width, top + height, top);
            var alignment = (Alignment)which;
            var moved = rect.WithDelta(x, y, alignment);
            var across = alignment switch
            {
                Alignment.UpperLeft or Alignment.MiddleLeft or Alignment.LowerLeft => x,
                Alignment.UpperRight or Alignment.MiddleRight or Alignment.LowerRight => -x,
                _ => 0,
            };
            var down = alignment switch
            {
                Alignment.UpperLeft or Alignment.UpperCenter or Alignment.UpperRight => y,
                Alignment.LowerLeft or Alignment.LowerCenter or Alignment.LowerRight => -y,
                _ => 0,
            };
            return GeometryModelCases.Near(moved.Left, left + across) && GeometryModelCases.Near(moved.Top, top + down) && GeometryModelCases.Near(moved.Width, width)
                && GeometryModelCases.Near(moved.Height, height);
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(static () => PixelRect.Zero.WithDelta(1, 1, (Alignment)GeometryModelCases.Alignments)).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Checks a pixel rectangle is the same however it is made, and holds its own edges.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task PixelRectangles_AgreeWithTheirParts()
    {
        var checks = PropertyCheck.Holds(Fours, static input =>
        {
            var (a, b, c, d) = input;
            PixelRect rect = new(a, b, c, d);
            PixelOffset offset = new(rect.Left, rect.Top);
            return new PixelRect(rect.TopLeft, rect.BottomRight) == rect
                && new PixelRect(rect.TopLeft, rect.Size) == rect
                && new PixelRect(offset, rect.Size) == rect
                && new PixelRect(rect.TopLeft, rect.Width, rect.Height) == rect
                && new PixelRect(rect.Size, rect.TopLeft) == rect
                && new PixelRect(rect.Size, offset) == rect
                && new PixelRect(rect.Size).WithOffset(offset) == rect
                && new PixelRect(new PixelRangeX(a, b), new PixelRangeY(c, d)) == rect
                && new PixelRect([rect.TopLeft, rect.BottomRight, rect.Center]) == rect
                && new PixelRect(rect.Center, 1).Center == rect.Center
                && rect.Expand(1F).Contract(1F) == rect
                && rect.Expand(new PixelPadding(1F, 1F)).Contract(new PixelPadding(1F)) == rect
                && rect.Fraction(FractionRect.Full) == rect
                && rect.BottomLine.Pixel2 == rect.BottomRight && rect.TopLine.Pixel2 == rect.TopRight
                && rect.LeftLine.Pixel2 == rect.BottomLeft && rect.RightLine.Pixel2 == rect.BottomRight
                && GeometryCases.IsNear(rect.ToSKRect().Width, rect.Width)
                && rect.ToString().StartsWith(nameof(PixelRect), StringComparison.Ordinal);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks every way of making a pixel rectangle orders its edges.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PixelRectangles_OrderTheirEdges()
    {
        var checks = PropertyCheck.Holds(Gen.Select(ShapeCases.Four, ShapeCases.Value, Drawn.Of), static input => OrdersCorners(input.First, input.Second) && PlacesSizes(input.First));
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks measuring, moving, growing, shrinking and crossing pixel rectangles.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PixelRectangles_FollowTheFormulas()
    {
        var checks = PropertyCheck.Holds(Gen.Select(ShapeCases.Four, ShapeCases.Four, Drawn.Of), static input =>
        {
            var (four, (e, f, g, h)) = input;
            var rect = new PixelRect(four.First, four.Second, four.Third, four.Fourth);
            var other = new PixelRect(e, f, g, h);
            return ShapeCases.Measures(rect) && ShapeCases.Draws(rect) && ShapeCases.Moves(rect, e, f) && Shrinks(rect, e, f) && Pads(rect, other) && Crosses(rect, other);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
