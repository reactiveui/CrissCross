// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Hatches;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks hatch tiles with any rectangle.</summary>
public sealed class HatchTilePropertyTests
{
    /// <summary>The side of the tiles drawn.</summary>
    private const int Side = 16;

    /// <summary>A tile is white inside its rectangles and black elsewhere.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateRectangleMask_PaintsOnlyTheRectangles() =>
        await Assert.That(PropertyCheck.Holds(
            Gen.Select(Gen.Int[0, Side], Gen.Int[0, Side], Gen.Int[0, Side], Gen.Int[0, Side], Drawn.Of),
            static input =>
            {
                var (left, top, width, height) = input;
                using var tile = HatchTile.CreateRectangleMask(Side, Side, [new(left, top, left + width, top + height)]);
                for (var y = 0; y < Side; y++)
                {
                    for (var x = 0; x < Side; x++)
                    {
                        var inside = x >= left && x < left + width && y >= top && y < top + height;
                        if (tile.GetPixel(x, y) != (inside ? SKColors.White : SKColors.Black))
                        {
                            return false;
                        }
                    }
                }

                return true;
            })).IsGreaterThan(0);
}
