// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Fonts</c>.</summary>
public sealed partial class FontsPropertyTests
{
    /// <summary>Checks the text elements join back into the text, and their code points are its runes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ConvertStringToTextElementsAndCodePoints_LoseNothing()
    {
        var checks = PropertyCheck.Holds(TextCases(), static input =>
        {
            var text = string.Concat(input);
            var elements = CrissCross.Plot.Fonts.ConvertStringToTextElements(text);
            var codes = new List<int>();
            foreach (var element in elements)
            {
                codes.AddRange(CrissCross.Plot.Fonts.ConvertTextElementToUtf32CodePoints(element));
            }

            var expected = new List<int>();
            foreach (var rune in text.EnumerateRunes())
            {
                expected.Add(rune.Value);
            }

            var same = string.Concat(elements) == text && codes.Count == expected.Count;
            for (var i = 0; same && i < codes.Count; i++)
            {
                same = codes[i] == expected[i];
            }

            return same;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a new font style takes the chosen weight, slant and width, and a reset goes back to plain ones.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DefaultsAndReset_ShapeNewFontStyles()
    {
        var checks = PropertyCheck.Holds(DefaultCases(), static input =>
        {
            CrissCross.Plot.Fonts.DefaultWeight = input.Weight;
            CrissCross.Plot.Fonts.DefaultSlant = input.Slant;
            CrissCross.Plot.Fonts.DefaultWidth = input.Width;
            var chosen = new FontStyle();
            CrissCross.Plot.Fonts.Reset();
            var plain = new FontStyle();
            return chosen.Weight == input.Weight && chosen.Slant == input.Slant && chosen.Width == input.Width
                && CrissCross.Plot.Fonts.DefaultWeight is null && CrissCross.Plot.Fonts.DefaultSlant is null && CrissCross.Plot.Fonts.DefaultWidth is null
                && plain.Weight == FontWeight.Normal && plain.Slant == FontSlant.Upright && plain.Width == FontSpacing.Normal;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a font added from a file is resolved under its name and style only.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AddFontFileAndFontResolvers_FindTheFileByItsName()
    {
        var checks = PropertyCheck.Holds(FileCases(), static input =>
        {
            using var source = SKTypeface.Default.OpenStream();
            var bytes = new byte[source.Length];
            _ = source.Read(bytes, bytes.Length);
            var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            File.WriteAllBytes(path, bytes);
            var resolvers = CrissCross.Plot.Fonts.FontResolvers.Count;
            CrissCross.Plot.Fonts.AddFontFile(input.Name, path, input.Bold, input.Italic);
            var added = CrissCross.Plot.Fonts.FontResolvers[^1];
            using var found = added.CreateTypeface(input.Name, input.Bold, input.Italic);
            using var other = added.CreateTypeface(input.Name, !input.Bold, input.Italic);
            var right = CrissCross.Plot.Fonts.FontResolvers.Count == resolvers + 1 && found is not null && other is null;
            _ = CrissCross.Plot.Fonts.FontResolvers.Remove(added);
            File.Delete(path);
            return right;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Makes runs of plain, accented, combined and paired characters.</summary>
    /// <returns>The generator.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static Gen<string[]> TextCases() => Gen.OneOf("a", "Z", " ", "\u00E9", "e\u0301", "\u4E2D", "\U0001F600").Array[0, 8];

    /// <summary>Makes a weight, slant and width to choose.</summary>
    /// <returns>The generator.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static Gen<DefaultCase> DefaultCases() => Gen.Select(
        Gen.OneOf(FontWeight.Light, FontWeight.Normal, FontWeight.Bold),
        Gen.OneOf(FontSlant.Upright, FontSlant.Italic),
        Gen.OneOf(FontSpacing.Condensed, FontSpacing.Normal, FontSpacing.Expanded),
        static (weight, slant, width) => new DefaultCase(weight, slant, width));

    /// <summary>Makes a name and style to add a font with.</summary>
    /// <returns>The generator.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static Gen<FileCase> FileCases() => Gen.Select(Gen.String[Gen.Char['a', 'z'], 4, 8], Gen.Bool, Gen.Bool, static (name, bold, italic) => new FileCase(name, bold, italic));

    /// <summary>A weight, slant and width.</summary>
    /// <param name="Weight">The weight.</param>
    /// <param name="Slant">The slant.</param>
    /// <param name="Width">The width.</param>
    private readonly record struct DefaultCase(FontWeight Weight, FontSlant Slant, FontSpacing Width);

    /// <summary>A name and style.</summary>
    /// <param name="Name">The name.</param>
    /// <param name="Bold">Whether bold.</param>
    /// <param name="Italic">Whether italic.</param>
    private readonly record struct FileCase(string Name, bool Bold, bool Italic);
}
