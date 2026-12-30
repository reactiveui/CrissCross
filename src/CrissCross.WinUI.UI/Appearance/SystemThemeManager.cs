// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Win32;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Appearance;
#else
namespace CrissCross.WinUI.UI.Appearance;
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
    /// <summary>The registry key with the color settings.</summary>
    private const string PersonalizeKey = "HKEY_CURRENT_USER\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize";

    /// <summary>The values that change.</summary>
    private static SystemThemeManagerState _state;

    /// <summary>Gets the Windows glass color.</summary>
    public static Color GlassColor => ApplicationAccentColorManager.GetColorizationColor();

    /// <summary>Gets a value indicating whether the system is currently using the high contrast theme.</summary>
    public static bool HighContrast => new Windows.UI.ViewManagement.AccessibilitySettings().HighContrast;

    /// <summary>Reads the system theme again.</summary>
    public static void UpdateSystemThemeCache()
    {
        var theme = GetCurrentSystemTheme();
        _state = _state with { CachedTheme = theme };
    }

    /// <summary>Chooses the system theme from the Windows settings.</summary>
    /// <param name="themePath">The path of the current theme file, or null when Windows names none.</param>
    /// <param name="appsUseLightTheme">The color setting of the apps, or null when it is missing.</param>
    /// <param name="systemUsesLightTheme">The color setting of the system, or null when it is missing.</param>
    /// <returns>The theme of the file, or light or dark from the color settings.</returns>
    internal static SystemTheme ResolveTheme(string? themePath, object? appsUseLightTheme, object? systemUsesLightTheme) =>
        !string.IsNullOrEmpty(themePath) && GetThemeFromPath(themePath) is var mapped && mapped != SystemTheme.Unknown
            ? mapped
            : GetThemeFromPersonalization(appsUseLightTheme, systemUsesLightTheme);

    /// <summary>Looks up the Windows theme file. Falls back to personalization settings if the file does not identify a theme.</summary>
    /// <returns>The mapped theme, or light or dark from the personalization settings.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static SystemTheme GetCurrentSystemTheme() => ResolveTheme(
        Registry.GetValue("HKEY_CURRENT_USER\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Themes", "CurrentTheme", "aero.theme") as string,
        Registry.GetValue(PersonalizeKey, "AppsUseLightTheme", 1),
        Registry.GetValue(PersonalizeKey, "SystemUsesLightTheme", 1));

    /// <summary>Gets a system theme from a Windows theme path.</summary>
    /// <param name="currentTheme">The current theme path.</param>
    /// <returns>The mapped system theme, or <see cref="SystemTheme.Unknown"/>.</returns>
    private static SystemTheme GetThemeFromPath(string currentTheme)
    {
        // A file path is an identifier: the culture's casing rules (Turkish I) must not change what it matches.
        var themePath = currentTheme.Trim();
        var mapping = System.Array.Find(_themeFileMappings, item => themePath.Contains(item.ThemeFile, StringComparison.OrdinalIgnoreCase));
        return mapping.Theme;
    }

    /// <summary>Reads the Windows app color setting before falling back to the system color setting.</summary>
    /// <param name="appsUseLightTheme">The setting of the apps, or null when the registry key is missing.</param>
    /// <param name="systemUsesLightTheme">The setting of the system, or null when the registry key is missing.</param>
    /// <returns>Dark if the chosen setting is zero. Otherwise, light.</returns>
    private static SystemTheme GetThemeFromPersonalization(object? appsUseLightTheme, object? systemUsesLightTheme)
    {
        if (appsUseLightTheme is 0 or 1)
        {
            return appsUseLightTheme is 0 ? SystemTheme.Dark : SystemTheme.Light;
        }

        return systemUsesLightTheme is 0 ? SystemTheme.Dark : SystemTheme.Light;
    }
}
