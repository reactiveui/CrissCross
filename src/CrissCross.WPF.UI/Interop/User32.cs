// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Interop;
#else
namespace CrissCross.WPF.UI.Interop;
#endif

/// <summary>The <c>user32.dll</c> calls, with the values and structures they use.</summary>
internal static partial class User32
{
    /// <summary>Asks MonitorFromWindow for the nearest monitor when the window touches none.</summary>
    internal const int MONITOR_DEFAULTTONEAREST = 0x00000002;

    /// <summary>The <c>winerror.h</c> code for a call that failed without a more exact reason.</summary>
    private const int ErrorGenFailure = 31;

    /// <summary>The <c>winerror.h</c> code for a handle that does not identify a window.</summary>
    private const int ErrorInvalidWindowHandle = 1400;

    /// <summary>The parts of a window that a WM_NCHITTEST answer names.</summary>
    internal enum HitTest
    {
        /// <summary>The screen background or a line between windows.</summary>
        HTNOWHERE = 0,

        /// <summary>A title bar.</summary>
        HTCAPTION = 2,

        /// <summary>A window menu.</summary>
        HTSYSMENU = 3,

        /// <summary>A minimize button.</summary>
        HTMINBUTTON = 8,

        /// <summary>A maximize button.</summary>
        HTMAXBUTTON = 9,

        /// <summary>A close button.</summary>
        HTCLOSE = 20,

        /// <summary>A help button.</summary>
        HTHELP = 21,
    }

    /// <summary>The window attributes that the window long calls read and write.</summary>
    internal enum WindowLongIndex
    {
        /// <summary>The window style.</summary>
        GWL_STYLE = -16,
    }

    /// <summary>The window composition attributes. Windows does not document these values.</summary>
    internal enum CompositionAttribute
    {
        /// <summary>The accent policy of a window. Windows does not document this value.</summary>
        WCA_ACCENT_POLICY = 19,
    }

    /// <summary>The window accent states. Windows does not document these values.</summary>
    internal enum AccentState
    {
        /// <summary>Blurs what is behind the window with the acrylic material. Windows does not document this value.</summary>
        ACCENT_ENABLE_ACRYLICBLURBEHIND = 4,
    }

    /// <summary>The window messages that the controls handle.</summary>
    internal enum WindowMessage
    {
        /// <summary>A system setting changed.</summary>
        WININICHANGE = 0x001A,

        /// <summary>The position, size or order of a window changed.</summary>
        WINDOWPOSCHANGED = 0x0047,

        /// <summary>Asks which part of a window is under a point.</summary>
        NCHITTEST = 0x0084,

        /// <summary>The non-client area became active or inactive.</summary>
        NCACTIVATE = 0x0086,

        /// <summary>The left button was pressed in the non-client area.</summary>
        NCLBUTTONDOWN = 0x00A1,

        /// <summary>The left button was released in the non-client area.</summary>
        NCLBUTTONUP = 0x00A2,

        /// <summary>The pointer left the non-client area.</summary>
        NCMOUSELEAVE = 0x02A2,
    }

    /// <summary>The window styles.</summary>
    internal enum WindowStyle
    {
        /// <summary>The window has a system menu.</summary>
        SYSMENU = 0x00080000,
    }

    /// <summary>The system metrics that GetSystemMetrics reads.</summary>
    internal enum SystemMetric
    {
        /// <summary>The border padding of a captioned window.</summary>
        CXPADDEDBORDER = 92,
    }

    /// <summary>Gets the display monitor that has the largest area of intersection with a window.</summary>
    /// <param name="window">The window to locate.</param>
    /// <param name="flags">What to return when the window does not intersect any monitor.</param>
    /// <returns>The monitor handle, or zero.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static IntPtr MonitorFromWindow(IntPtr window, uint flags) => NativeMethods.MonitorFromWindowNative(window, flags);

    /// <summary>Gets the bounds, work area and flags of a display monitor.</summary>
    /// <param name="monitor">The monitor to query.</param>
    /// <param name="info">Receives the information. Create it with its constructor, which sets the size.</param>
    /// <returns><see langword="true"/> if the query succeeds. A wrong size gives <see langword="false"/> without a call.</returns>
    internal static bool GetMonitorInfo(IntPtr monitor, ref NativeMonitorInfo info) =>
        info.Size == Marshal.SizeOf<NativeMonitorInfo>() && NativeMethods.GetMonitorInfoNative(monitor, ref info);

    /// <summary>Gets a system metric or configuration setting, in pixels for dimensions.</summary>
    /// <param name="index">The metric to query.</param>
    /// <returns>The value, or zero on failure.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int GetSystemMetrics(SystemMetric index) => NativeMethods.GetSystemMetricsNative(index);

    /// <summary>Determines whether a handle identifies an existing window.</summary>
    /// <param name="window">The handle to test.</param>
    /// <returns><see langword="true"/> if the window exists.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool IsWindow(IntPtr window) => NativeMethods.IsWindowNative(window);

    /// <summary>Determines whether a window and all of its parents have the visible style.</summary>
    /// <param name="window">The window to test.</param>
    /// <returns><see langword="true"/> if the window is visible.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool IsWindowVisible(IntPtr window) => NativeMethods.IsWindowVisibleNative(window);

    /// <summary>Gets the dots per inch of a window.</summary>
    /// <param name="window">The window to query.</param>
    /// <returns>The DPI, or zero for an invalid window.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static uint GetDpiForWindow(IntPtr window) => NativeMethods.GetDpiForWindowNative(window);

    /// <summary>Gets a 32-bit window attribute.</summary>
    /// <param name="window">The window to query.</param>
    /// <param name="index">The attribute to read.</param>
    /// <returns>The value, or zero on failure.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int GetWindowLong(IntPtr window, WindowLongIndex index) => NativeMethods.GetWindowLongNative(window, index);

    /// <summary>
    /// Sets a pointer-sized window attribute. A 32-bit process has no SetWindowLongPtrW export, so it calls
    /// SetWindowLongW, as the Windows headers do.
    /// </summary>
    /// <param name="window">The window to update.</param>
    /// <param name="index">The attribute to change.</param>
    /// <param name="value">The new value.</param>
    /// <returns>The previous value, or zero on failure.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static IntPtr SetWindowLongPtr(IntPtr window, int index, IntPtr value) =>
        SetWindowLongPtr(window, index, value, IntPtr.Size);

    /// <summary>Sets a window attribute with the export a process of the given pointer size has.</summary>
    /// <param name="window">The window to update.</param>
    /// <param name="index">The attribute to change.</param>
    /// <param name="value">The new value.</param>
    /// <param name="pointerSize">The size of a pointer in the process, in bytes.</param>
    /// <returns>The previous value, or zero on failure.</returns>
    internal static IntPtr SetWindowLongPtr(IntPtr window, int index, IntPtr value, int pointerSize) =>
        pointerSize == sizeof(int)
            ? new IntPtr(NativeMethods.SetWindowLong32(window, index, value.ToInt32()))
            : NativeMethods.SetWindowLong64(window, index, value);

    /// <summary>Sets a window composition attribute. Windows does not document this function.</summary>
    /// <param name="window">The window to update.</param>
    /// <param name="data">The attribute, with a buffer and its length.</param>
    /// <returns>Nonzero on success. A missing buffer gives zero without a call.</returns>
    internal static int SetWindowCompositionAttribute(IntPtr window, ref CompositionAttributeData data) =>
        data.HasBuffer() ? NativeMethods.SetWindowCompositionAttributeNative(window, ref data) : 0;

    /// <summary>Sets the region of a window in which Windows permits drawing.</summary>
    /// <param name="window">The window to update.</param>
    /// <param name="region">The region, or zero to remove it.</param>
    /// <param name="redraw">Whether to redraw the window.</param>
    /// <exception cref="Win32Exception">The handle is not a window, or Windows reports that the call failed.</exception>
    /// <remarks>Windows documents no last error for this function, so the error codes are fixed.</remarks>
    internal static void SetWindowRgn(IntPtr window, IntPtr region, bool redraw)
    {
        if (!IsWindow(window))
        {
            throw new Win32Exception(ErrorInvalidWindowHandle, "SetWindowRgn needs the handle of an existing window.");
        }

        ThrowIfRegionNotSet(NativeMethods.SetWindowRgnNative(window, region, redraw));
    }

    /// <summary>Raises the failure that <c>SetWindowRgn</c> reports by returning zero.</summary>
    /// <param name="result">The value the function returned.</param>
    /// <exception cref="Win32Exception">The result is zero.</exception>
    internal static void ThrowIfRegionNotSet(int result)
    {
        if (result != 0)
        {
            return;
        }

        throw new Win32Exception(ErrorGenFailure, "SetWindowRgn failed.");
    }

    /// <summary>Holds a monitor's bounds, work area and flags in virtual-screen coordinates.</summary>
    [StructLayout(LayoutKind.Sequential)]
    internal readonly record struct NativeMonitorInfo
    {
        /// <summary>Initializes a new instance of the <see cref="NativeMonitorInfo"/> struct with its size set.</summary>
        public NativeMonitorInfo()
        {
        }

        /// <summary>Gets the size of the structure in bytes.</summary>
        internal int Size { get; init; } = Marshal.SizeOf<NativeMonitorInfo>();

        /// <summary>Gets the bounds of the monitor. Windows writes it through the reference it is passed.</summary>
        internal NativeRectangle Monitor { get; init; }

        /// <summary>Gets the bounds of the work area. Windows writes it through the reference it is passed.</summary>
        internal NativeRectangle Work { get; init; }

        /// <summary>Gets the monitor flags.</summary>
        internal int Flags { get; init; }
    }

    /// <summary>Represents a Windows rectangle using integer coordinates for its four edges.</summary>
    /// <param name="Left">The left edge.</param>
    /// <param name="Top">The top edge.</param>
    /// <param name="Right">The right edge.</param>
    /// <param name="Bottom">The bottom edge.</param>
    [StructLayout(LayoutKind.Sequential)]
    internal readonly record struct NativeRectangle(int Left, int Top, int Right, int Bottom);

    /// <summary>The accent policy of a window. Windows does not document this structure.</summary>
    [StructLayout(LayoutKind.Sequential)]
    internal readonly record struct AccentPolicy
    {
        /// <summary>Gets the accent state.</summary>
        internal AccentState State { get; init; }

        /// <summary>Gets the accent flags.</summary>
        internal uint Flags { get; init; }

        /// <summary>Gets the gradient color.</summary>
        internal uint GradientColor { get; init; }

        /// <summary>Gets the animation identifier.</summary>
        internal uint AnimationId { get; init; }
    }

    /// <summary>Names a composition attribute and its buffer. Windows does not document this structure.</summary>
    [StructLayout(LayoutKind.Sequential)]
    internal readonly record struct CompositionAttributeData
    {
        /// <summary>Initializes a new instance of the <see cref="CompositionAttributeData"/> struct.</summary>
        /// <param name="attribute">The attribute.</param>
        /// <param name="data">The address of the value.</param>
        /// <param name="sizeOfData">The size of the value in bytes.</param>
        public CompositionAttributeData(CompositionAttribute attribute, IntPtr data, int sizeOfData)
        {
            Attribute = attribute;
            Data = data;
            SizeOfData = sizeOfData;
        }

        /// <summary>Gets the attribute.</summary>
        internal CompositionAttribute Attribute { get; }

        /// <summary>Gets the address of the value.</summary>
        private IntPtr Data { get; }

        /// <summary>Gets the size of the value in bytes.</summary>
        private int SizeOfData { get; }

        /// <summary>Gets whether the attribute names a buffer that has a length.</summary>
        /// <returns><see langword="true"/> if there is a buffer to pass to Windows.</returns>
        internal bool HasBuffer() => Data != IntPtr.Zero && SizeOfData > 0;
    }

    /// <summary>The imported functions. A caller uses the checked methods of the outer class.</summary>
    private static partial class NativeMethods
    {
        /// <summary>Calls MonitorFromWindow.</summary>
        /// <param name="window">The window to locate.</param>
        /// <param name="flags">What to return when the window does not intersect any monitor.</param>
        /// <returns>The monitor handle, or zero.</returns>
        [LibraryImport(Libraries.User32, EntryPoint = "MonitorFromWindow")]
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        internal static partial IntPtr MonitorFromWindowNative(IntPtr window, uint flags);

        /// <summary>Calls GetMonitorInfoW.</summary>
        /// <param name="monitor">The monitor to query.</param>
        /// <param name="info">The information to fill.</param>
        /// <returns><see langword="true"/> if the query succeeds.</returns>
        [LibraryImport(Libraries.User32, EntryPoint = "GetMonitorInfoW")]
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static partial bool GetMonitorInfoNative(IntPtr monitor, ref NativeMonitorInfo info);

        /// <summary>Calls GetSystemMetrics.</summary>
        /// <param name="index">The metric to query.</param>
        /// <returns>The value, or zero on failure.</returns>
        [LibraryImport(Libraries.User32, EntryPoint = "GetSystemMetrics")]
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        internal static partial int GetSystemMetricsNative(SystemMetric index);

        /// <summary>Calls IsWindow.</summary>
        /// <param name="window">The handle to test.</param>
        /// <returns><see langword="true"/> if the window exists.</returns>
        [LibraryImport(Libraries.User32, EntryPoint = "IsWindow")]
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static partial bool IsWindowNative(IntPtr window);

        /// <summary>Calls IsWindowVisible.</summary>
        /// <param name="window">The window to test.</param>
        /// <returns><see langword="true"/> if the window is visible.</returns>
        [LibraryImport(Libraries.User32, EntryPoint = "IsWindowVisible")]
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static partial bool IsWindowVisibleNative(IntPtr window);

        /// <summary>Calls GetDpiForWindow.</summary>
        /// <param name="window">The window to query.</param>
        /// <returns>The DPI, or zero for an invalid window.</returns>
        [LibraryImport(Libraries.User32, EntryPoint = "GetDpiForWindow")]
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        internal static partial uint GetDpiForWindowNative(IntPtr window);

        /// <summary>Calls GetWindowLongW.</summary>
        /// <param name="window">The window to query.</param>
        /// <param name="index">The attribute to read.</param>
        /// <returns>The value, or zero on failure.</returns>
        [LibraryImport(Libraries.User32, EntryPoint = "GetWindowLongW")]
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        internal static partial int GetWindowLongNative(IntPtr window, WindowLongIndex index);

        /// <summary>Calls SetWindowLongW.</summary>
        /// <param name="window">The window to update.</param>
        /// <param name="index">The attribute to change.</param>
        /// <param name="value">The new value.</param>
        /// <returns>The previous value.</returns>
        [LibraryImport(Libraries.User32, EntryPoint = "SetWindowLongW")]
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        internal static partial int SetWindowLong32(IntPtr window, int index, int value);

        /// <summary>Calls SetWindowLongPtrW, which only 64-bit Windows exports.</summary>
        /// <param name="window">The window to update.</param>
        /// <param name="index">The attribute to change.</param>
        /// <param name="value">The new value.</param>
        /// <returns>The previous value.</returns>
        [LibraryImport(Libraries.User32, EntryPoint = "SetWindowLongPtrW")]
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        internal static partial IntPtr SetWindowLong64(IntPtr window, int index, IntPtr value);

        /// <summary>Calls SetWindowCompositionAttribute.</summary>
        /// <param name="window">The window to update.</param>
        /// <param name="data">The attribute to set.</param>
        /// <returns>Nonzero on success.</returns>
        [LibraryImport(Libraries.User32, EntryPoint = "SetWindowCompositionAttribute")]
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        internal static partial int SetWindowCompositionAttributeNative(IntPtr window, ref CompositionAttributeData data);

        /// <summary>Calls SetWindowRgn.</summary>
        /// <param name="window">The window to update.</param>
        /// <param name="region">The region, or zero to remove it.</param>
        /// <param name="redraw">Whether to redraw the window.</param>
        /// <returns>Zero on failure.</returns>
        [LibraryImport(Libraries.User32, EntryPoint = "SetWindowRgn")]
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        internal static partial int SetWindowRgnNative(IntPtr window, IntPtr region, [MarshalAs(UnmanagedType.Bool)] bool redraw);
    }
}
