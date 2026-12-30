// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.FontResolvers;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks fonts are found by name, from a file and by the characters they must show. The font list is shared, so these run alone.</summary>
[TestExecutor<FontSettingsExecutor>]
public sealed partial class FontsTests
{
    /// <summary>Checks a font added from a file is used even when its name was asked for before.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AddFontFile_ReplacesAnEarlierDefault()
    {
        var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        var count = Fonts.FontResolvers.Count;
        try
        {
            await WriteFontAsync(path);
            var fallback = Fonts.GetTypeface(MissingName, false, false);
            Fonts.AddFontFile(MissingName, path);
            var added = Fonts.GetTypeface(MissingName, false, false);

            await Assert.That(ReferenceEquals(added, fallback)).IsFalse();
            await Assert.That(ReferenceEquals(added, Fonts.GetTypeface(MissingName, false, false, FontSpacing.Normal))).IsTrue();
            Fonts.AddFontFile(MissingName, path, true);
            Fonts.AddFontFile(MissingName, path, true, true);
            var resolver = (FileFontResolver)Fonts.FontResolvers[^1];
            await Assert.That(resolver.CreateTypeface(MissingName, true, true)).IsNotNull();
            await Assert.That(resolver.CreateTypeface(MissingName, false, true)).IsNull();
            await Assert.That(resolver.CreateTypeface(MissingName, true, false, FontSpacing.Condensed)).IsNull();
            await Assert.That(resolver.ToString()).Contains(MissingName);
        }
        finally
        {
            Fonts.FontResolvers.RemoveRange(count, Fonts.FontResolvers.Count - count);
            File.Delete(path);
        }

        await Assert.That(() => new FileFontResolver(MissingName, path, FontWeight.Normal, FontSlant.Upright, FontSpacing.Normal)).Throws<FileNotFoundException>();
    }

    /// <summary>Checks a font read from a file answers only for its own name and style, however it was added.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FontFiles_AnswerForTheirOwnStyle()
    {
        var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        await WriteFontAsync(path);
        var count = Fonts.FontResolvers.Count;
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of), input =>
        {
            var (bold, italic) = input;
            var weight = bold ? FontWeight.Bold : FontWeight.Normal;
            var slant = italic ? FontSlant.Italic : FontSlant.Upright;
            var defaults = Drawn.Of(Fonts.DefaultWeight, Fonts.DefaultSlant, Fonts.DefaultWidth);
            Fonts.DefaultWeight = weight;
            Fonts.DefaultSlant = slant;
            Fonts.DefaultWidth = FontSpacing.Normal;
            var kept = Fonts.DefaultWeight == weight && Fonts.DefaultSlant == slant && Fonts.DefaultWidth == FontSpacing.Normal;
            Fonts.DefaultWeight = defaults.First;
            Fonts.DefaultSlant = defaults.Second;
            Fonts.DefaultWidth = defaults.Third;

            Fonts.AddFontFile(MissingName, path);
            Fonts.AddFontFile(MissingName, path, bold);
            Fonts.AddFontFile(MissingName, path, bold, italic);
            var added = Fonts.FontResolvers.Count - count;
            FileFontResolver exact = new(MissingName, path, weight, slant, FontSpacing.Normal);
            using var direct = exact.CreateTypeface(MissingName, weight, slant, FontSpacing.Normal);
            using var flagged = exact.CreateTypeface(MissingName, bold, italic);
            var ok = direct is not null && flagged is not null && kept && added == 1 + 1 + 1 && exact.ToString().Contains(MissingName, StringComparison.Ordinal);
            foreach (var resolver in new IFontResolver[] { exact })
            {
                ok &= resolver.CreateTypeface(MissingName, weight, slant, FontSpacing.Normal) is not null && resolver.CreateTypeface(MissingName, bold, italic) is not null
                    && resolver.CreateTypeface(MissingName, !bold, italic) is null;
            }

            ok &= exact.CreateTypeface(MissingName, bold, italic, FontSpacing.Normal) is not null && exact.CreateTypeface(MissingName, bold, italic, FontSpacing.Condensed) is null;
            Fonts.FontResolvers.RemoveRange(count, added);
            Fonts.Reset();
            return ok;
        });
        File.Delete(path);

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a reset puts back every default.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Reset_RestoresEveryDefault()
    {
        var expected = Drawn.Of(Fonts.Default, Fonts.Sans, Fonts.Serif, Fonts.Monospace);
        Fonts.Default = MissingName;
        Fonts.Sans = MissingName;
        Fonts.Serif = MissingName;
        Fonts.Monospace = MissingName;
        Fonts.DefaultWeight = FontWeight.Bold;
        Fonts.DefaultSlant = FontSlant.Italic;
        Fonts.DefaultWidth = FontSpacing.Condensed;
        Fonts.DefaultFontStyle = SKTypeface.Default;
        Fonts.Reset();

        await Assert.That(Drawn.Of(Fonts.Default, Fonts.Sans, Fonts.Serif, Fonts.Monospace)).IsEqualTo(expected);
        await Assert.That(Fonts.DefaultWeight is null && Fonts.DefaultSlant is null && Fonts.DefaultWidth is null && Fonts.DefaultFontStyle is null).IsTrue();
    }

    /// <summary>Checks a font read from a file can be asked for by its name, and the default fonts can be set and put back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Fonts_AddedFromAFile_AreFound()
    {
        var path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.ttf");
        using (var source = SKTypeface.Default.OpenStream())
        {
            var bytes = new byte[source.Length];
            _ = source.Read(bytes, bytes.Length);
            await File.WriteAllBytesAsync(path, bytes);
        }

        string[] names = [$"one {Guid.NewGuid():N}", $"two {Guid.NewGuid():N}", $"three {Guid.NewGuid():N}"];
        var before = Fonts.FontResolvers.Count;
        Fonts.AddFontFile(names[0], path);
        Fonts.AddFontFile(names[1], path, true);
        Fonts.AddFontFile(names[2], path, false, true);
        var added = Fonts.FontResolvers.Count - before;
        var found = Fonts.GetTypeface(names[0], FontWeight.Normal, FontSlant.Upright, FontSpacing.Normal) is not null
            && Fonts.GetTypeface(names[1], true, false, FontSpacing.Normal) is not null;
        var weight = Fonts.DefaultWeight;
        var slant = Fonts.DefaultSlant;
        var width = Fonts.DefaultWidth;
        Fonts.DefaultWeight = weight;
        Fonts.DefaultSlant = slant;
        Fonts.DefaultWidth = width;
        var system = Fonts.System;
        var family = Fonts.GetDefaultFontFamily();
        var points = Fonts.GetStandaloneCodePoints([[.. "ab"u8], [.. "ba"u8]]);
        var candidates = Fonts.GetCandidateFontsForString(points);
        var missing = Fonts.CountMissingGlyphs(Fonts.Default, points);
        Fonts.Reset();

        await Assert.That(added).IsEqualTo(names.Length);
        await Assert.That(found).IsTrue();
        await Assert.That(system).IsNotNull();
        await Assert.That(family).IsNotNull();
        await Assert.That(candidates).IsNotNull();
        await Assert.That(missing).IsEqualTo(0);
    }

    /// <summary>Saves the system's default font to a file.</summary>
    /// <param name="path">The file.</param>
    /// <returns>A task that ends when the file is written.</returns>
    private static async Task WriteFontAsync(string path)
    {
        using var stream = SKTypeface.Default.OpenStream();
        var bytes = new byte[stream.Length];
        _ = stream.Read(bytes, bytes.Length);
        await File.WriteAllBytesAsync(path, bytes);
    }
}
