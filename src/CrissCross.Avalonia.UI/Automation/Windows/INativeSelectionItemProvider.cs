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

/// <summary>The native side of <see cref="IWindowsSelectionItemProvider"/>, with the same identifier and method order.</summary>
[GeneratedComInterface]
[Guid("2acad808-b2d4-452d-a407-91ff1ad167b2")]
internal partial interface INativeSelectionItemProvider
{
    /// <summary>The <c>Select</c> slot.</summary>
    void Select();

    /// <summary>The <c>AddToSelection</c> slot.</summary>
    void AddToSelection();

    /// <summary>The <c>RemoveFromSelection</c> slot.</summary>
    void RemoveFromSelection();

    /// <summary>The <c>ReadIsSelected</c> slot.</summary>
    /// <returns>The result of <c>ReadIsSelected</c>.</returns>
    [return: MarshalAs(UnmanagedType.Bool)]
    bool ReadIsSelected();

    /// <summary>The <c>GetSelectionContainer</c> slot.</summary>
    /// <returns>The result of <c>GetSelectionContainer</c>.</returns>
    INativeRawElementProviderSimple? GetSelectionContainer();
}
