// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Window = System.Windows.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Appearance;
#else
namespace CrissCross.WPF.UI.Appearance;
#endif

/// <summary>Facilitates the management of the window background.</summary>
/// <example>
/// <code lang="csharp">
/// WindowBackgroundManager.UpdateBackground(
///     observedWindow.RootVisual,
///     currentApplicationTheme,
///     observedWindow.Backdrop,
///     observedWindow.ForceBackgroundReplace
/// );
/// </code>
/// </example>
public static class WindowBackgroundManager
{
    /// <summary>The handler that darkens a window each time it loads.</summary>
    private static readonly RoutedEventHandler ApplyDarkModeHandler = ApplyDarkModeOnLoaded;

    /// <summary>The handler that lightens a window each time it loads.</summary>
    private static readonly RoutedEventHandler RemoveDarkModeHandler = RemoveDarkModeOnLoaded;

    /// <summary>Tries to apply dark theme to <see cref="Window" />.</summary>
    /// <param name="window">The window.</param>
    public static void ApplyDarkThemeToWindow(Window? window)
    {
        if (window is null)
        {
            return;
        }

        if (window.IsLoaded)
        {
            _ = UnsafeNativeMethods.ApplyWindowDarkMode(window);
        }

        // Only the last choice runs when the window loads again, and each choice is attached once.
        window.Loaded -= RemoveDarkModeHandler;
        window.Loaded -= ApplyDarkModeHandler;
        window.Loaded += ApplyDarkModeHandler;
    }

    /// <summary>Tries to remove dark theme from <see cref="Window" />.</summary>
    /// <param name="window">The window.</param>
    public static void RemoveDarkThemeFromWindow(Window? window)
    {
        if (window is null)
        {
            return;
        }

        if (window.IsLoaded)
        {
            _ = UnsafeNativeMethods.RemoveWindowDarkMode(window);
        }

        window.Loaded -= ApplyDarkModeHandler;
        window.Loaded -= RemoveDarkModeHandler;
        window.Loaded += RemoveDarkModeHandler;
    }

    /// <summary>Forces change to application background.</summary>
    /// <param name="window">The window.</param>
    /// <param name="applicationTheme">The application theme.</param>
    /// <param name="backdrop">The backdrop.</param>
    public static void UpdateBackground(Window? window, ApplicationTheme applicationTheme, WindowBackdropType backdrop)
    {
        if (window is null)
        {
            return;
        }

        _ = WindowBackdrop.RemoveBackdrop(window);

        if (applicationTheme == ApplicationTheme.HighContrast)
        {
            backdrop = WindowBackdropType.None;
        }

        // This was required to update the background when moving from a HC theme to light/dark theme. However, this
        // breaks theme proper light/dark theme changing on Windows 10.
        // But window backdrop effects are not applied when it has an opaque (or any) background on W11 (so removing
        // this breaks backdrop effects when switching themes), however, for legacy MICA it may not be required
        // using existing variable, though the OS build which (officially) supports setting DWM_SYSTEMBACKDROP_TYPE
        // attribute is build 22621
        // source: https://learn.microsoft.com/en-us/windows/win32/api/dwmapi/ne-dwmapi-dwm_systembackdrop_type
        ShowThemeBackdrop(window, backdrop, Win32.Utilities.Build);

        if (applicationTheme is ApplicationTheme.Dark)
        {
            ApplyDarkThemeToWindow(window);
        }
        else
        {
            RemoveDarkThemeFromWindow(window);
        }

        _ = WindowBackdrop.RemoveTitlebarBackground(window);
        foreach (var subWindow in window.OwnedWindows)
        {
            if (subWindow is not Window windowSubWindow)
            {
                continue;
            }

            _ = WindowBackdrop.ApplyBackdrop(windowSubWindow, backdrop);

            if (applicationTheme is ApplicationTheme.Dark)
            {
                ApplyDarkThemeToWindow(windowSubWindow);
            }
            else
            {
                RemoveDarkThemeFromWindow(windowSubWindow);
            }

            _ = WindowBackdrop.RemoveTitlebarBackground(windowSubWindow);
        }
    }

    /// <summary>Gives a window its backdrop in the way the Windows build needs after a theme change.</summary>
    /// <param name="window">The window.</param>
    /// <param name="backdrop">The backdrop.</param>
    /// <param name="build">The Windows build number.</param>
    internal static void ShowThemeBackdrop(Window window, WindowBackdropType backdrop, int build)
    {
        if (WindowBackdrop.ClearsBackgroundOnThemeUpdate(backdrop, build))
        {
            WindowBackdrop.ShowBackdropWhenReady(window, backdrop);
        }
        else
        {
            _ = WindowBackdrop.ApplyBackdrop(window, backdrop);
        }
    }

    /// <summary>Gives a window the dark title bar once it is loaded.</summary>
    /// <param name="sender">The window.</param>
    /// <param name="e">The loaded data.</param>
    private static void ApplyDarkModeOnLoaded(object sender, RoutedEventArgs e) =>
        _ = UnsafeNativeMethods.ApplyWindowDarkMode(sender as Window);

    /// <summary>Gives a window the light title bar once it is loaded.</summary>
    /// <param name="sender">The window.</param>
    /// <param name="e">The loaded data.</param>
    private static void RemoveDarkModeOnLoaded(object sender, RoutedEventArgs e) =>
        _ = UnsafeNativeMethods.RemoveWindowDarkMode(sender as Window);
}
