// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Runtime.InteropServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF;
#else
namespace CrissCross.WPF;
#endif

/// <summary>Provides user32 interop helpers for hosted windows.</summary>
internal static partial class NativeMethods
{
    /// <summary>Specifies the extended window style index.</summary>
    private const int GWLEXSTYLE = -0x14;

    /// <summary>Specifies the application-window extended style.</summary>
    private const uint WSEXAPPWINDOW = 0x00040000U;

    /// <summary>Specifies the tool-window extended style.</summary>
    private const uint WSEXTOOLWINDOW = 0x00000080U;

    /// <summary>Changes the parent window of the specified child window.</summary>
    /// <param name="childWindowHandle">The child window handle.</param>
    /// <param name="newParentWindowHandle">The new parent window handle.</param>
    /// <returns>The previous parent window handle.</returns>
    [LibraryImport("user32.dll", EntryPoint = "SetParent")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    internal static partial IntPtr SetParent(IntPtr childWindowHandle, IntPtr newParentWindowHandle);

    /// <summary>Changes an attribute of the specified window.</summary>
    /// <param name="windowHandle">The window handle.</param>
    /// <param name="index">The window attribute index.</param>
    /// <param name="newValue">The new attribute value.</param>
    /// <returns>The previous attribute value.</returns>
    [LibraryImport("user32.dll", EntryPoint = "SetWindowLongW")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    internal static partial int SetWindowLong(IntPtr windowHandle, int index, uint newValue);

    /// <summary>Gets an attribute of the specified window.</summary>
    /// <param name="windowHandle">The window handle.</param>
    /// <param name="index">The window attribute index.</param>
    /// <returns>The current attribute value.</returns>
    [LibraryImport("user32.dll", EntryPoint = "GetWindowLongW")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    internal static partial uint GetWindowLong(IntPtr windowHandle, int index);

    /// <summary>Removes the specified window from the Alt+Tab application list.</summary>
    /// <param name="windowHandle">The window handle.</param>
    internal static void HideFromAltTab(IntPtr windowHandle) =>
        _ = SetWindowLong(windowHandle, GWLEXSTYLE, ToToolWindowStyle(GetWindowLong(windowHandle, GWLEXSTYLE)));

    /// <summary>Changes an extended window style so that Alt+Tab skips the window.</summary>
    /// <param name="style">The current extended style.</param>
    /// <returns>The style with the tool-window bit set and the application-window bit cleared.</returns>
    internal static uint ToToolWindowStyle(uint style) => (style | WSEXTOOLWINDOW) & ~WSEXAPPWINDOW;
}
