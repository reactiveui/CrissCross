// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the fixed layouts place the data area where they are told.</summary>
public sealed partial class LayoutManagerPropertyTests
{
    /// <summary>The side of the figure.</summary>
    private const int Side = 400;

    /// <summary>The largest distance from an edge.</summary>
    private const int Maximum = 100;

    /// <summary>Checks a fixed padding, a fixed area and no frame each give the expected data area.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FixedAndFrameless_PlaceTheDataArea()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[0, Maximum], Gen.Int[0, Maximum], Gen.Int[0, Maximum], Gen.Int[0, Maximum], Drawn.Of), static input =>
        {
            var (left, right, bottom, top) = input;
            using var plot = new Plot();
            PixelRect inset = new(left, Side - right, Side - bottom, top);
            plot.Layout.Fixed(new PixelPadding(left, right, bottom, top));
            plot.RenderInMemory(Side, Side);
            var padded = plot.LastRender.DataRect.Equals(inset);
            plot.Layout.Fixed(inset);
            plot.RenderInMemory(Side, Side);
            var placed = plot.LastRender.DataRect.Equals(inset);
            using var bare = new Plot();
            bare.Layout.Frameless();
            bare.RenderInMemory(Side, Side);
            PixelRect whole = new(0, Side, Side, 0);
            return padded && placed && bare.LastRender.DataRect.Equals(whole);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
