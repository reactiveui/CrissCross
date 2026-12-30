// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>PixelRect</c>.</summary>
public sealed partial class PixelRectPropertyTests
{
    /// <summary>Checks equal rectangles hash alike, and an aligned point or box sits at its share of the way across and down.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetHashCodeAlignedInsideAndGetAlignedPixel_FollowTheSides()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, Reach], Gen.Int[1, Reach], Gen.Int[0, Six + Two], static (a, b, c) => new BoxCase(a, b, (Alignment)c)), static input =>
        {
            var rect = new PixelRect(Five, Five + input.Width, Five + input.Height, Five);
            var same = new PixelRect(Five, Five + input.Width, Five + input.Height, Five);
            var across = input.Alignment.HorizontalFraction();
            var down = 1 - input.Alignment.VerticalFraction();
            var point = rect.GetAlignedPixel(input.Alignment);
            var inner = new PixelRect(0, Two, Two, 0).AlignedInside(rect, input.Alignment);
            return Enum.IsDefined(input.Alignment) && same.GetHashCode() == rect.GetHashCode() && same.Equals(rect)
                && Exactly.Same(point.X, Five + (input.Width * across)) && Exactly.Same(point.Y, Five + (input.Height * down))
                && Math.Abs(inner.Left - (Five + ((input.Width - Two) * across))) < Near && Math.Abs(inner.Top - (Five + ((input.Height - Two) * down))) < Near
                && Exactly.Same(inner.Width, Two) && Exactly.Same(inner.Height, Two);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A rectangle and a place in it.</summary>
    /// <param name="Width">The width.</param>
    /// <param name="Height">The height.</param>
    /// <param name="Alignment">The place.</param>
    private readonly record struct BoxCase(int Width, int Height, Alignment Alignment);
}
