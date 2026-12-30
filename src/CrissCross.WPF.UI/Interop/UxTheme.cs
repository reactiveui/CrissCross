// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.InteropServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Interop;
#else
namespace CrissCross.WPF.UI.Interop;
#endif

/// <summary>Window theme calls and the structures they use.</summary>
internal static partial class UxTheme
{
    /// <summary>The kinds of visual style attribute of a window.</summary>
    internal enum ThemeAttributeType : uint
    {
        /// <summary>The non-client area attributes.</summary>
        WTA_NONCLIENT = 1,
    }

    /// <summary>Flags that control how Windows draws the caption and system menu.</summary>
    [Flags]
    internal enum NonClientAttributes : uint
    {
        /// <summary>No attribute.</summary>
        None = 0,

        /// <summary>Prevents the window caption from being drawn.</summary>
        NODRAWCAPTION = 1 << 0,

        /// <summary>Prevents the system icon from being drawn.</summary>
        NODRAWICON = 1 << 1,

        /// <summary>Prevents the system icon menu from appearing.</summary>
        NOSYSMENU = 1 << 2,

        /// <summary>Prevents mirroring of the question mark, even in right-to-left layout.</summary>
        NOMIRRORHELP = 1 << 3,

        /// <summary>A mask that contains all the valid bits.</summary>
        VALIDBITS = NODRAWCAPTION | NODRAWICON | NOMIRRORHELP | NOSYSMENU,
    }

    /// <summary>Sets non-client attributes on a window, if Windows allows it.</summary>
    /// <param name="window">The window to update.</param>
    /// <param name="options">The flags to change.</param>
    /// <returns><see langword="true"/> if the attributes were set.</returns>
    internal static bool TrySetNonClientAttributes(IntPtr window, ref ThemeAttributeOptions options) =>
        SetWindowThemeAttributeNative(window, ThemeAttributeType.WTA_NONCLIENT, ref options, (uint)Marshal.SizeOf<ThemeAttributeOptions>()) >= 0;

    /// <summary>Calls SetWindowThemeAttribute.</summary>
    /// <param name="window">The window to update.</param>
    /// <param name="attributeType">The kind of attribute to set.</param>
    /// <param name="options">The flags to change.</param>
    /// <param name="size">The size of the options structure in bytes.</param>
    /// <returns>An HRESULT.</returns>
    [LibraryImport(Libraries.UxTheme, EntryPoint = "SetWindowThemeAttribute")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static partial int SetWindowThemeAttributeNative(IntPtr window, ThemeAttributeType attributeType, ref ThemeAttributeOptions options, uint size);

    /// <summary>The widths of the frame borders of a window.</summary>
    /// <param name="LeftWidth">The width of the left border.</param>
    /// <param name="RightWidth">The width of the right border.</param>
    /// <param name="TopHeight">The height of the top border.</param>
    /// <param name="BottomHeight">The height of the bottom border.</param>
    [StructLayout(LayoutKind.Sequential)]
    internal readonly record struct Margins(int LeftWidth, int RightWidth, int TopHeight, int BottomHeight);

    /// <summary>The visual style attributes to change on a window.</summary>
    /// <param name="Flags">The attributes to set or clear.</param>
    /// <param name="Mask">The attributes that <paramref name="Flags"/> applies to.</param>
    [StructLayout(LayoutKind.Sequential)]
    internal readonly record struct ThemeAttributeOptions(NonClientAttributes Flags, NonClientAttributes Mask);
}
