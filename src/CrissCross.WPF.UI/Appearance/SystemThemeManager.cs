// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Win32;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Appearance;
#else
namespace CrissCross.WPF.UI.Appearance;
#endif

/// <summary>Reads the Windows theme and caches the result for later calls.</summary>
/// <example>
/// <code lang="csharp">
/// var currentWindowTheme = SystemThemeManager.GetCachedSystemTheme();
/// </code>
/// <code lang="csharp">
/// SystemThemeManager.UpdateSystemThemeCache();
/// var currentWindowTheme = SystemThemeManager.GetCachedSystemTheme();
/// </code>
/// </example>
public static partial class SystemThemeManager
{
    /// <summary>The values that change after start up.</summary>
    private static SystemThemeState _state;

    /// <summary>Gets the Windows glass color.</summary>
    public static Color GlassColor => SystemParameters.WindowGlassColor;

    /// <summary>Gets a value indicating whether the system is currently using the high contrast theme.</summary>
    public static bool HighContrast => SystemParameters.HighContrast;

    /// <summary>Reads the Windows theme from the registry again and replaces the cached theme.</summary>
    public static void UpdateSystemThemeCache() => _state = _state with { CachedTheme = GetCurrentSystemTheme() };

    /// <summary>Gets a system theme from a Windows theme path.</summary>
    /// <param name="currentTheme">The current theme path.</param>
    /// <returns>The mapped system theme, or <see cref="SystemTheme.Unknown"/>.</returns>
    internal static SystemTheme GetThemeFromPath(string currentTheme)
    {
        // A file path is an identifier: the culture's casing rules (Turkish I) must not change what it matches.
        var themePath = currentTheme.Trim();
        var mapping = System.Array.Find(_themeFileMappings, item => themePath.Contains(item.ThemeFile, StringComparison.OrdinalIgnoreCase));
        return mapping.Theme;
    }

    /// <summary>Gets light or dark from the Windows color settings.</summary>
    /// <param name="appsUseLightTheme">The app color setting.</param>
    /// <param name="systemUsesLightTheme">The system color setting, used when the app setting is not zero or one.</param>
    /// <returns>Dark if the chosen setting is zero. Otherwise, light.</returns>
    internal static SystemTheme GetThemeFromSettings(object? appsUseLightTheme, object? systemUsesLightTheme)
    {
        var chosen = appsUseLightTheme is 0 or 1 ? appsUseLightTheme : systemUsesLightTheme;
        return chosen is 0 ? SystemTheme.Dark : SystemTheme.Light;
    }

    /// <summary>Picks the theme from the theme file, falling back to the color settings if the file names none.</summary>
    /// <param name="currentTheme">The registry value naming the theme file.</param>
    /// <param name="appsUseLightTheme">The app color setting.</param>
    /// <param name="systemUsesLightTheme">The system color setting.</param>
    /// <returns>The mapped theme, or light or dark from the color settings.</returns>
    internal static SystemTheme ResolveSystemTheme(
        object? currentTheme,
        object? appsUseLightTheme,
        object? systemUsesLightTheme)
    {
        var mapped = currentTheme is string { Length: > 0 } path ? GetThemeFromPath(path) : SystemTheme.Unknown;
        return mapped != SystemTheme.Unknown ? mapped : GetThemeFromSettings(appsUseLightTheme, systemUsesLightTheme);
    }

    /// <summary>Reads the Windows theme from the registry.</summary>
    /// <returns>The mapped theme, or light or dark from the personalization settings.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static SystemTheme GetCurrentSystemTheme() => ResolveSystemTheme(
        Registry.GetValue(
            "HKEY_CURRENT_USER\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Themes",
            "CurrentTheme",
            "aero.theme"),
        Registry.GetValue(
            "HKEY_CURRENT_USER\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize",
            "AppsUseLightTheme",
            1),
        Registry.GetValue(
            "HKEY_CURRENT_USER\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize",
            "SystemUsesLightTheme",
            1));
}
