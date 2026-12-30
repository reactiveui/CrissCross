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

/// <summary>The native side of <see cref="IWindowsSelectionProvider"/>, with the same identifier and method order.</summary>
[GeneratedComInterface]
[Guid("fb8b03af-3bdf-48d4-bd36-1a65793be168")]
internal partial interface INativeSelectionProvider
{
    /// <summary>The <c>GetSelection</c> slot.</summary>
    /// <returns>The result of <c>GetSelection</c>.</returns>
    [return: MarshalUsing(typeof(WindowsSafeArrayUnknownMarshaller))]
    object[] GetSelection();

    /// <summary>The <c>ReadCanSelectMultiple</c> slot.</summary>
    /// <returns>The result of <c>ReadCanSelectMultiple</c>.</returns>
    [return: MarshalAs(UnmanagedType.Bool)]
    bool ReadCanSelectMultiple();

    /// <summary>The <c>ReadIsSelectionRequired</c> slot.</summary>
    /// <returns>The result of <c>ReadIsSelectionRequired</c>.</returns>
    [return: MarshalAs(UnmanagedType.Bool)]
    bool ReadIsSelectionRequired();
}
