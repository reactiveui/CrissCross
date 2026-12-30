// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>PixelSize</c>.</summary>
public sealed class PixelSizePropertyTests
{
    /// <summary>Checks sizes made from the same numbers are equal and hash alike, and others are not.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task EqualsAndGetHashCode_FollowWidthAndHeight()
    {
        var checks = PropertyCheck.Holds(Gen.Select(PrimitiveInputs.Numbers, PrimitiveInputs.Numbers, Drawn.Of), static input =>
        {
            var (width, height) = input;
            PixelSize size = new(width, height);
            PixelSize same = new((double)width, height);
            PixelSize other = new(width + 1, height);
            var changed = (width + 1).CompareTo(width) != 0;
            return size.Equals(same) && size == same && (size != same).Equals(false) && size.Equals((object)same) && size.GetHashCode() == same.GetHashCode()
                && size.Equals(other) != changed && !size.Equals((object)width)
                && size.ToString() == $"PixelSize: Width={width}, Height={height}";
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the measurements, comparisons and padding of a size against plain arithmetic.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Measurements_MatchPlainArithmetic()
    {
        var checks = PropertyCheck.Holds(Gen.Select(PrimitiveInputs.Sizes, PrimitiveInputs.Sizes, PrimitiveInputs.Paddings, Drawn.Of), static input =>
        {
            var (first, second, pad) = input;
            PixelSize size = new(first.First, first.Second);
            PixelSize other = new(second.First, second.Second);
            var wider = size.Expanded(pad);
            var narrower = size.Contracted(pad);
            var larger = size.Max(other);
            var rect = size.ToPixelRect();
            return size.Area.CompareTo(size.Width * size.Height) == 0
                && size.Diagonal.CompareTo((float)Math.Sqrt((size.Width * size.Width) + (size.Height * size.Height))) == 0
                && size.Contains(other) == (size.Width >= other.Width && size.Height >= other.Height)
                && larger == new PixelSize(Math.Max(size.Width, other.Width), Math.Max(size.Height, other.Height))
                && wider == new PixelSize(size.Width + pad.Left + pad.Right, size.Height + pad.Top + pad.Bottom)
                && narrower == new PixelSize(size.Width - pad.Left - pad.Right, size.Height - pad.Top - pad.Bottom)
                && rect == size.ToPixelRect(Pixel.Zero, Alignment.UpperLeft) && rect.Width.CompareTo(size.Width) == 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a size placed at a pixel puts the pixel where the alignment names it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToPixelRect_PutsThePixelAtTheAlignment()
    {
        var checks = PropertyCheck.Holds(Gen.Select(PrimitiveInputs.Sizes, PrimitiveInputs.Sizes, Gen.Enum<Alignment>(), Drawn.Of), static input =>
        {
            var (first, at, alignment) = input;
            PixelSize size = new(first.First, first.Second);
            Pixel pixel = new(at.First, at.Second);
            var rect = size.ToPixelRect(pixel, alignment);
            var across = alignment switch
            {
                Alignment.UpperLeft or Alignment.MiddleLeft or Alignment.LowerLeft => rect.Left,
                Alignment.UpperRight or Alignment.MiddleRight or Alignment.LowerRight => rect.Right,
                _ => rect.HorizontalCenter,
            };
            var down = alignment switch
            {
                Alignment.UpperLeft or Alignment.UpperCenter or Alignment.UpperRight => rect.Top,
                Alignment.LowerLeft or Alignment.LowerCenter or Alignment.LowerRight => rect.Bottom,
                _ => rect.VerticalCenter,
            };
            return across.CompareTo(at.First) == 0 && down.CompareTo(at.Second) == 0 && rect.Width.CompareTo(size.Width) == 0 && rect.Height.CompareTo(size.Height) == 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the named sizes hold what their names say.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ZeroNaNAndInfinity_HoldWhatTheyName()
    {
        var checks = PropertyCheck.Holds(PrimitiveInputs.Sizes, static input =>
        {
            var (width, height) = input;
            PixelSize size = new(width, height);
            return size.Max(PixelSize.Zero) == size
                && !size.Contains(PixelSize.NaN)
                && PixelSize.Infinity.Contains(size)
                && float.IsNaN(PixelSize.NaN.Width) && float.IsNaN(PixelSize.NaN.Height)
                && PixelSize.Zero.Area == 0
                && float.IsPositiveInfinity(PixelSize.Infinity.Width) && float.IsPositiveInfinity(PixelSize.Infinity.Height);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
