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

/// <summary>The native side of <see cref="IWindowsGridItemProvider"/>, with the same identifier and method order.</summary>
[GeneratedComInterface]
[Guid("d02541f1-fb81-4d64-ae32-f520f8a6dbd1")]
internal partial interface INativeGridItemProvider
{
    /// <summary>The <c>GetRow</c> slot.</summary>
    /// <returns>The result of <c>GetRow</c>.</returns>
    [return: MarshalAs(UnmanagedType.I4)]
    int GetRow();

    /// <summary>The <c>GetColumn</c> slot.</summary>
    /// <returns>The result of <c>GetColumn</c>.</returns>
    [return: MarshalAs(UnmanagedType.I4)]
    int GetColumn();

    /// <summary>The <c>GetRowSpan</c> slot.</summary>
    /// <returns>The result of <c>GetRowSpan</c>.</returns>
    [return: MarshalAs(UnmanagedType.I4)]
    int GetRowSpan();

    /// <summary>The <c>GetColumnSpan</c> slot.</summary>
    /// <returns>The result of <c>GetColumnSpan</c>.</returns>
    [return: MarshalAs(UnmanagedType.I4)]
    int GetColumnSpan();

    /// <summary>The <c>GetContainingGrid</c> slot.</summary>
    /// <returns>The result of <c>GetContainingGrid</c>.</returns>
    INativeRawElementProviderSimple GetContainingGrid();
}
