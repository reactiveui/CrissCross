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

/// <summary>The native side of <see cref="IWindowsTableItemProvider"/>, with the same identifier and method order.</summary>
[GeneratedComInterface]
[Guid("b9734fa6-771f-4d78-9c90-2517999349cd")]
internal partial interface INativeTableItemProvider
{
    /// <summary>The <c>GetRowHeaderItems</c> slot.</summary>
    /// <returns>The result of <c>GetRowHeaderItems</c>.</returns>
    [return: MarshalUsing(typeof(WindowsSafeArrayUnknownMarshaller))]
    object[] GetRowHeaderItems();

    /// <summary>The <c>GetColumnHeaderItems</c> slot.</summary>
    /// <returns>The result of <c>GetColumnHeaderItems</c>.</returns>
    [return: MarshalUsing(typeof(WindowsSafeArrayUnknownMarshaller))]
    object[] GetColumnHeaderItems();
}
