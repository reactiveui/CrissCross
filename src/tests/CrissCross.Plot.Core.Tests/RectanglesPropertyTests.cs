// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.GeometryCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Rectangles</c>.</summary>
public sealed partial class RectanglesPropertyTests
{
    /// <summary>Checks a rectangle placed inside another touches the side it was aligned to and keeps its size.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AlignedRectangles_TouchTheirSide()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, GeometryCases.Maximum], Gen.Int[1, GeometryCases.Maximum], Gen.Enum<Alignment>(), Drawn.Of), static input =>
        {
            var (width, height, alignment) = input;
            PixelRect outer = new(-GeometryCases.Maximum, GeometryCases.Maximum, GeometryCases.Maximum, -GeometryCases.Maximum);
            PixelSize size = new((float)width, height);
            var inner = new PixelRect(size).AlignedInside(outer, alignment);
            return GeometryCases.IsNear(inner.Width, width) && GeometryCases.IsNear(inner.Height, height)
                && IsSamePixel(inner.GetAlignedPixel(alignment), outer.GetAlignedPixel(alignment))
                && IsSamePixel(size.ToPixelRect(Pixel.Zero, alignment).GetAlignedPixel(alignment), Pixel.Zero)
                && (!alignment.IsLeftEdge() || GeometryCases.IsNear(inner.Left, outer.Left))
                && (!alignment.IsRightEdge() || GeometryCases.IsNear(inner.Right, outer.Right))
                && (!alignment.IsUpperEdge() || GeometryCases.IsNear(inner.Top, outer.Top))
                && (!alignment.IsLowerEdge() || GeometryCases.IsNear(inner.Bottom, outer.Bottom));
        });

        await Assert.That(checks).IsGreaterThan(0);
        const Alignment Unknown = (Alignment)GeometryCases.Maximum;
        await Assert.That(PixelRect.Zero.GetAlignedPixel(Unknown)).IsEqualTo(Pixel.NaN);
        await Assert.That(static () => PixelRect.Zero.AlignedInside(PixelRect.Zero, Unknown)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(static () => Unknown.HorizontalFraction()).Throws<ArgumentOutOfRangeException>();
        await Assert.That(static () => Unknown.VerticalFraction()).Throws<ArgumentOutOfRangeException>();
        await Assert.That(static () => Unknown.ToSKTextAlign()).Throws<ArgumentOutOfRangeException>();
    }
}
