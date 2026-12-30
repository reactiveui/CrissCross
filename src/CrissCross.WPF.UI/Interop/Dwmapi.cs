// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Interop;
#else
namespace CrissCross.WPF.UI.Interop;
#endif

/// <summary>Calls the Windows Desktop Window Manager to read and change composition settings.</summary>
internal static partial class Dwmapi
{
    /// <summary>The corner rounding that a window asks for.</summary>
    internal enum CornerPreference
    {
        /// <summary>Windows decides.</summary>
        DEFAULT = 0,

        /// <summary>Square corners.</summary>
        DONOTROUND = 1,

        /// <summary>Round corners.</summary>
        ROUND = 2,

        /// <summary>Round corners with a small radius.</summary>
        ROUNDSMALL = 3,
    }

    /// <summary>The material Windows draws behind a window.</summary>
    internal enum SystemBackdrop : uint
    {
        /// <summary>Windows decides.</summary>
        DWMSBT_AUTO = 0,

        /// <summary>No material.</summary>
        DWMSBT_NONE = 1,

        /// <summary>The Mica material of a main window.</summary>
        DWMSBT_MAINWINDOW = 2,

        /// <summary>The acrylic material of a transient window.</summary>
        DWMSBT_TRANSIENTWINDOW = 3,

        /// <summary>The Mica material of a tabbed window.</summary>
        DWMSBT_TABBEDWINDOW = 4,
    }

    /// <summary>The window attributes that the Desktop Window Manager reads or sets.</summary>
    internal enum WindowAttribute
    {
        /// <summary>The immersive dark mode attribute of early Windows builds. Windows does not document this value.</summary>
        DMWA_USE_IMMERSIVE_DARK_MODE_OLD = 19,

        /// <summary>Whether the frame follows the dark color mode.</summary>
        DWMWA_USE_IMMERSIVE_DARK_MODE = 20,

        /// <summary>The corner rounding.</summary>
        DWMWA_WINDOW_CORNER_PREFERENCE = 33,

        /// <summary>The color of the caption.</summary>
        DWMWA_CAPTION_COLOR = 35,

        /// <summary>The system backdrop material.</summary>
        DWMWA_SYSTEMBACKDROP_TYPE = 38,

        /// <summary>The Mica effect of early Windows 11 builds. Windows does not document this value.</summary>
        DWMWA_MICA_EFFECT = 1029,
    }

    /// <summary>Gets whether desktop composition is enabled.</summary>
    /// <param name="enabled">Receives a nonzero value when composition is enabled.</param>
    /// <returns>An HRESULT.</returns>
    [LibraryImport(Libraries.Dwmapi, EntryPoint = "DwmIsCompositionEnabled")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    internal static partial int DwmIsCompositionEnabled(out int enabled);

    /// <summary>Extends the window frame into the client area.</summary>
    /// <param name="window">The window to update.</param>
    /// <param name="margins">The margins to extend by.</param>
    /// <exception cref="COMException">Windows reports that the call failed.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void DwmExtendFrameIntoClientArea(IntPtr window, ref UxTheme.Margins margins) =>
        Marshal.ThrowExceptionForHR(DwmExtendFrameIntoClientAreaNative(window, ref margins));

    /// <summary>Extends the window frame into the client area, unless Windows refuses.</summary>
    /// <param name="window">The window to update.</param>
    /// <param name="margins">The margins to extend by.</param>
    /// <returns>Whether the frame was extended.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool TryDwmExtendFrameIntoClientArea(IntPtr window, ref UxTheme.Margins margins) =>
        DwmExtendFrameIntoClientAreaNative(window, ref margins) >= 0;

    /// <summary>Sets a signed window attribute.</summary>
    /// <param name="window">The window to update.</param>
    /// <param name="attribute">The attribute to set.</param>
    /// <param name="value">The value to set.</param>
    /// <param name="size">The size of the value in bytes.</param>
    /// <returns>An HRESULT. A wrong size gives <see cref="HRESULT.E_INVALIDARG"/> without a call.</returns>
    internal static int DwmSetWindowAttribute(IntPtr window, WindowAttribute attribute, ref int value, int size) =>
        size == sizeof(int)
            ? DwmSetWindowAttributeNative(window, attribute, ref value, size)
            : HRESULT.E_INVALIDARG;

    /// <summary>Sets an unsigned window attribute.</summary>
    /// <param name="window">The window to update.</param>
    /// <param name="attribute">The attribute to set.</param>
    /// <param name="value">The value to set.</param>
    /// <param name="size">The size of the value in bytes.</param>
    /// <returns>An HRESULT. A wrong size gives <see cref="HRESULT.E_INVALIDARG"/> without a call.</returns>
    internal static int DwmSetWindowAttribute(IntPtr window, WindowAttribute attribute, ref uint value, int size) =>
        size == sizeof(uint)
            ? DwmSetWindowAttributeNative(window, attribute, ref value, size)
            : HRESULT.E_INVALIDARG;

    /// <summary>Reads a window attribute into a signed integer.</summary>
    /// <param name="window">The window to query.</param>
    /// <param name="attribute">The attribute to read.</param>
    /// <param name="value">Receives the value.</param>
    /// <param name="size">The size of the buffer in bytes.</param>
    /// <returns>An HRESULT. A wrong size gives <see cref="HRESULT.E_INVALIDARG"/> without a call.</returns>
    internal static int DwmGetWindowAttribute(IntPtr window, WindowAttribute attribute, ref int value, int size) =>
        size == sizeof(int)
            ? DwmGetWindowAttributeNative(window, attribute, ref value, size)
            : HRESULT.E_INVALIDARG;

    /// <summary>Reads the current colorization settings through an entry point that Windows does not document.</summary>
    /// <param name="parameters">Receives the settings.</param>
    /// <exception cref="COMException">Windows reports that the call failed.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void DwmGetColorizationParameters(out ColorizationParameters parameters) =>
        Marshal.ThrowExceptionForHR(DwmGetColorizationParametersNative(out parameters));

    /// <summary>Calls DwmExtendFrameIntoClientArea.</summary>
    /// <param name="window">The window to update.</param>
    /// <param name="margins">The margins to extend by.</param>
    /// <returns>An HRESULT.</returns>
    [LibraryImport(Libraries.Dwmapi, EntryPoint = "DwmExtendFrameIntoClientArea")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static partial int DwmExtendFrameIntoClientAreaNative(IntPtr window, ref UxTheme.Margins margins);

    /// <summary>Calls DwmSetWindowAttribute with a signed value.</summary>
    /// <param name="window">The window to update.</param>
    /// <param name="attribute">The attribute to set.</param>
    /// <param name="value">The value to set.</param>
    /// <param name="size">The size of the value in bytes.</param>
    /// <returns>An HRESULT.</returns>
    [LibraryImport(Libraries.Dwmapi, EntryPoint = "DwmSetWindowAttribute")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static partial int DwmSetWindowAttributeNative(IntPtr window, WindowAttribute attribute, ref int value, int size);

    /// <summary>Calls DwmSetWindowAttribute with an unsigned value.</summary>
    /// <param name="window">The window to update.</param>
    /// <param name="attribute">The attribute to set.</param>
    /// <param name="value">The value to set.</param>
    /// <param name="size">The size of the value in bytes.</param>
    /// <returns>An HRESULT.</returns>
    [LibraryImport(Libraries.Dwmapi, EntryPoint = "DwmSetWindowAttribute")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static partial int DwmSetWindowAttributeNative(IntPtr window, WindowAttribute attribute, ref uint value, int size);

    /// <summary>Calls DwmGetWindowAttribute.</summary>
    /// <param name="window">The window to query.</param>
    /// <param name="attribute">The attribute to read.</param>
    /// <param name="value">Receives the value.</param>
    /// <param name="size">The size of the buffer in bytes.</param>
    /// <returns>An HRESULT.</returns>
    [LibraryImport(Libraries.Dwmapi, EntryPoint = "DwmGetWindowAttribute")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static partial int DwmGetWindowAttributeNative(IntPtr window, WindowAttribute attribute, ref int value, int size);

    /// <summary>Calls the colorization entry point, which is exported by ordinal only.</summary>
    /// <param name="parameters">Receives the settings.</param>
    /// <returns>An HRESULT.</returns>
    [LibraryImport(Libraries.Dwmapi, EntryPoint = "#127")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static partial int DwmGetColorizationParametersNative(out ColorizationParameters parameters);

    /// <summary>The current color accent settings. Windows does not document this structure.</summary>
    [StructLayout(LayoutKind.Sequential)]
    internal readonly record struct ColorizationParameters
    {
        /// <summary>Gets a value indicating whether the compositor uses an opaque blend.</summary>
        internal bool IsOpaqueBlend
        {
            get => OpaqueValue != 0;
            init => OpaqueValue = value ? 1 : 0;
        }

        /// <summary>Gets the primary colorization color.</summary>
        internal uint Color { get; init; }

        /// <summary>Gets the afterglow color.</summary>
        internal uint AfterGlow { get; init; }

        /// <summary>Gets the balance of the primary colorization color.</summary>
        internal uint Intensity { get; init; }

        /// <summary>Gets the balance of the afterglow color.</summary>
        internal uint AfterGlowBalance { get; init; }

        /// <summary>Gets the blur balance.</summary>
        internal uint BlurBalance { get; init; }

        /// <summary>Gets the intensity of glass reflections.</summary>
        internal uint GlassReflectionIntensity { get; init; }

        /// <summary>Gets the native four byte BOOL behind <see cref="IsOpaqueBlend"/>.</summary>
        private int OpaqueValue { get; init; }
    }
}
