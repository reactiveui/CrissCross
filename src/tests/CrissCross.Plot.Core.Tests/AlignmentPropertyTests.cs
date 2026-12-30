// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.ShapeCases;
namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Alignment</c>.</summary>
public sealed class AlignmentPropertyTests
{
    /// <summary>Checks each alignment picks its point, and places one rectangle inside another by it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Alignments_PlaceByTheirNames()
    {
        var checks = PropertyCheck.Holds(Gen.Select(ShapeCases.Four, ShapeCases.Four, Gen.Int[0, ShapeCases.Alignments - 1], ShapeCases.Value, ShapeCases.Value, Drawn.Of), static input =>
        {
            var (one, two, which, x, y) = input;
            var inner = new PixelRect(one.First, one.Second, one.Third, one.Fourth);
            var outer = new PixelRect(two.First, two.Second, two.Third, two.Fourth);
            var alignment = (Alignment)which;
            var name = alignment.ToString();

            // Shares of the way across and down.
            var across = ShapeCases.Share(name.EndsWith("Left", StringComparison.Ordinal), name.EndsWith("Right", StringComparison.Ordinal));
            var down = ShapeCases.Share(name.StartsWith("Upper", StringComparison.Ordinal), name.StartsWith("Lower", StringComparison.Ordinal));
            var point = outer.GetAlignedPixel(alignment);
            var placed = inner.AlignedInside(outer, alignment);
            var left = outer.Left + ((outer.Width - inner.Width) * across);
            var top = outer.Top + ((outer.Height - inner.Height) * down);
            var moved = inner.WithDelta(x, y, alignment);
            var dx = x * (1 - (across * ShapeCases.Halves));
            var dy = y * (1 - (down * ShapeCases.Halves));
            return ShapeCases.Near(point.X, outer.Left + (outer.Width * across)) && ShapeCases.Near(point.Y, outer.Top + (outer.Height * down))
                && ShapeCases.Edges(placed, left, left + inner.Width, top + inner.Height, top)
                && ShapeCases.Edges(moved, inner.Left + dx, inner.Right + dx, inner.Bottom + dy, inner.Top + dy);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
