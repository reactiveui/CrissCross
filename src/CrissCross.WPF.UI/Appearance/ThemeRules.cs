// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Appearance;
#else
namespace CrissCross.WPF.UI.Appearance;
#endif

/// <summary>Decides how the Windows theme maps to the app theme, its resource files and its colors.</summary>
internal static class ThemeRules
{
    /// <summary>The background of a window in a light app, as ARGB.</summary>
    private const uint LightBackground = 0xFFFAFAFA;

    /// <summary>The background of a window in a dark app, as ARGB.</summary>
    private const uint DarkBackground = 0xFF202020;

    /// <summary>The background of the first high contrast theme, as ARGB.</summary>
    private const uint HighContrast1Background = 0xFF2D3236;

    /// <summary>The background of the second high contrast theme, as ARGB.</summary>
    private const uint HighContrast2Background = 0xFF000000;

    /// <summary>The background of the white high contrast theme and of unnamed ones, as ARGB.</summary>
    private const uint HighContrastWhiteBackground = 0xFFFFFAEF;

    /// <summary>Gets the app theme that follows a Windows theme, using light for one that says nothing.</summary>
    /// <param name="systemTheme">The Windows theme.</param>
    /// <returns>The app theme.</returns>
    internal static ApplicationTheme ToApplicationTheme(SystemTheme systemTheme)
    {
        var reported = ToReportedTheme(systemTheme);
        return reported == ApplicationTheme.Unknown ? ApplicationTheme.Light : reported;
    }

    /// <summary>Gets the app theme that stands for a Windows theme.</summary>
    /// <param name="systemTheme">The Windows theme.</param>
    /// <returns>The app theme, or unknown.</returns>
    internal static ApplicationTheme ToReportedTheme(SystemTheme systemTheme) => systemTheme switch
    {
        SystemTheme.Light or SystemTheme.Sunrise or SystemTheme.Flow => ApplicationTheme.Light,
        SystemTheme.Dark or SystemTheme.Glow or SystemTheme.CapturedMotion => ApplicationTheme.Dark,
        SystemTheme.HCBlack or SystemTheme.HC1 or SystemTheme.HC2 or SystemTheme.HCWhite => ApplicationTheme.HighContrast,
        _ => ApplicationTheme.Unknown,
    };

    /// <summary>Gets the name of the resource file of an app theme.</summary>
    /// <param name="applicationTheme">The app theme.</param>
    /// <param name="systemTheme">The Windows theme, which picks the high contrast file.</param>
    /// <param name="otherHighContrast">The high contrast file used when Windows names none.</param>
    /// <returns>The file name without its extension.</returns>
    internal static string ThemeName(ApplicationTheme? applicationTheme, SystemTheme systemTheme, string otherHighContrast) =>
        applicationTheme switch
        {
            ApplicationTheme.Dark => "Dark",
            ApplicationTheme.HighContrast => systemTheme switch
            {
                SystemTheme.HC1 => "HC1",
                SystemTheme.HC2 => "HC2",
                SystemTheme.HCBlack => "HCBlack",
                SystemTheme.HCWhite => "HCWhite",
                _ => otherHighContrast,
            },
            _ => "Light",
        };

    /// <summary>Gets the window background used when the theme resources hold none.</summary>
    /// <param name="applicationTheme">The app theme.</param>
    /// <param name="systemTheme">The Windows theme, which picks the high contrast color.</param>
    /// <returns>The color as ARGB.</returns>
    internal static uint FallbackBackground(ApplicationTheme applicationTheme, SystemTheme systemTheme) =>
        applicationTheme switch
        {
            ApplicationTheme.HighContrast => systemTheme switch
            {
                SystemTheme.HC1 => HighContrast1Background,
                SystemTheme.HC2 => HighContrast2Background,
                SystemTheme.HCBlack => DarkBackground,
                _ => HighContrastWhiteBackground,
            },
            ApplicationTheme.Dark => DarkBackground,
            _ => LightBackground,
        };

    /// <summary>Reads the app theme from the address of a theme resource file.</summary>
    /// <param name="address">The address.</param>
    /// <returns>The theme, or unknown.</returns>
    internal static ApplicationTheme FromDictionaryAddress(string address)
    {
        string[] highContrast = ["hc1", "hc2", "hcblack", "hcwhite", "highcontrast"];
        var normalized = address.Trim().ToLowerInvariant();
        if (Array.Exists(highContrast, normalized.Contains))
        {
            return ApplicationTheme.HighContrast;
        }

        if (normalized.Contains("light"))
        {
            return ApplicationTheme.Light;
        }

        return normalized.Contains("dark") ? ApplicationTheme.Dark : ApplicationTheme.Unknown;
    }

    /// <summary>Checks whether the app theme is the one Windows is using.</summary>
    /// <param name="applicationTheme">The app theme.</param>
    /// <param name="systemTheme">The Windows theme.</param>
    /// <param name="systemHighContrast">Whether Windows is in high contrast.</param>
    /// <returns>True when they match.</returns>
    internal static bool Matches(ApplicationTheme applicationTheme, SystemTheme systemTheme, bool systemHighContrast) =>
        applicationTheme switch
        {
            ApplicationTheme.Dark or ApplicationTheme.Light => ToReportedTheme(systemTheme) == applicationTheme,
            _ => applicationTheme == ApplicationTheme.HighContrast && systemHighContrast,
        };
}
