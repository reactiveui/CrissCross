// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="DrawnTexts"/> and the label style that keeps them.</summary>
public sealed class DrawnTextsPropertyTests
{
    /// <summary>The most texts drawn in one run, which is more than are kept.</summary>
    private const int MostDrawn = 90;

    /// <summary>The number of different texts.</summary>
    private const int Different = 45;

    /// <summary>The most settings changed in one run.</summary>
    private const int MostChanges = 8;

    /// <summary>The smallest text.</summary>
    private const int Smallest = 8;

    /// <summary>The largest text.</summary>
    private const int Largest = 24;

    /// <summary>The place a label is drawn at.</summary>
    private const int Place = 4;

    /// <summary>Checks the last texts are found, the ones before them are forgotten, and so is every text of another face.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Find_GivesTheLastTextsOfTheFace()
    {
        var checks = PropertyCheck.Holds(Gen.Int[0, Different].Array[1, MostDrawn], static numbers =>
        {
            using SKFont font = new(SKTypeface.Default, Smallest);
            var face = TextFace.Of(font);
            var other = face with { Size = Largest };
            DrawnTexts? held = null;
            List<string> expected = [];
            foreach (var number in numbers)
            {
                var text = number.ToString(CultureInfo.InvariantCulture);
                var found = DrawnTexts.Find(held, face, text);
                if ((found is not null) != expected.Contains(text) || (found is not null && found.Text != text))
                {
                    return false;
                }

                if (found is not null)
                {
                    continue;
                }

                held = DrawnTexts.Add(held, face, new(text, null));
                expected.Add(text);
                if (expected.Count > DrawnTexts.Most)
                {
                    expected.RemoveAt(0);
                }
            }

            var last = expected[^1];
            var replaced = DrawnTexts.Add(held, other, new(last, null));
            return DrawnTexts.Find(held, other, last) is null
                && DrawnTexts.Find(replaced, other, last) is not null
                && DrawnTexts.Find(replaced, face, last) is null;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a style that has drawn other labels before draws the same picture as a new one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_AfterOtherLabels_LooksLikeANewStyle()
    {
        var texts = Gen.OneOf("1.5", "two\nlines", " ", "label");
        var labels = Gen.Select(texts, Gen.Int[Smallest, Largest], Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of).Array[1, MostChanges];
        var checks = PropertyCheck.Holds(labels, static drawn =>
        {
            LabelStyle kept = new();
            foreach (var (text, size, bold, subpixel, underline) in drawn)
            {
                kept.Text = text;
                kept.FontSize = size;
                kept.Bold = bold;
                kept.SubpixelText = subpixel;
                kept.Underline = underline;
                LabelStyle fresh = new() { Text = text, FontSize = size, Bold = bold, SubpixelText = subpixel, Underline = underline };

                var again = ScratchSurface.Draw((canvas, paint) => kept.Render(canvas, new(Place, Place), paint));
                var first = ScratchSurface.Draw((canvas, paint) => fresh.Render(canvas, new(Place, Place), paint));
                if (!again.AsSpan().SequenceEqual(first) || kept.LastRenderPixelRect != fresh.LastRenderPixelRect)
                {
                    return false;
                }
            }

            return true;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks every setting of a font that can move or change a glyph makes another face.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TextFace_ChangesWithEverySetting()
    {
        Action<SKFont>[] changes =
        [
            static font => font.Size++,
            static font => font.ScaleX++,
            static font => font.SkewX++,
            static font => font.Edging = SKFontEdging.Alias,
            static font => font.Hinting = SKFontHinting.Full,
            static font => font.Subpixel = !font.Subpixel,
            static font => font.Embolden = !font.Embolden,
            static font => font.LinearMetrics = !font.LinearMetrics,
            static font => font.BaselineSnap = !font.BaselineSnap,
            static font => font.EmbeddedBitmaps = !font.EmbeddedBitmaps,
            static font => font.ForceAutoHinting = !font.ForceAutoHinting,
        ];
        using SKFont font = new(SKTypeface.Default, Smallest) { Edging = SKFontEdging.Antialias, Hinting = SKFontHinting.None };

        using (Assert.Multiple())
        {
            foreach (var change in changes)
            {
                var before = TextFace.Of(font);
                await Assert.That(TextFace.Of(font)).IsEqualTo(before);
                change(font);
                await Assert.That(TextFace.Of(font)).IsNotEqualTo(before);
            }
        }
    }
}
