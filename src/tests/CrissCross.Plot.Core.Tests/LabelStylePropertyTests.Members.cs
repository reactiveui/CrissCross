// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>LabelStyle</c>.</summary>
public sealed partial class LabelStylePropertyTests
{
    /// <summary>Checks the paint takes the size and color of the text, and a given typeface is used instead of the named one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplyToPaintAndFont_SetTheTextPaint()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, Reach], Tints, static (size, color) => new TextCase(size, color)), static input =>
        {
            var style = new LabelStyle { FontSize = input.Size, ForeColor = input.Color };
            using var paint = Paint.NewDisposablePaint();
            style.ApplyToPaint(paint);
            var right = Exactly.Same(paint.TextSize, input.Size) && paint.Color == input.Color && paint.SKTypeface is not null && style.Font is null;
            var given = SKTypeface.Default;
            style.Font = given;
            style.ApplyToPaint(paint);
            return right && ReferenceEquals(style.Font, given) && ReferenceEquals(paint.SKTypeface, given);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>The size and color of some text.</summary>
    /// <param name="Size">The size.</param>
    /// <param name="Color">The color.</param>
    private readonly record struct TextCase(int Size, Color Color);
}
