// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests setting up the paint of a filled area.</summary>
public sealed class AreaFillPaintTests
{
    /// <summary>The width and height of the area.</summary>
    private const int Side = 10;

    /// <summary>Verifies a fill that draws something colors the paint.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TryApply_VisibleFill_ColorsThePaint()
    {
        using var paint = Paint.NewDisposablePaint();
        FillStyle fill = new() { Color = Colors.Red };

        var applied = AreaFillPaint.TryApply(paint, fill, new(0, Side, Side, 0));

        using (Assert.Multiple())
        {
            await Assert.That(applied).IsTrue();
            await Assert.That(paint.Color).IsEqualTo(Colors.Red);
        }
    }

    /// <summary>Verifies a fill that draws nothing leaves the paint alone.</summary>
    /// <param name="visible">Whether the fill is visible.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task TryApply_NothingToDraw_LeavesThePaint(bool visible)
    {
        using var paint = Paint.NewDisposablePaint();
        var before = paint.Color;
        FillStyle fill = new() { IsVisible = visible, Color = visible ? Colors.Transparent : Colors.Red };

        var applied = AreaFillPaint.TryApply(paint, fill, new(0, Side, Side, 0));

        using (Assert.Multiple())
        {
            await Assert.That(applied).IsFalse();
            await Assert.That(paint.Color).IsEqualTo(before);
        }
    }
}
