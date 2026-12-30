// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Platform;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Appearance;
#else
namespace CrissCross.Avalonia.UI.Appearance;
#endif

/// <summary>Detects the theme that the operating system uses, stores it, and follows the changes the platform reports.</summary>
public static class SystemThemeManager
{
    /// <summary>The handler that follows a change, kept so that the same one can be removed.</summary>
    private static readonly EventHandler<PlatformColorValues> ColorValuesHandler = OnColorValuesChanged;

    /// <summary>The last detected system theme.</summary>
    private static SystemThemeState _state;

    /// <summary>Gets the current system theme.</summary>
    /// <returns>
    /// The stored <see cref="SystemTheme"/>, detected on the first call and changed when the platform reports a change.
    /// It is read from the platform settings of the current Avalonia application: the light or dark variant, and
    /// <see cref="SystemTheme.HCWhite"/> or <see cref="SystemTheme.HCBlack"/> when high contrast is preferred.
    /// Without an application it is the light theme.
    /// </returns>
    public static SystemTheme GetSystemTheme()
    {
        var settings = GetPlatformSettings(Application.Current);
        if (_state.CachedTheme == SystemTheme.Unknown || !ReferenceEquals(settings, _state.Watched))
        {
            Update(settings);
        }

        return _state.CachedTheme;
    }

    /// <summary>Detects the system theme again and replaces the stored value.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void UpdateSystemThemeCache() => Update(GetPlatformSettings(Application.Current));

    /// <summary>Gets a value indicating whether the system is using high contrast.</summary>
    /// <returns><see langword="true"/> if the stored system theme is a high contrast theme; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsHighContrast() => IsHighContrast(GetSystemTheme());

    /// <summary>Gets a value indicating whether the system is using a dark theme.</summary>
    /// <returns><see langword="true"/> if the stored system theme is Dark, CapturedMotion or Glow; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsDark() => IsDark(GetSystemTheme());

    /// <summary>Gets a value indicating whether the system is using a light theme.</summary>
    /// <returns><see langword="true"/> if the stored system theme is Light, Flow or Sunrise; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsLight() => IsLight(GetSystemTheme());

    /// <summary>Determines whether a theme uses high contrast.</summary>
    /// <param name="theme">The theme.</param>
    /// <returns>Whether it does.</returns>
    internal static bool IsHighContrast(SystemTheme theme) => theme is SystemTheme.HC1 or SystemTheme.HC2 or SystemTheme.HCBlack or SystemTheme.HCWhite;

    /// <summary>Determines whether a theme is dark.</summary>
    /// <param name="theme">The theme.</param>
    /// <returns>Whether it is.</returns>
    internal static bool IsDark(SystemTheme theme) => theme is SystemTheme.Dark or SystemTheme.CapturedMotion or SystemTheme.Glow;

    /// <summary>Determines whether a theme is light.</summary>
    /// <param name="theme">The theme.</param>
    /// <returns>Whether it is.</returns>
    internal static bool IsLight(SystemTheme theme) => theme is SystemTheme.Light or SystemTheme.Flow or SystemTheme.Sunrise;

    /// <summary>Gets the theme for the values the platform reports.</summary>
    /// <param name="values">The values, or <see langword="null"/> when there are none.</param>
    /// <returns>The theme.</returns>
    internal static SystemTheme FromPlatformValues(PlatformColorValues? values)
    {
        if (values is null)
        {
            return SystemTheme.Light;
        }

        var isDark = values.ThemeVariant == PlatformThemeVariant.Dark;
        if (values.ContrastPreference == ColorContrastPreference.High)
        {
            return isDark ? SystemTheme.HCBlack : SystemTheme.HCWhite;
        }

        return isDark ? SystemTheme.Dark : SystemTheme.Light;
    }

    /// <summary>Gets the platform settings of an application.</summary>
    /// <param name="application">The application, or <see langword="null"/> when there is none yet.</param>
    /// <returns>The settings, or <see langword="null"/> when there are none.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static IPlatformSettings? GetPlatformSettings(Application? application) => application?.PlatformSettings;

    /// <summary>Stores the theme the settings report, and follows their changes in place of those watched before.</summary>
    /// <param name="settings">The settings, or <see langword="null"/> when there are none.</param>
    internal static void Update(IPlatformSettings? settings)
    {
        var watched = _state.Watched;
        if (!ReferenceEquals(watched, settings))
        {
            if (watched is not null)
            {
                watched.ColorValuesChanged -= ColorValuesHandler;
            }

            if (settings is not null)
            {
                settings.ColorValuesChanged += ColorValuesHandler;
            }
        }

        var theme = FromPlatformValues(settings?.GetColorValues());
        _state = new(theme, settings);
    }

    /// <summary>Stores the theme of a change the platform reports.</summary>
    /// <param name="sender">The platform settings.</param>
    /// <param name="values">The new values.</param>
    internal static void OnColorValuesChanged(object? sender, PlatformColorValues values)
    {
        var theme = FromPlatformValues(values);
        _state = _state with { CachedTheme = theme };
    }
}
