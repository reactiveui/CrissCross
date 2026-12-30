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

/// <summary>The native side of <see cref="IWindowsToggleProvider"/>, with the same identifier and method order.</summary>
[GeneratedComInterface]
[Guid("56d00bd0-c4f4-433c-a836-1a52a57e0892")]
internal partial interface INativeToggleProvider
{
    /// <summary>The <c>Toggle</c> slot.</summary>
    void Toggle();

    /// <summary>The <c>GetToggleState</c> slot.</summary>
    /// <returns>The result of <c>GetToggleState</c>.</returns>
    [return: MarshalAs(UnmanagedType.I4)]
    int GetToggleState();
}
