// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using CrissCross.Plot.FontResolvers;

namespace CrissCross.Plot;

/// <summary>Cross-platform tools for working with fonts.</summary>
public static class Fonts
{
    /* Typefaces are cached to improve performance. */
    /// <summary>The cache of resolved typefaces indexed by font family and style.</summary>
    private static readonly ConcurrentDictionary<TypefaceKey, SKTypeface> TypefaceCache = [];

    /// <summary>Guards adding to and shrinking the typeface cache.</summary>
    private static readonly Lock CacheGate = new();

    /// <summary>The limits the cache was last brought within.</summary>
    private static PlotResourceLimits? _appliedLimits;

    /// <summary>Gets the font resolvers that create typefaces from names and style information.</summary>
    public static List<IFontResolver> FontResolvers { get; } = [new SystemFontResolver()];

    /// <summary>Gets or sets the default font weight.</summary>
    public static FontWeight? DefaultWeight { get; set; }

    /// <summary>Gets or sets the default font slant.</summary>
    public static FontSlant? DefaultSlant { get; set; }

    /// <summary>Gets or sets the default font spacing.</summary>
    public static FontSpacing? DefaultWidth { get; set; }

    /// <summary>Gets or sets the default typeface style.</summary>
    public static SKTypeface? DefaultFontStyle { get; set; }

    /// <summary>Gets or sets the font used for most text rendering.</summary>
    public static string Default { get; set; } = SystemFontFamilyResolver.InstalledSansFont();

    /// <summary>Gets or sets the name of an installed sans-serif font.</summary>
    public static string Sans { get; set; } = SystemFontFamilyResolver.InstalledSansFont();

    /// <summary>Gets or sets the name of an installed serif font.</summary>
    public static string Serif { get; set; } = SystemFontFamilyResolver.InstalledSerifFont();

    /// <summary>Gets or sets the name of an installed monospace font.</summary>
    public static string Monospace { get; set; } = SystemFontFamilyResolver.InstalledMonospaceFont();

    /// <summary>Gets the default system font name.</summary>
    public static string System => SystemFontResolver.DefaultSystemFont();

    /// <summary>Gets the number of typefaces remembered.</summary>
    internal static int CachedTypefaceCount => TypefaceCache.Count;

    /// <summary>Adds an installed TTF file as a font resolver using regular upright style.</summary>
    /// <param name="name">The font family name.</param>
    /// <param name="path">The path to the font file.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void AddFontFile(string name, string path) => AddFontFile(name, path, false, false);

    /// <summary>Adds an installed TTF file as a font resolver with the specified weight.</summary>
    /// <param name="name">The font family name.</param>
    /// <param name="path">The path to the font file.</param>
    /// <param name="bold">Whether the font should use bold weight.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void AddFontFile(string name, string path, bool bold) => AddFontFile(name, path, bold, false);

    /// <summary>Adds a font resolver that creates a typeface from a TTF file.</summary>
    /// <param name="name">The font family name.</param>
    /// <param name="path">The path to the font file.</param>
    /// <param name="bold">Whether the font should use bold weight.</param>
    /// <param name="italic">Whether the font should use italic slant.</param>
    public static void AddFontFile(string name, string path, bool bold, bool italic)
    {
        var weight = bold ? FontWeight.Bold : FontWeight.Normal;
        var slant = italic ? FontSlant.Italic : FontSlant.Upright;
        const FontSpacing width = FontSpacing.Normal;
        FileFontResolver resolver = new(name, path, weight, slant, width);
        FontResolvers.Add(resolver);

        // The name may already have been asked for and given the default typeface.
        TypefaceCache.Clear();
    }

    /// <summary>Gets a typeface for the requested font name and style, using a cached typeface when available.</summary>
    /// <param name="fontName">The font family name.</param>
    /// <param name="weight">The requested font weight.</param>
    /// <param name="slant">The requested font slant.</param>
    /// <param name="spacing">The requested font spacing.</param>
    /// <returns>The matching typeface, or the default typeface when no resolver matches.</returns>
    public static SKTypeface GetTypeface(string fontName, FontWeight weight, FontSlant slant, FontSpacing spacing)
    {
        TypefaceKey typefaceCacheKey = new(fontName, weight, slant, spacing);

        ApplyCacheLimit(PlotResourceLimits.Default);

        if (TypefaceCache.TryGetValue(typefaceCacheKey, out SKTypeface? cachedTypeface) && cachedTypeface is not null)
        {
            return cachedTypeface;
        }

        foreach (var resolver in FontResolvers)
        {
            var resolvedTypeface = resolver.CreateTypeface(fontName, weight, slant, spacing);
            if (resolvedTypeface is null)
            {
                continue;
            }

            Remember(typefaceCacheKey, resolvedTypeface);
            return resolvedTypeface;
        }

        var defaultTypeface = SystemFontResolver.CreateDefaultTypeface();
        Remember(typefaceCacheKey, defaultTypeface);
        return defaultTypeface;
    }

    /// <summary>Gets a typeface for the requested font name and basic style.</summary>
    /// <param name="fontName">The font family name.</param>
    /// <param name="bold">Whether to use bold weight.</param>
    /// <param name="italic">Whether to use italic slant.</param>
    /// <returns>The matching typeface, or the default typeface when no resolver matches.</returns>
    public static SKTypeface GetTypeface(string fontName, bool bold, bool italic)
    {
        var weight = bold ? FontWeight.Bold : FontWeight.Normal;
        var slant = italic ? FontSlant.Italic : FontSlant.Upright;
        const FontSpacing width = FontSpacing.Normal;
        return GetTypeface(fontName, weight, slant, width);
    }

    /// <summary>Gets a typeface for the requested font name, style, and spacing.</summary>
    /// <param name="fontName">The font family name.</param>
    /// <param name="bold">Whether to use bold weight.</param>
    /// <param name="italic">Whether to use italic slant.</param>
    /// <param name="width">The requested font spacing.</param>
    /// <returns>The matching typeface, or the default typeface when no resolver matches.</returns>
    public static SKTypeface GetTypeface(string fontName, bool bold, bool italic, FontSpacing width)
    {
        var weight = bold ? FontWeight.Bold : FontWeight.Normal;
        var slant = italic ? FontSlant.Italic : FontSlant.Upright;
        return GetTypeface(fontName, weight, slant, width);
    }

    /// <summary>Finds an installed system font that best supports the characters in the text.</summary>
    /// <param name="text">The text whose characters should be supported.</param>
    /// <returns>The best matching font family, or the default font when no ideal match is found.</returns>
    public static string Detect(string text)
    {
        // TODO: Replace unrenderable characters with the Unicode replacement character (U+FFFD)
        //         Should replace characters consisting of multiple code points, as well as missing glyphs.
        // We ignore Unicode characters that are made up of multiple code points since it looks like they
        // cannot be rendered without more work, e.g. by using HarfBuzz or similar at higher levels.
        // The function breaks down the input text string into "text elements" (=grapheme clusters).
        // A text element can consist of multiple Unicode code points.
        // Each code point can consist of 1 or 2 C# 'char's (=UTF-16 code units).
        if (string.IsNullOrWhiteSpace(text))
        {
            return Fonts.Default;
        }

        var standaloneCodePoints = GetStandaloneCodePoints(text);
        var missingGlyphs = CountMissingGlyphs(Default, standaloneCodePoints);
        return missingGlyphs == 0
            ? Default
            : DetectAmong(GetCandidateFontsForString(standaloneCodePoints), standaloneCodePoints, missingGlyphs);
    }

    /// <summary>Gets the family name of the system's default typeface.</summary>
    /// <returns>The system default font family, or an empty string when unavailable.</returns>
    public static string GetDefaultFontFamily()
    {
        using var typeface = SKFontManager.Default.MatchCharacter(' ');

        return FamilyNameOf(typeface);
    }

    /// <summary>Gets installed font families that contain at least one requested code point.</summary>
    /// <param name="standaloneCodePoints">The Unicode code points to match.</param>
    /// <returns>The distinct candidate font families.</returns>
    public static List<string> GetCandidateFontsForString(List<int> standaloneCodePoints)
    {
        HashSet<string> candidateFontNames = []; // Using HashSet to avoid duplicates

        foreach (var standaloneCodePoint in standaloneCodePoints)
        {
            using var typeface = SKFontManager.Default.MatchCharacter(standaloneCodePoint);
            AddFamily(candidateFontNames, typeface);

            _ = char.ConvertFromUtf32(standaloneCodePoint);
        }

        return [.. candidateFontNames];
    }

    /// <summary>Counts code points that are missing from the specified font.</summary>
    /// <param name="fontName">The font family to inspect.</param>
    /// <param name="standaloneCodePoints">The Unicode code points to test.</param>
    /// <returns>The number of missing glyphs, or <see cref="int.MaxValue"/> when the typeface is unavailable.</returns>
    public static int CountMissingGlyphs(string fontName, List<int> standaloneCodePoints)
    {
        using var typeface = SKTypeface.FromFamilyName(fontName);
        return CountGlyphsMissingFrom(typeface, standaloneCodePoints);
    }

    /// <summary>Gets standalone Unicode code points from text.</summary>
    /// <param name="inputText">The text to inspect.</param>
    /// <returns>The code points that occur as standalone text elements.</returns>
    public static List<int> GetStandaloneCodePoints(string inputText)
    {
        var textElements = ConvertStringToTextElements(inputText);
        List<List<int>> codePoints = [];
        foreach (var textElement in textElements)
        {
            codePoints.Add(ConvertTextElementToUtf32CodePoints(textElement));
        }

        return GetStandaloneCodePoints(codePoints);
    }

    /// <summary>Filters code point lists to include only standalone text elements.</summary>
    /// <param name="codePointLists">The code points for each text element.</param>
    /// <returns>The single code points from text elements containing exactly one code point.</returns>
    public static List<int> GetStandaloneCodePoints(IEnumerable<List<int>> codePointLists)
    {
        // Take a list of code point lists as input.
        // Each code point list must correspond to a single text element (grapheme cluster).
        // Filter the list to retain the code point lists made up of single code points,
        // i.e. remove combining characters, etc.
        // Return as a flattened list of the remaining standalone code points.
        List<int> codePoints = [];

        foreach (var codePointList in codePointLists)
        {
            if (codePointList.Count == 1)
            {
                codePoints.Add(codePointList[0]);
            }
        }

        return codePoints;
    }

    /// <summary>Splits a string into Unicode text elements.</summary>
    /// <param name="textString">The string to split.</param>
    /// <returns>The text elements in their original order.</returns>
    public static List<string> ConvertStringToTextElements(string textString)
    {
        List<string> resultList = [];

        var chars = StringInfo.GetTextElementEnumerator(textString);
        while (chars.MoveNext())
        {
            var textElement = chars.GetTextElement();

            resultList.Add(textElement);
        }

        return resultList;
    }

    /// <summary>Converts a text element (grapheme cluster) into its Unicode code points.</summary>
    /// <param name="textElement">The text element to convert.</param>
    /// <returns>The UTF-32 code points represented by the text element.</returns>
    public static List<int> ConvertTextElementToUtf32CodePoints(string textElement)
    {
        const int SurrogatePairCodeUnitLength = 2;
        List<int> resultList = [];

        var i = 0;
        while (i < textElement.Length)
        {
            // ArgumentOutOfRangeException is possible for malformed input strings,
            // we let that propagate up to the user
            var codePoint = char.ConvertToUtf32(textElement, i);
            resultList.Add(codePoint);

            // Did we consume one or two chars?
            if (char.IsHighSurrogate(textElement, i))
            {
                i += SurrogatePairCodeUnitLength;
            }
            else
            {
                i++;
            }
        }

        return resultList;
    }

    /// <summary>Resets the default font styles and family names to system defaults.</summary>
    public static void Reset()
    {
        DefaultWeight = null;
        DefaultSlant = null;
        DefaultWidth = null;
        DefaultFontStyle = null;

        Default = SystemFontFamilyResolver.InstalledSansFont();
        Sans = SystemFontFamilyResolver.InstalledSansFont();
        Serif = SystemFontFamilyResolver.InstalledSerifFont();
        Monospace = SystemFontFamilyResolver.InstalledMonospaceFont();
    }

    /// <summary>Chooses between the default font and candidates by the characters each is missing.</summary>
    /// <param name="candidates">The other fonts.</param>
    /// <param name="standaloneCodePoints">The Unicode code points to draw.</param>
    /// <param name="defaultMissing">The number of characters the default font is missing.</param>
    /// <returns>The name of the chosen font.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string DetectAmong(List<string> candidates, List<int> standaloneCodePoints, int defaultMissing) =>
        ChooseFont(Default, defaultMissing, candidates, name => CountMissingGlyphs(name, standaloneCodePoints));

    /// <summary>Adds the family of a typeface that may not have been found.</summary>
    /// <param name="families">The families.</param>
    /// <param name="typeface">The typeface, or <see langword="null"/>.</param>
    internal static void AddFamily(HashSet<string> families, SKTypeface? typeface)
    {
        var family = FamilyNameOf(typeface);
        if (family.Length == 0)
        {
            return;
        }

        _ = families.Add(family);
    }

    /// <summary>Gets the family name of a typeface that may not have been found.</summary>
    /// <param name="typeface">The typeface, or <see langword="null"/>.</param>
    /// <returns>The family name, or an empty string without a typeface.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string FamilyNameOf(SKTypeface? typeface) => typeface?.FamilyName ?? string.Empty;

    /// <summary>Counts code points that are missing from a typeface that may not have been found.</summary>
    /// <param name="typeface">The typeface, or <see langword="null"/>.</param>
    /// <param name="standaloneCodePoints">The Unicode code points to test.</param>
    /// <returns>The number of missing glyphs, or <see cref="int.MaxValue"/> without a typeface.</returns>
    internal static int CountGlyphsMissingFrom(SKTypeface? typeface, List<int> standaloneCodePoints)
    {
        if (typeface is null)
        {
            return int.MaxValue;
        }

        var missingGlyphCount = 0;
        using SKFont font = new(typeface);
        foreach (var standaloneCodePoint in standaloneCodePoints)
        {
            if (!font.ContainsGlyph(standaloneCodePoint))
            {
                missingGlyphCount++;
            }
        }

        StringBuilder text = new();
        foreach (var codePoint in standaloneCodePoints)
        {
            _ = text.Append(char.ConvertFromUtf32(codePoint));
        }

        Debug.WriteLine($"Input '{text}': Font {typeface.FamilyName} has {missingGlyphCount} items with missing glyphs");
        return missingGlyphCount;
    }

    /// <summary>Chooses the font that is missing the fewest characters. The first font wins a tie.</summary>
    /// <param name="defaultName">The font to use unless another is better.</param>
    /// <param name="defaultMissing">The number of characters the default font is missing.</param>
    /// <param name="candidates">The other fonts.</param>
    /// <param name="countMissing">Counts the characters a font is missing.</param>
    /// <returns>The name of the chosen font.</returns>
    internal static string ChooseFont(string defaultName, int defaultMissing, List<string> candidates, Func<string, int> countMissing)
    {
        var bestName = defaultName;
        var fewestMissing = defaultMissing;
        foreach (var candidate in candidates)
        {
            var missing = countMissing(candidate);
            if (missing >= fewestMissing)
            {
                continue;
            }

            bestName = candidate;
            fewestMissing = missing;
        }

        return bestName;
    }

    /// <summary>Shrinks the cache when the default limit has been replaced by a smaller one.</summary>
    /// <param name="limits">The limits now in use.</param>
    private static void ApplyCacheLimit(PlotResourceLimits limits)
    {
        if (ReferenceEquals(limits, Volatile.Read(ref _appliedLimits)))
        {
            return;
        }

        lock (CacheGate)
        {
            // A dropped typeface may still be drawing, so it is left for the finalizer rather than disposed.
            foreach (var entry in TypefaceCache)
            {
                if (TypefaceCache.Count <= limits.MaximumCachedTypefaces)
                {
                    break;
                }

                _ = TypefaceCache.TryRemove(entry.Key, out _);
            }

            Volatile.Write(ref _appliedLimits, limits);
        }
    }

    /// <summary>Keeps a typeface for reuse while there is room. Font names can come from data, so the cache is bounded.</summary>
    /// <param name="key">What the typeface was asked for by.</param>
    /// <param name="typeface">The typeface.</param>
    private static void Remember(in TypefaceKey key, SKTypeface typeface)
    {
        lock (CacheGate)
        {
            if (TypefaceCache.Count >= PlotResourceLimits.Default.MaximumCachedTypefaces)
            {
                return;
            }

            _ = TypefaceCache.TryAdd(key, typeface);
        }
    }
}
