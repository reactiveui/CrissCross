// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Win32;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Hardware;
#else
using CrissCross.WPF.UI.Hardware;
#endif
using Window = System.Windows.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Interop;
#else
namespace CrissCross.WPF.UI.Interop;
#endif

/// <summary>A set of dangerous methods to modify the appearance.</summary>
public static class UnsafeNativeMethods
{
    /// <summary>Tries to set the <see cref="Window"/> corner preference.</summary>
    /// <param name="window">Selected window.</param>
    /// <param name="cornerPreference">Window corner preference.</param>
    /// <returns><see langword="true"/> if invocation of native Windows function succeeds.</returns>
    public static bool ApplyWindowCornerPreference(Window window, WindowCornerPreference cornerPreference) =>
        GetHandle(window, out var windowHandle)
        && ApplyWindowCornerPreference(windowHandle, cornerPreference);

    /// <summary>Tries to set the corner preference of the selected window.</summary>
    /// <param name="handle">Selected window handle.</param>
    /// <param name="cornerPreference">Window corner preference.</param>
    /// <returns><see langword="true"/> if invocation of native Windows function succeeds.</returns>
    public static bool ApplyWindowCornerPreference(IntPtr handle, WindowCornerPreference cornerPreference)
    {
        if (!User32.IsWindow(handle))
        {
            return false;
        }

        var attributeValue = (int)UnsafeReflection.Cast(cornerPreference);

        // TODO: Validate HRESULT
        _ = Dwmapi.DwmSetWindowAttribute(
            handle,
            Dwmapi.WindowAttribute.DWMWA_WINDOW_CORNER_PREFERENCE,
            ref attributeValue,
            sizeof(int));

        return true;
    }

    /// <summary>Tries to remove ImmersiveDarkMode effect from the <see cref="Window"/>.</summary>
    /// <param name="window">The window to which the effect is to be applied.</param>
    /// <returns><see langword="true"/> if invocation of native Windows function succeeds.</returns>
    public static bool RemoveWindowDarkMode(System.Windows.Window? window) =>
        GetHandle(window, out var windowHandle) && RemoveWindowDarkMode(windowHandle);

    /// <summary>Tries to remove ImmersiveDarkMode effect from the window handle.</summary>
    /// <param name="handle">Window handle.</param>
    /// <returns><see langword="true"/> if invocation of native Windows function succeeds.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool RemoveWindowDarkMode(IntPtr handle) => SetWindowDarkMode(handle, 0);

    /// <summary>Tries to apply ImmersiveDarkMode effect for the <see cref="Window"/>.</summary>
    /// <param name="window">The window to which the effect is to be applied.</param>
    /// <returns><see langword="true"/> if invocation of native Windows function succeeds.</returns>
    public static bool ApplyWindowDarkMode(Window? window) =>
        GetHandle(window, out var windowHandle) && ApplyWindowDarkMode(windowHandle);

    /// <summary>Tries to apply ImmersiveDarkMode effect for the window handle.</summary>
    /// <param name="handle">Window handle.</param>
    /// <returns><see langword="true"/> if invocation of native Windows function succeeds.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool ApplyWindowDarkMode(IntPtr handle) => SetWindowDarkMode(handle, 1);

    /// <summary>Tries to remove titlebar from selected <see cref="Window"/>.</summary>
    /// <param name="window">The window to which the effect is to be applied.</param>
    /// <returns><see langword="true"/> if invocation of native Windows function succeeds.</returns>
    public static bool RemoveWindowTitlebarContents(Window? window)
    {
        if (window is null)
        {
            return false;
        }

        if (window.IsLoaded)
        {
            return RemoveWindowTitlebarContents(new WindowInteropHelper(window).Handle);
        }

        window.Loaded += static (sender, _) => RemoveWindowTitlebarContents(new WindowInteropHelper((Window)sender!).Handle);

        return true;
    }

    /// <summary>Tries to remove titlebar from selected window handle.</summary>
    /// <param name="handle">Window handle.</param>
    /// <returns><see langword="true"/> if invocation of native Windows function succeeds.</returns>
    public static bool RemoveWindowTitlebarContents(IntPtr handle)
    {
        if (!User32.IsWindow(handle))
        {
            return false;
        }

        var windowStyleLong = User32.GetWindowLong(handle, User32.WindowLongIndex.GWL_STYLE);
        windowStyleLong &= ~(int)User32.WindowStyle.SYSMENU;

        var result = User32.SetWindowLongPtr(handle, (int)User32.WindowLongIndex.GWL_STYLE, new(windowStyleLong));

        // A style with the popup bit is negative as a 32 bit value, so only zero means failure.
        return result != IntPtr.Zero;
    }

    /// <summary>Tries to apply selected backdrop type for window handle.</summary>
    /// <param name="handle">Selected window handle.</param>
    /// <param name="backgroundType">Backdrop type.</param>
    /// <returns><see langword="true"/> if invocation of native Windows function succeeds.</returns>
    public static bool ApplyWindowBackdrop(IntPtr handle, WindowBackdropType backgroundType)
    {
        if (!User32.IsWindow(handle))
        {
            return false;
        }

        var backdropPvAttribute = (int)UnsafeReflection.Cast(backgroundType);

        if (backdropPvAttribute == (int)Dwmapi.SystemBackdrop.DWMSBT_NONE)
        {
            return false;
        }

        // TODO: Validate HRESULT
        _ = Dwmapi.DwmSetWindowAttribute(
            handle,
            Dwmapi.WindowAttribute.DWMWA_SYSTEMBACKDROP_TYPE,
            ref backdropPvAttribute,
            sizeof(int));

        return true;
    }

    /// <summary>Tries to determine whether the provided <see cref="Window"/> has applied legacy backdrop effect.</summary>
    /// <param name="handle">Window handle.</param>
    /// <param name="backdropType">Background backdrop type.</param>
    /// <returns><see langword="true"/> if the window has the backdrop.</returns>
    public static bool IsWindowHasBackdrop(IntPtr handle, WindowBackdropType backdropType)
    {
        if (!User32.IsWindow(handle))
        {
            return false;
        }

        var attributeValue = 0x0;

        _ = Dwmapi.DwmGetWindowAttribute(
            handle,
            Dwmapi.WindowAttribute.DWMWA_SYSTEMBACKDROP_TYPE,
            ref attributeValue,
            sizeof(int));

        return attributeValue == (int)UnsafeReflection.Cast(backdropType);
    }

    /// <summary>Tries to determine whether the provided <see cref="Window"/> has applied legacy Mica effect.</summary>
    /// <param name="window">Window to check.</param>
    /// <returns><see langword="true"/> if the window has the effect.</returns>
    public static bool IsWindowHasLegacyMica(Window? window) =>
        GetHandle(window, out var windowHandle) && IsWindowHasLegacyMica(windowHandle);

    /// <summary>Tries to determine whether the provided handle has applied legacy Mica effect.</summary>
    /// <param name="handle">Window handle.</param>
    /// <returns><see langword="true"/> if the window has the effect.</returns>
    public static bool IsWindowHasLegacyMica(IntPtr handle)
    {
        if (!User32.IsWindow(handle))
        {
            return false;
        }

        var attributeValue = 0x0;

        _ = Dwmapi.DwmGetWindowAttribute(
            handle,
            Dwmapi.WindowAttribute.DWMWA_MICA_EFFECT,
            ref attributeValue,
            sizeof(int));

        return attributeValue == 0x1;
    }

    /// <summary>Tries to apply legacy Mica effect for the selected <see cref="Window"/>.</summary>
    /// <param name="window">The window to which the effect is to be applied.</param>
    /// <returns><see langword="true"/> if invocation of native Windows function succeeds.</returns>
    public static bool ApplyWindowLegacyMicaEffect(Window? window) =>
        GetHandle(window, out var windowHandle) && ApplyWindowLegacyMicaEffect(windowHandle);

    /// <summary>Tries to apply legacy Mica effect for the selected <see cref="Window"/>.</summary>
    /// <param name="handle">Window handle.</param>
    /// <returns><see langword="true"/> if invocation of native Windows function succeeds.</returns>
    public static bool ApplyWindowLegacyMicaEffect(IntPtr handle)
    {
        if (!User32.IsWindow(handle))
        {
            return false;
        }

        var backdropPvAttribute = 0x1; // Enable

        // TODO: Validate HRESULT
        _ = Dwmapi.DwmSetWindowAttribute(
            handle,
            Dwmapi.WindowAttribute.DWMWA_MICA_EFFECT,
            ref backdropPvAttribute,
            sizeof(int));

        return true;
    }

    /// <summary>Tries to apply legacy Acrylic effect for the selected <see cref="Window"/>.</summary>
    /// <param name="window">The window to which the effect is to be applied.</param>
    /// <returns><see langword="true"/> if invocation of native Windows function succeeds.</returns>
    public static bool ApplyWindowLegacyAcrylicEffect(Window? window) =>
        GetHandle(window, out var windowHandle) && ApplyWindowLegacyAcrylicEffect(windowHandle);

    /// <summary>Tries to apply legacy Acrylic effect for the selected <see cref="Window"/>.</summary>
    /// <param name="handle">Window handle</param>
    /// <returns><see langword="true"/> if invocation of native Windows function succeeds.</returns>
    public static bool ApplyWindowLegacyAcrylicEffect(IntPtr handle)
    {
        if (!User32.IsWindow(handle))
        {
            return false;
        }

        var accentPolicy = new User32.AccentPolicy { State = User32.AccentState.ACCENT_ENABLE_ACRYLICBLURBEHIND, GradientColor = 0x990000 & 0xFFFFFF };

        // The policy is blittable, so Windows reads it in place for the length of the call.
        unsafe
        {
            var data = new User32.CompositionAttributeData(
                User32.CompositionAttribute.WCA_ACCENT_POLICY,
                (IntPtr)(&accentPolicy),
                sizeof(User32.AccentPolicy));

            _ = User32.SetWindowCompositionAttribute(handle, ref data);
        }

        return true;
    }

    /// <summary>Tries to get currently selected Window accent color.</summary>
    /// <returns>The accent color, or the Windows default when it cannot be read.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Color GetDwmColor() => ResolveAccentColor(ReadCompositionColor, ReadRegistryColor);

    /// <summary>Removes the standard non-client caption from the specified window.</summary>
    /// <param name="window">The window to update.</param>
    /// <returns><see langword="true"/> if the native window theme attribute was applied.</returns>
    public static bool RemoveWindowCaption(Window window) =>
        window is not null && RemoveWindowCaption(new WindowInteropHelper(window).Handle);

    /// <summary>Removes the standard non-client caption from the specified window handle.</summary>
    /// <param name="windowHandle">The window handle to update.</param>
    /// <returns><see langword="true"/> if the native window theme attribute was applied.</returns>
    public static bool RemoveWindowCaption(IntPtr windowHandle)
    {
        if (!User32.IsWindow(windowHandle))
        {
            return false;
        }

        var options = new UxTheme.ThemeAttributeOptions(UxTheme.NonClientAttributes.NODRAWCAPTION, UxTheme.NonClientAttributes.VALIDBITS);

        return UxTheme.TrySetNonClientAttributes(windowHandle, ref options);
    }

    /// <summary>Extends the client rendering area into the title bar for the specified window.</summary>
    /// <param name="window">The window to update.</param>
    /// <returns><see langword="true"/> if the native frame changes were applied.</returns>
    public static bool ExtendClientAreaIntoTitleBar(Window window) =>
        window is not null && ExtendClientAreaIntoTitleBar(new WindowInteropHelper(window).Handle);

    /// <summary>Extends the client rendering area into the title bar for the specified window handle.</summary>
    /// <param name="windowHandle">The window handle to update.</param>
    /// <returns><see langword="true"/> if the native frame changes were applied.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool ExtendClientAreaIntoTitleBar(IntPtr windowHandle) =>
        ExtendClientAreaIntoTitleBar(windowHandle, RemoveTitleBarElements);

    /// <summary>Checks if provided pointer represents existing window.</summary>
    /// <param name="windowHandle">The handle to check.</param>
    /// <returns><see langword="true"/> if the handle is a window.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsValidWindow(IntPtr windowHandle) => User32.IsWindow(windowHandle);

    /// <summary>Checks whether the DWM composition is enabled.</summary>
    /// <returns><see langword="true"/> if composition is enabled.</returns>
    public static bool IsCompositionEnabled()
    {
        _ = Dwmapi.DwmIsCompositionEnabled(out var isEnabled);

        return isEnabled == 0x1;
    }

    /// <summary>Gets the accent color from desktop composition, then the registry, then the Windows default.</summary>
    /// <param name="composition">Reads the colorization value from desktop composition.</param>
    /// <param name="registry">Reads the colorization value kept in the registry.</param>
    /// <returns>The accent color.</returns>
    internal static Color ResolveAccentColor(Func<uint> composition, Func<object?> registry)
    {
        try
        {
            return ToOpaqueColor(composition());
        }
        catch (Exception exception) when (exception is not OutOfMemoryException)
        {
            if (registry() is int colorizationColor)
            {
                return ToOpaqueColor((uint)colorizationColor);
            }
        }

        return GetDefaultWindowsAccentColor();
    }

    /// <summary>Gets the window attribute that turns the dark title bar on and off.</summary>
    /// <param name="build">The Windows build.</param>
    /// <returns>The attribute of that build.</returns>
    internal static Dwmapi.WindowAttribute DarkModeAttribute(int build) =>
        Win32.Utilities.HasSystemBackdrop(build)
            ? Dwmapi.WindowAttribute.DWMWA_USE_IMMERSIVE_DARK_MODE
            : Dwmapi.WindowAttribute.DMWA_USE_IMMERSIVE_DARK_MODE_OLD;

    /// <summary>Turns the dark title bar of a window on or off.</summary>
    /// <param name="handle">Window handle.</param>
    /// <param name="attributeValue">One to turn it on, zero to turn it off.</param>
    /// <returns><see langword="true"/> when the handle is a window.</returns>
    internal static bool SetWindowDarkMode(IntPtr handle, int attributeValue)
    {
        if (!User32.IsWindow(handle))
        {
            return false;
        }

        var attribute = DarkModeAttribute(Win32.Utilities.Build);

        // TODO: Validate HRESULT
        _ = Dwmapi.DwmSetWindowAttribute(handle, attribute, ref attributeValue, sizeof(int));

        return true;
    }

    /// <summary>Tries to set taskbar state for the selected window handle.</summary>
    /// <param name="window">Window handle.</param>
    /// <param name="taskbarFlag">Taskbar flag.</param>
    /// <returns><see langword="true"/> if the state was set.</returns>
    internal static bool SetTaskbarState(IntPtr window, ShObjIdl.ProgressFlag taskbarFlag) =>
        User32.IsWindow(window) && ShObjIdl.ShowProgressState(window, taskbarFlag);

    /// <summary>Tries to set taskbar value for the selected window handle.</summary>
    /// <param name="window">Window handle.</param>
    /// <param name="taskbarFlag">The taskbar flag.</param>
    /// <param name="current">Current value.</param>
    /// <param name="total">Total value to divide.</param>
    /// <returns><see langword="true"/> if the value was set.</returns>
    internal static bool SetTaskbarValue(IntPtr window, ShObjIdl.ProgressFlag taskbarFlag, int current, int total) =>
        User32.IsWindow(window) && ShObjIdl.ShowProgressValue(window, taskbarFlag, current, total);

    /// <summary>Extends the client area into the title bar, once the title bar elements have been removed.</summary>
    /// <param name="windowHandle">The window handle to update.</param>
    /// <param name="removeElements">Removes the caption, icon and system menu, and says whether the window took the change.</param>
    /// <returns><see langword="true"/> if the native frame changes were applied.</returns>
    internal static bool ExtendClientAreaIntoTitleBar(IntPtr windowHandle, Func<IntPtr, bool> removeElements)
    {
        // This is experimental. WinRT has ExtendContentIntoTitlebar, but it needs some digging.
        // #1 Remove titlebar elements
        if (!User32.IsWindow(windowHandle) || !removeElements(windowHandle))
        {
            return false;
        }

        var windowDpi = DpiHelper.GetWindowDpi(windowHandle);

        // #2 Extend glass frame
        var deviceGlassThickness = DpiHelper.LogicalThicknessToDevice(
            new(-1, -1, -1, -1),
            windowDpi.DpiScaleX,
            windowDpi.DpiScaleY);

        // Err on the side of pushing in glass an extra pixel.
        var margins = new UxTheme.Margins(
            (int)Math.Ceiling(deviceGlassThickness.Left),
            (int)Math.Ceiling(deviceGlassThickness.Right),
            (int)Math.Ceiling(deviceGlassThickness.Top),
            (int)Math.Ceiling(deviceGlassThickness.Bottom));

        // #3 Extend client area
        // A desktop without composition, as a service or a remote shell has, refuses the frame.
        if (!Dwmapi.TryDwmExtendFrameIntoClientArea(windowHandle, ref margins))
        {
            return false;
        }

        // #4 Clear rounding region
        User32.SetWindowRgn(windowHandle, IntPtr.Zero, User32.IsWindowVisible(windowHandle));

        return true;
    }

    /// <summary>Reads the colorization value kept in the registry.</summary>
    /// <returns>The value, or null.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static object? ReadRegistryColor() => Registry.GetValue(
        @"HKEY_CURRENT_USER\Software\Microsoft\Windows\DWM",
        "ColorizationColor",
        null);

    /// <summary>Tries to get the pointer to the window handle.</summary>
    /// <param name="window">The window, which can be absent.</param>
    /// <param name="windowHandle">Receives the handle, or zero.</param>
    /// <returns><see langword="true"/> if the handle is not <see cref="IntPtr.Zero"/>.</returns>
    private static bool GetHandle(Window? window, out IntPtr windowHandle)
    {
        if (window is null)
        {
            windowHandle = IntPtr.Zero;

            return false;
        }

        windowHandle = new WindowInteropHelper(window).Handle;

        return windowHandle != IntPtr.Zero;
    }

    /// <summary>Reads the colorization value from desktop composition.</summary>
    /// <returns>The value.</returns>
    private static uint ReadCompositionColor()
    {
        Dwmapi.DwmGetColorizationParameters(out var parameters);
        return parameters.Color;
    }

    /// <summary>Removes the caption, icon and system menu from a window.</summary>
    /// <param name="windowHandle">The window handle.</param>
    /// <returns><see langword="true"/> if the window took the change.</returns>
    private static bool RemoveTitleBarElements(IntPtr windowHandle)
    {
        var options = new UxTheme.ThemeAttributeOptions(
            UxTheme.NonClientAttributes.NODRAWCAPTION | UxTheme.NonClientAttributes.NODRAWICON | UxTheme.NonClientAttributes.NOSYSMENU,
            UxTheme.NonClientAttributes.VALIDBITS);

        return UxTheme.TrySetNonClientAttributes(windowHandle, ref options);
    }

    /// <summary>Makes an opaque color from a colorization value.</summary>
    /// <param name="value">The value, with red in the third byte.</param>
    /// <returns>The color.</returns>
    private static Color ToOpaqueColor(uint value)
    {
        var bytes = BitConverter.GetBytes(value);

        return Color.FromArgb(byte.MaxValue, bytes[2], bytes[1], bytes[0]);
    }

    /// <summary>Gets the default accent color of the Microsoft unattended-setup WindowColor documentation.</summary>
    /// <returns>The color.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Color GetDefaultWindowsAccentColor() => Color.FromArgb(0xff, 0x00, 0x78, 0xd7);
}
