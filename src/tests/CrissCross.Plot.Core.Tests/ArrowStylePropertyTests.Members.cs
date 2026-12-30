// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>ArrowStyle</c>.</summary>
public sealed partial class ArrowStylePropertyTests
{
    /// <summary>Checks the paint takes the line's color and width, and a shown arrow is drawn along its line.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplyToPaintAndRender_DrawTheArrow()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Tints, Gen.Int[1, Six], Gen.Bool, static (color, width, shown) => new ArrowCase(color, width, shown)), static input =>
        {
            var style = new ArrowStyle { IsVisible = input.Shown };
            style.LineStyle.Color = input.Color.WithAlpha(byte.MaxValue);
            style.LineStyle.Width = input.Width;
            using var paint = Paint.NewDisposablePaint();
            style.ApplyToPaint(paint);
            var applied = paint.Color == input.Color.WithAlpha(byte.MaxValue) && Exactly.Same(paint.StrokeWidth, input.Width);
            var painted = AxisDrawingChecks.Painted(pack => style.Render(pack.Canvas, new((float)Reach / Two, (float)Reach / Two, Reach, (float)Reach / Two), pack.Paint));
            return applied && painted.Count > 0 == input.Shown;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>An arrow style.</summary>
    /// <param name="Color">The color.</param>
    /// <param name="Width">The width.</param>
    /// <param name="Shown">Whether it is shown.</param>
    private readonly record struct ArrowCase(Color Color, int Width, bool Shown);
}
