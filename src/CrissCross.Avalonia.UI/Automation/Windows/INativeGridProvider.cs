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

/// <summary>The native side of <see cref="IWindowsGridProvider"/>, with the same identifier and method order.</summary>
[GeneratedComInterface]
[Guid("b17d6187-0907-464b-a168-0ef17a1572b1")]
internal partial interface INativeGridProvider
{
    /// <summary>The <c>GetItem</c> slot.</summary>
    /// <param name="row">The <c>row</c> argument.</param>
    /// <param name="column">The <c>column</c> argument.</param>
    /// <returns>The result of <c>GetItem</c>.</returns>
    INativeRawElementProviderSimple GetItem(int row, int column);

    /// <summary>The <c>GetRowCount</c> slot.</summary>
    /// <returns>The result of <c>GetRowCount</c>.</returns>
    [return: MarshalAs(UnmanagedType.I4)]
    int GetRowCount();

    /// <summary>The <c>GetColumnCount</c> slot.</summary>
    /// <returns>The result of <c>GetColumnCount</c>.</returns>
    [return: MarshalAs(UnmanagedType.I4)]
    int GetColumnCount();
}
