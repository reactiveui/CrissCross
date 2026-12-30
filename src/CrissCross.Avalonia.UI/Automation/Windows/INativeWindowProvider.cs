// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
namespace CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

/// <summary>The native side of <see cref="IWindowsWindowProvider"/>, with the same identifier and method order.</summary>
[GeneratedComInterface]
[Guid("987df77b-db06-4d77-8f8a-86a9c3bb90b9")]
internal partial interface INativeWindowProvider
{
    /// <summary>The <c>SetVisualState</c> slot.</summary>
    /// <param name="state">The <c>state</c> argument.</param>
    void SetVisualState(int state);

    /// <summary>The <c>Close</c> slot.</summary>
    void Close();

    /// <summary>The <c>WaitForInputIdle</c> slot.</summary>
    /// <param name="milliseconds">The <c>milliseconds</c> argument.</param>
    /// <returns>The result of <c>WaitForInputIdle</c>.</returns>
    [return: MarshalAs(UnmanagedType.Bool)]
    bool WaitForInputIdle(int milliseconds);

    /// <summary>The <c>ReadCanMaximize</c> slot.</summary>
    /// <returns>The result of <c>ReadCanMaximize</c>.</returns>
    [return: MarshalAs(UnmanagedType.Bool)]
    bool ReadCanMaximize();

    /// <summary>The <c>ReadCanMinimize</c> slot.</summary>
    /// <returns>The result of <c>ReadCanMinimize</c>.</returns>
    [return: MarshalAs(UnmanagedType.Bool)]
    bool ReadCanMinimize();

    /// <summary>The <c>ReadIsModal</c> slot.</summary>
    /// <returns>The result of <c>ReadIsModal</c>.</returns>
    [return: MarshalAs(UnmanagedType.Bool)]
    bool ReadIsModal();

    /// <summary>The <c>GetWindowVisualState</c> slot.</summary>
    /// <returns>The result of <c>GetWindowVisualState</c>.</returns>
    [return: MarshalAs(UnmanagedType.I4)]
    int GetWindowVisualState();

    /// <summary>The <c>GetWindowInteractionState</c> slot.</summary>
    /// <returns>The result of <c>GetWindowInteractionState</c>.</returns>
    [return: MarshalAs(UnmanagedType.I4)]
    int GetWindowInteractionState();

    /// <summary>The <c>ReadIsTopmost</c> slot.</summary>
    /// <returns>The result of <c>ReadIsTopmost</c>.</returns>
    [return: MarshalAs(UnmanagedType.Bool)]
    bool ReadIsTopmost();
}
