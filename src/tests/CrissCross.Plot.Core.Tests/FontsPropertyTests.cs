// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.FontResolvers;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.SharedBranchContractCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Fonts</c>.</summary>
public sealed class FontsPropertyTests
{
    /// <summary>Checks fonts are found, counted and made through every resolver.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Fonts_AreFoundAndCounted()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, CatalogueCases.Most], Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (length, bold, italic) = input;
            var text = new string('a', length);
            var points = Fonts.GetStandaloneCodePoints(text);

            // Only an element made of one code point stands alone.
            var joined = Fonts.GetStandaloneCodePoints([[length], [length, length]]);
            var family = Fonts.System;
            var fallbackFamily = Fonts.GetDefaultFontFamily();
            var weight = bold ? FontWeight.Bold : FontWeight.Normal;
            var slant = italic ? FontSlant.Italic : FontSlant.Upright;
            var exact = Fonts.GetTypeface(family, weight, slant, FontSpacing.Normal);
            var named = Fonts.GetTypeface(family, bold, italic, FontSpacing.Normal);
            var ok = points.Count == length && joined.Count == 1 && joined[0] == length && ReferenceEquals(exact, named) && !string.IsNullOrEmpty(family)
                && fallbackFamily is not null && Fonts.CountMissingGlyphs(family, points) == 0 && Fonts.GetCandidateFontsForString(points).Count <= 1;
            foreach (var resolver in new IFontResolver[] { new SystemFontResolver() })
            {
                ok &= resolver.CreateTypeface(family, weight, slant, FontSpacing.Normal) is not null && resolver.CreateTypeface(family, bold, italic) is not null;
            }

            SystemFontResolver system = new();
            using var made = system.CreateTypeface(family, bold, italic, FontSpacing.Normal);
            using var fallback = SystemFontResolver.CreateDefaultTypeface();
            return ok && made is not null && fallback is not null && SystemFontResolver.DefaultSystemFont() == Fonts.System;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the number of remembered typefaces stops at its limit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Typefaces_RememberedStayWithinTheLimit()
    {
        for (var index = 0; index <= MemoryLimitCases.SampleDefaults.MaximumCachedTypefaces; index++)
        {
            _ = Fonts.GetTypeface($"no such font {index}", false, false);
        }

        var checks = PropertyCheck.Holds(Gen.String, static name =>
            Fonts.GetTypeface(name, false, false) is not null && Fonts.CachedTypefaceCount <= MemoryLimitCases.SampleDefaults.MaximumCachedTypefaces);
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks fonts are chosen by what is installed, and missing ones are answered for.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FontChoices_FollowWhatIsInstalled()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (first, second) = input;
            HashSet<string> installed = [with(StringComparer.OrdinalIgnoreCase)];
            if (first)
            {
                _ = installed.Add(SharedBranchContractCases.First);
            }

            if (second)
            {
                _ = installed.Add(SharedBranchContractCases.Second);
                _ = installed.Add("Open Sans");
            }

            string[] preferred = [SharedBranchContractCases.First, SharedBranchContractCases.Second];
            var found = SystemFontFamilyResolver.FirstInstalled(preferred, installed);
            var expected = first ? SharedBranchContractCases.First : null;
            expected ??= second ? SharedBranchContractCases.Second : null;
            var sans = SystemFontFamilyResolver.ChooseSansFont("Segoe UI", installed);
            var other = SystemFontFamilyResolver.ChooseSansFont(SharedBranchContractCases.First, installed);
            var fallback = SKTypeface.FromFamilyName(null).FamilyName == SKTypeface.Default.FamilyName;
            List<int> letters = [Unprinted];
            var missing = Fonts.CountGlyphsMissingFrom(null, letters);
            var name = Fonts.FamilyNameOf(null);
            var real = Fonts.FamilyNameOf(SKTypeface.Default);
            var chosen = Fonts.Detect(char.ConvertFromUtf32(Unprinted));

            return found == expected && sans == (second ? "Open Sans" : "Segoe UI") && other == SharedBranchContractCases.First && fallback
                && missing == int.MaxValue && name.Length == 0 && real == SKTypeface.Default.FamilyName && chosen is not null;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks font helpers answer for typefaces that are and are not there.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FontHelpers_AnswerForMissingTypefaces()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, SharedTailContractCases.Most], static size =>
        {
            var noTypeface = false;
            try
            {
                _ = SystemFontResolver.Required(null, "none");
            }
            catch (InvalidOperationException)
            {
                noTypeface = true;
            }

            HashSet<string> families = [];
            Fonts.AddFamily(families, null);
            var empty = families.Count;
            Fonts.AddFamily(families, SKTypeface.Default);
            List<int> letters = [size];
            List<string> candidates = [Fonts.Default];
            var chosen = Fonts.DetectAmong(candidates, letters, int.MaxValue);
            return noTypeface && empty == 0 && families.Count == 1 && chosen == Fonts.Default;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
