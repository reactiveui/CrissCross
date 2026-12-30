// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.FontResolvers;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks fonts are found by name, from a file and by the characters they must show.</summary>
public sealed partial class FontsTests
{
    /// <summary>A value that no font setting has.</summary>
    private const int Unknown = -1;

    /// <summary>The most characters a font is missing, and the most fonts to choose from.</summary>
    private const int MaximumMissing = 5;

    /// <summary>A character that needs two code units.</summary>
    private const string Emoji = "\U0001F600";

    /// <summary>A letter with a separate accent, which is one text element made from two code points.</summary>
    private const string AccentedLetter = "e\u0301";

    /// <summary>Checks the system fonts can be made in each style, and a missing one gives nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SystemFonts_AreFoundByName()
    {
        SystemFontResolver resolver = new();
        await Assert.That(resolver.CreateTypeface(MissingName, false, false)).IsNull();
        await Assert.That(resolver.CreateTypeface(SKFontManager.Default.GetFamilyName(0), true, true)).IsNotNull();
        await Assert.That(resolver.CreateTypeface(SKFontManager.Default.GetFamilyName(0), false, false, FontSpacing.Expanded)).IsNotNull();
        await Assert.That(Fonts.GetTypeface(Fonts.Default, true, true)).IsNotNull();
        await Assert.That(Fonts.System).IsEqualTo(SKTypeface.Default.FamilyName);
    }

    /// <summary>Checks a font that can show the text is found, and blank text keeps the default.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Detect_FindsAFontForTheText()
    {
        await Assert.That(Fonts.Detect(" ")).IsEqualTo(Fonts.Default);
        await Assert.That(Fonts.Detect(AccentedLetter)).IsEqualTo(Fonts.Default);
        var name = Fonts.Detect("plain text");
        await Assert.That(Fonts.CountMissingGlyphs(name, Fonts.GetStandaloneCodePoints("plain text"))).IsEqualTo(0);
        await Assert.That(Fonts.Detect($"a{Emoji}\u4F60\u0416")).IsNotEmpty();
    }

    /// <summary>Checks the font missing the fewest characters is chosen, and the default is kept unless another is better.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ChooseFont_TakesTheMostComplete()
    {
        var checks = PropertyCheck.Holds(Gen.Int[0, MaximumMissing].Array[1, MaximumMissing], static missing =>
        {
            var names = new List<string>(Array.ConvertAll(missing, static _ => string.Empty));
            for (int i = 0; i < names.Count; i++)
            {
                names[i] = i.ToString();
            }

            var chosen = int.Parse(Fonts.ChooseFont(names[0], missing[0], names.GetRange(1, names.Count - 1), name => missing[int.Parse(name)]));
            return Array.TrueForAll(missing, count => missing[chosen] <= count) && Array.IndexOf(missing, missing[chosen]) == chosen;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks text splits into code points and joins back together.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CodePoints_JoinBackIntoTheText()
    {
        var checks = PropertyCheck.Holds(Gen.OneOf("a", "Z", " ", Emoji, AccentedLetter, "\u4F60").Array, static parts =>
        {
            var text = string.Concat(parts);
            var elements = Fonts.ConvertStringToTextElements(text);
            var joined = string.Concat(elements.ConvertAll(static element =>
                string.Concat(Fonts.ConvertTextElementToUtf32CodePoints(element).ConvertAll(char.ConvertFromUtf32))));
            return joined == text
                && elements.Count == parts.Length
                && Fonts.GetStandaloneCodePoints(text).Count == Array.FindAll(parts, static part => part != AccentedLetter).Length;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks every font setting has a match in the drawing library, with the same name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FontSettings_KeepTheirNames()
    {
        await Assert.That(Array.TrueForAll(Enum.GetValues<FontSlant>(), static slant => slant.ToSKFontStyleSlant().ToString() == slant.ToString())).IsTrue();
        await Assert.That(Array.TrueForAll(Enum.GetValues<FontSpacing>(), static width => width == FontSpacing.None || width.ToSKFontStyleWidth().ToString() == width.ToString())).IsTrue();
        await Assert.That(Array.TrueForAll(Enum.GetValues<FontWeight>(), static weight => weight.ToSKFontStyleWeight().ToString() == weight.ToString())).IsTrue();
        await Assert.That(static () => ((FontSlant)Unknown).ToSKFontStyleSlant()).Throws<ArgumentOutOfRangeException>();
        await Assert.That(static () => FontSpacing.None.ToSKFontStyleWidth()).Throws<ArgumentOutOfRangeException>();
        await Assert.That(static () => ((FontSpacing)Unknown).ToSKFontStyleWidth()).Throws<ArgumentOutOfRangeException>();
        await Assert.That(static () => ((FontWeight)Unknown).ToSKFontStyleWeight()).Throws<ArgumentOutOfRangeException>();
    }
}
