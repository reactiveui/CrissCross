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

/// <summary>The native side of <see cref="IWindowsValueProvider"/>, with the same identifier and method order.</summary>
[GeneratedComInterface]
[Guid("c7935180-6fb3-4201-b174-7df73adbf64a")]
internal partial interface INativeValueProvider
{
    /// <summary>The <c>SetValue</c> slot.</summary>
    /// <param name="value">The <c>value</c> argument.</param>
    void SetValue([MarshalAs(UnmanagedType.LPWStr)] string value);

    /// <summary>The <c>ReadValue</c> slot.</summary>
    /// <returns>The result of <c>ReadValue</c>.</returns>
    [return: MarshalAs(UnmanagedType.BStr)]
    string ReadValue();

    /// <summary>The <c>ReadIsReadOnly</c> slot.</summary>
    /// <returns>The result of <c>ReadIsReadOnly</c>.</returns>
    [return: MarshalAs(UnmanagedType.Bool)]
    bool ReadIsReadOnly();
}
