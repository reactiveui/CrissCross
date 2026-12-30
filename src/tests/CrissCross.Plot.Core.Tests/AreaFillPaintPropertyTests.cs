// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the paint of a filled area over generated fills.</summary>
public sealed class AreaFillPaintPropertyTests
{
    /// <summary>The width and height of the area.</summary>
    private const int Side = 10;

    /// <summary>Verifies the paint is set up exactly when the fill is visible and has a color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TryApply_AnyFill_AppliesOnlyWhenItDraws()
    {
        var channel = Gen.Byte;
        var inputs = Gen.Select(channel, channel, channel, channel, Gen.Bool, Drawn.Of);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var (red, green, blue, alpha, visible) = input;
            Color color = new(red, green, blue, alpha);
            using var paint = Paint.NewDisposablePaint();
            var before = paint.Color;

            var applied = AreaFillPaint.TryApply(paint, new() { IsVisible = visible, Color = color }, new(0, Side, Side, 0));

            var draws = visible && color != Colors.Transparent;
            return applied == draws && paint.Color == (draws ? color : before);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
