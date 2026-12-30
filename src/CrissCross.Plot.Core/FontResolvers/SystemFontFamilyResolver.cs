// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.FontResolvers;

/// <summary>Provides installed system font family names for the font facade and resolver.</summary>
internal static class SystemFontFamilyResolver
{
    /// <summary>The monospace fonts looked for, best first. Skia answers with the default typeface when none is installed.</summary>
    private static readonly string[] MonospaceFonts = ["Roboto Mono", "Consolas", "DejaVu Sans Mono", "Courier", "Menlo"];

    /// <summary>The serif fonts looked for, best first.</summary>
    private static readonly string[] SerifFonts = ["Times New Roman", "DejaVu Serif", "Times"];

    /// <summary>Gets the installed sans-serif font family name.</summary>
    /// <returns>The preferred installed sans-serif font.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string InstalledSansFont() => ChooseSansFont(SKTypeface.Default.FamilyName, GetInstalledFonts());

    /// <summary>Gets the installed monospace font family name.</summary>
    /// <returns>The preferred installed monospace font.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string InstalledMonospaceFont() => SKTypeface.FromFamilyName(FirstInstalled(MonospaceFonts, GetInstalledFonts())).FamilyName;

    /// <summary>Gets the installed serif font family name.</summary>
    /// <returns>The preferred installed serif font.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string InstalledSerifFont() => SKTypeface.FromFamilyName(FirstInstalled(SerifFonts, GetInstalledFonts())).FamilyName;

    /// <summary>Chooses the sans-serif font, favoring "Open Sans" over "Segoe UI" for its better anti-aliasing.</summary>
    /// <param name="systemFont">The system default font.</param>
    /// <param name="installedFonts">The installed font families.</param>
    /// <returns>The chosen family name.</returns>
    internal static string ChooseSansFont(string systemFont, HashSet<string> installedFonts) =>
        systemFont == "Segoe UI" && installedFonts.Contains("Open Sans") ? "Open Sans" : systemFont;

    /// <summary>Gets the first of the preferred fonts that is installed.</summary>
    /// <param name="preferredFonts">The fonts looked for, best first.</param>
    /// <param name="installedFonts">The installed font families.</param>
    /// <returns>The family name, or <see langword="null"/> when none is installed.</returns>
    internal static string? FirstInstalled(string[] preferredFonts, HashSet<string> installedFonts)
    {
        foreach (var preferredFont in preferredFonts)
        {
            if (installedFonts.Contains(preferredFont))
            {
                return preferredFont;
            }
        }

        return null;
    }

    /// <summary>Determines whether the specified font family is installed.</summary>
    /// <param name="fontName">The font family name to look up.</param>
    /// <returns><see langword="true"/> when the font family is installed.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool IsInstalled(string fontName) => GetInstalledFonts().Contains(fontName);

    /// <summary>Gets the installed font family names for case-insensitive lookup.</summary>
    /// <returns>The installed font family names.</returns>
    private static HashSet<string> GetInstalledFonts() => new(SKFontManager.Default.FontFamilies, StringComparer.InvariantCultureIgnoreCase);
}
