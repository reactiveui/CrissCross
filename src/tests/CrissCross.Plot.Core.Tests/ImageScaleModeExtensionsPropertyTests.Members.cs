// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>ImageScaleModeExtensions</c>.</summary>
public sealed class ImageScaleModeExtensionsPropertyTests
{
    /// <summary>Checks each way of placing a picture keeps its size, fills the target, or keeps its shape inside or over it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetRect_PlacesThePictureAsAsked()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, 40], Gen.Int[1, 40], Gen.Int[1, 40], Gen.Int[1, 40], static (a, b, c, d) => new PlaceCase(a, b, c, d)), static input =>
        {
            const float Loose = 1e-3F;
            var size = new PixelSize(input.Width, input.Height);
            var target = new PixelRect(Three, Three + input.Across, Five + input.Down, Five);
            var corner = ImagePosition.TopLeft.GetRect(size, target);
            var middle = ImagePosition.Center.GetRect(size, target);
            var inside = ImagePosition.Fill.GetRect(size, target);
            var over = ImagePosition.Zoom.GetRect(size, target);
            var right = Exactly.Same(corner.Left, target.Left) && Exactly.Same(corner.Top, target.Top) && Exactly.Same(corner.Width, input.Width)
                && Exactly.Same(corner.Height, input.Height)
                && Math.Abs(middle.HorizontalCenter - target.HorizontalCenter) < Loose && Math.Abs(middle.VerticalCenter - target.VerticalCenter) < Loose
                && Math.Abs(middle.Width - input.Width) < Loose && ImagePosition.Stretch.GetRect(size, target).Equals(target);
            right &= inside.Width <= target.Width + Loose && inside.Height <= target.Height + Loose
                && (Math.Abs(inside.Width - target.Width) < Loose || Math.Abs(inside.Height - target.Height) < Loose)
                && over.Width >= target.Width - Loose && over.Height >= target.Height - Loose
                && Math.Abs((inside.Width * input.Height) - (inside.Height * input.Width)) < 1
                && Math.Abs((over.Width * input.Height) - (over.Height * input.Width)) < 1
                && Math.Abs(over.HorizontalCenter - target.HorizontalCenter) < Loose;
            return right && Refuses<ArgumentOutOfRangeException>(() => _ = ((ImagePosition)Reach).GetRect(size, target));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>The sizes of a picture and of where it goes.</summary>
    /// <param name="Width">The picture width.</param>
    /// <param name="Height">The picture height.</param>
    /// <param name="Across">The target width.</param>
    /// <param name="Down">The target height.</param>
    private readonly record struct PlaceCase(int Width, int Height, int Across, int Down);
}
