// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Applies the chosen backdrop effect to the selected window.</summary>
public static partial class WindowBackdrop
{
    /// <summary>Checks whether the selected backdrop type is supported on current platform.</summary>
    /// <param name="backdropType">Type of the backdrop.</param>
    /// <returns>
    ///   <see langword="true" /> if the selected backdrop type is supported on current platform.
    /// </returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsSupported(WindowBackdropType backdropType) =>
        IsSupported(backdropType, Win32.Utilities.Build);

    /// <summary>Applies backdrop effect to the selected <see cref="System.Windows.Window" />.</summary>
    /// <param name="window">Selected window.</param>
    /// <param name="backdropType">Type of the backdrop.</param>
    /// <returns>
    ///   <see langword="true" /> if the operation was successfull, otherwise <see langword="false" />.
    /// </returns>
    public static bool ApplyBackdrop(System.Windows.Window? window, WindowBackdropType backdropType)
    {
        if (window is null)
        {
            return false;
        }

        if (window.IsLoaded)
        {
            return ApplyBackdrop(new WindowInteropHelper(window).Handle, backdropType);
        }

        window.Loaded += (sender, _) => ApplyBackdrop(new WindowInteropHelper((System.Windows.Window)sender).Handle, backdropType);

        return true;
    }

    /// <summary>Applies backdrop effect to the selected handle.</summary>
    /// <param name="windowHandle">Window handle.</param>
    /// <param name="backdropType">Type of the backdrop.</param>
    /// <returns>
    ///   <see langword="true" /> if the operation was successfull, otherwise <see langword="false" />.
    /// </returns>
    public static bool ApplyBackdrop(IntPtr windowHandle, WindowBackdropType backdropType) =>
        User32.IsWindow(windowHandle) && ApplyThemedBackdrop(windowHandle, backdropType, ApplicationThemeManager.GetAppTheme());

    /// <summary>Tries to remove backdrop effects if they have been applied to the <see cref="Window" />.</summary>
    /// <param name="window">The window from which the effect should be removed.</param>
    /// <returns>A bool.</returns>
    public static bool RemoveBackdrop(System.Windows.Window? window)
    {
        if (window is null)
        {
            return false;
        }

        var windowHandle = new WindowInteropHelper(window).Handle;

        return RemoveBackdrop(windowHandle);
    }

    /// <summary>Tries to remove all effects if they have been applied to the window handle.</summary>
    /// <param name="windowHandle">Pointer to the window handle.</param>
    /// <returns>A bool.</returns>
    public static bool RemoveBackdrop(IntPtr windowHandle)
    {
        _ = RestoreContentBackground(windowHandle);

        if (!User32.IsWindow(windowHandle))
        {
            return false;
        }

        var attributePointer = 0; // Disable
        var backdropPvAttribute = (int)Dwmapi.SystemBackdrop.DWMSBT_NONE;

        _ = Dwmapi.DwmSetWindowAttribute(
            windowHandle,
            Dwmapi.WindowAttribute.DWMWA_MICA_EFFECT,
            ref attributePointer,
            sizeof(int));

        _ = Dwmapi.DwmSetWindowAttribute(
            windowHandle,
            Dwmapi.WindowAttribute.DWMWA_SYSTEMBACKDROP_TYPE,
            ref backdropPvAttribute,
            sizeof(int));

        return true;
    }

    /// <summary>Tries to remove background from <see cref="Window"/> and it's composition area.</summary>
    /// <param name="window">Window to manipulate.</param>
    /// <returns><see langword="true"/> if operation was successful.</returns>
    public static bool RemoveBackground(System.Windows.Window? window)
    {
        if (window is null)
        {
            return false;
        }

        // Remove background from visual root
        window.SetCurrentValue(System.Windows.Controls.Control.BackgroundProperty, Brushes.Transparent);

        var windowHandle = new WindowInteropHelper(window).Handle;

        if (windowHandle == IntPtr.Zero)
        {
            return false;
        }

        // Remove background from client area
        HwndSource.FromHwnd(windowHandle)!.CompositionTarget!.BackgroundColor = Colors.Transparent;

        return true;
    }

    /// <summary>Removes the titlebar background.</summary>
    /// <param name="window">The window.</param>
    /// <returns>A bool.</returns>
    public static bool RemoveTitlebarBackground(System.Windows.Window? window)
    {
        if (window is null)
        {
            return false;
        }

        var windowHandle = new WindowInteropHelper(window).Handle;

        if (windowHandle == IntPtr.Zero)
        {
            return false;
        }

        // NOTE: https://learn.microsoft.com/en-us/windows/win32/api/dwmapi/ne-dwmapi-dwmwindowattribute
        // Specifying DWMWA_COLOR_DEFAULT (value 0xFFFFFFFF) for the color will reset the window back to using the
        // system's default behavior for the caption color.
        var titlebarPvAttribute = 0xFFFFFFFEU;

        _ = Dwmapi.DwmSetWindowAttribute(
            windowHandle,
            Dwmapi.WindowAttribute.DWMWA_CAPTION_COLOR,
            ref titlebarPvAttribute,
            sizeof(uint));

        return true;
    }

    /// <summary>Matches a window to the application theme, removes its caption and applies the backdrop.</summary>
    /// <param name="windowHandle">The window handle.</param>
    /// <param name="backdropType">The backdrop.</param>
    /// <param name="theme">The theme of the application.</param>
    /// <returns>True when Windows took the backdrop.</returns>
    internal static bool ApplyThemedBackdrop(IntPtr windowHandle, WindowBackdropType backdropType, ApplicationTheme theme)
    {
        if (theme == ApplicationTheme.Dark)
        {
            _ = UnsafeNativeMethods.ApplyWindowDarkMode(windowHandle);
        }
        else
        {
            _ = UnsafeNativeMethods.RemoveWindowDarkMode(windowHandle);
        }

        _ = UnsafeNativeMethods.RemoveWindowCaption(windowHandle);
        return ApplyBackdropForBuild(windowHandle, backdropType, Win32.Utilities.Build);
    }

    /// <summary>Applies a backdrop the way the Windows build supports it.</summary>
    /// <param name="windowHandle">The window handle.</param>
    /// <param name="backdropType">The backdrop.</param>
    /// <param name="build">The Windows build.</param>
    /// <returns>True when Windows took the backdrop.</returns>
    internal static bool ApplyBackdropForBuild(IntPtr windowHandle, WindowBackdropType backdropType, int build) =>
        Win32.Utilities.HasSystemBackdrop(build)
            ? ApplyWindows11Backdrop(windowHandle, backdropType)
            : backdropType != WindowBackdropType.None && ApplyLegacyMicaBackdrop(windowHandle);

    /// <summary>Applies a backdrop to a native window and clears the window background only if that worked.</summary>
    /// <param name="window">The window.</param>
    /// <param name="windowHandle">The window handle.</param>
    /// <param name="backdropType">The backdrop to show.</param>
    /// <returns>True if the backdrop was applied. Otherwise the window keeps its background.</returns>
    internal static bool TryShowBackdrop(System.Windows.Window window, IntPtr windowHandle, WindowBackdropType backdropType)
    {
        if (!ApplyBackdrop(windowHandle, backdropType))
        {
            return false;
        }

        _ = RemoveBackground(window);
        return true;
    }

    /// <summary>Shows a backdrop now if the native window exists, and otherwise when the window loads.</summary>
    /// <param name="window">The window.</param>
    /// <param name="backdropType">The backdrop to show.</param>
    internal static void ShowBackdropWhenReady(System.Windows.Window window, WindowBackdropType backdropType)
    {
        var windowHandle = new WindowInteropHelper(window).Handle;
        if (windowHandle != IntPtr.Zero)
        {
            _ = TryShowBackdrop(window, windowHandle, backdropType);
            return;
        }

        window.Loaded += (_, _) => _ = TryShowBackdrop(window, new WindowInteropHelper(window).Handle, backdropType);
    }

    /// <summary>Applies a Windows 11 backdrop effect to the selected handle.</summary>
    /// <param name="windowHandle">The window handle.</param>
    /// <param name="backdropType">The system effect to apply. An unsupported choice disables the backdrop.</param>
    /// <returns>True if Windows accepts the selected backdrop attribute. Otherwise, false.</returns>
    private static bool ApplyWindows11Backdrop(IntPtr windowHandle, WindowBackdropType backdropType) =>
        backdropType switch
        {
            WindowBackdropType.Auto => ApplyDwmwWindowAttrubute(windowHandle, Dwmapi.SystemBackdrop.DWMSBT_AUTO),
            WindowBackdropType.Mica => ApplyDwmwWindowAttrubute(windowHandle, Dwmapi.SystemBackdrop.DWMSBT_MAINWINDOW),
            WindowBackdropType.Acrylic => ApplyDwmwWindowAttrubute(windowHandle, Dwmapi.SystemBackdrop.DWMSBT_TRANSIENTWINDOW),
            WindowBackdropType.Tabbed => ApplyDwmwWindowAttrubute(windowHandle, Dwmapi.SystemBackdrop.DWMSBT_TABBEDWINDOW),
            _ => ApplyDwmwWindowAttrubute(windowHandle, Dwmapi.SystemBackdrop.DWMSBT_NONE),
        };

    /// <summary>Asks the Desktop Window Manager to apply a system backdrop to a valid window.</summary>
    /// <param name="windowHandle">The window handle.</param>
    /// <param name="dwmSbt">The Windows constant for the requested backdrop.</param>
    /// <returns>True if the window exists and Windows accepts the attribute. Otherwise, false.</returns>
    private static bool ApplyDwmwWindowAttrubute(IntPtr windowHandle, Dwmapi.SystemBackdrop dwmSbt)
    {
        if (!User32.IsWindow(windowHandle))
        {
            return false;
        }

        var backdropPvAttribute = (int)dwmSbt;

        var dwmApiResult = Dwmapi.DwmSetWindowAttribute(
            windowHandle,
            Dwmapi.WindowAttribute.DWMWA_SYSTEMBACKDROP_TYPE,
            ref backdropPvAttribute,
            sizeof(int));

        return dwmApiResult == HRESULT.S_OK;
    }

    /// <summary>Enables Mica using the legacy window attribute.</summary>
    /// <param name="windowHandle">The window handle.</param>
    /// <returns>True if Windows accepts the attribute. Otherwise, false.</returns>
    private static bool ApplyLegacyMicaBackdrop(IntPtr windowHandle)
    {
        var backdropPvAttribute = 1; // Enable

        // TODO: Validate HRESULT
        var dwmApiResult = Dwmapi.DwmSetWindowAttribute(
            windowHandle,
            Dwmapi.WindowAttribute.DWMWA_MICA_EFFECT,
            ref backdropPvAttribute,
            sizeof(int));

        return dwmApiResult == HRESULT.S_OK;
    }

    /// <summary>Restores an opaque window background after removing a backdrop.</summary>
    /// <param name="windowHandle">The window handle.</param>
    /// <returns>True if the handle identifies an existing window. Otherwise, false.</returns>
    private static bool RestoreContentBackground(IntPtr windowHandle)
    {
        if (!User32.IsWindow(windowHandle))
        {
            return false;
        }

        var windowSource = HwndSource.FromHwnd(windowHandle);

        // Restore client area background
        if (windowSource?.CompositionTarget is { } target)
        {
            target.BackgroundColor = SystemColors.WindowColor;
        }

        if (windowSource?.RootVisual is not System.Windows.Window window)
        {
            return true;
        }

        var backgroundBrush = window.Resources["ApplicationBackgroundBrush"];

        // Manual fallback
        if (backgroundBrush is not SolidColorBrush)
        {
            backgroundBrush = GetFallbackBackgroundBrush();
        }

        window.Background = (SolidColorBrush)backgroundBrush;

        return true;
    }

    /// <summary>Selects a solid background color for the current application theme.</summary>
    /// <returns>A new brush for the active light, dark, or system high-contrast theme.</returns>
    private static SolidColorBrush GetFallbackBackgroundBrush()
    {
        var argb = BitConverter.GetBytes(ThemeRules.FallbackBackground(
            ApplicationThemeManager.GetAppTheme(),
            ApplicationThemeManager.GetSystemTheme()));

        // The bytes come lowest first: blue, green, red.
        return new(Color.FromArgb(byte.MaxValue, argb[1 + 1], argb[1], argb[0]));
    }
}
