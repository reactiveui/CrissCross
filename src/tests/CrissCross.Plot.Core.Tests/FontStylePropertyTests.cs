// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.TextAndPaintCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>FontStyle</c>.</summary>
public sealed partial class FontStylePropertyTests
{
    /// <summary>Checks a font style keeps its settings in a copy and hands them to the paint.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task FontStyle_ReachesThePaint()
    {
        var inputs = Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Gen.Int[1, MaximumSize], Gen.UInt, Drawn.Of);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var (bold, italic, smooth, size, argb) = input;
            var style = new FontStyle { Bold = bold, Italic = italic, AntiAlias = smooth, Size = size, Color = Color.FromARGB(argb) };
            var copy = style.Clone();
            using var paint = Paint.NewDisposablePaint();
            copy.ApplyToPaint(paint);
            var kept = Drawn.Of(copy.Bold, copy.Italic, copy.Name, copy.Color) == Drawn.Of(bold, italic, style.Name, style.Color)
                && style.Weight == (bold ? FontWeight.Bold : FontWeight.Normal) && style.Slant == (italic ? FontSlant.Italic : FontSlant.Upright);
            var applied = !paint.IsStroke && paint.Bold == bold && paint.IsAntialias == smooth && Exactly.Same(paint.TextSize, size)
                && paint.Color == style.Color && paint.SKShader is null;
            return kept && applied && paint.FontSpacing > 0 && copy.ToString() == $"{style.Name}, Size {(float)size}, {style.Color}";
        });

        var detected = new FontStyle();
        detected.SetBestFont("text");

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(detected.Name).IsEqualTo(Fonts.Detect("text"));
    }
}
