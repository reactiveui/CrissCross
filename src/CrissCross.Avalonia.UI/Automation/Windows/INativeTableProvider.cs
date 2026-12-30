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

/// <summary>The native side of <see cref="IWindowsTableProvider"/>, with the same identifier and method order.</summary>
[GeneratedComInterface]
[Guid("9c860395-97b3-490a-b52a-858cc22af166")]
internal partial interface INativeTableProvider
{
    /// <summary>The <c>GetRowHeaders</c> slot.</summary>
    /// <returns>The result of <c>GetRowHeaders</c>.</returns>
    [return: MarshalUsing(typeof(WindowsSafeArrayUnknownMarshaller))]
    object[] GetRowHeaders();

    /// <summary>The <c>GetColumnHeaders</c> slot.</summary>
    /// <returns>The result of <c>GetColumnHeaders</c>.</returns>
    [return: MarshalUsing(typeof(WindowsSafeArrayUnknownMarshaller))]
    object[] GetColumnHeaders();

    /// <summary>The <c>GetRowOrColumnMajor</c> slot.</summary>
    /// <returns>The result of <c>GetRowOrColumnMajor</c>.</returns>
    [return: MarshalAs(UnmanagedType.I4)]
    int GetRowOrColumnMajor();
}
