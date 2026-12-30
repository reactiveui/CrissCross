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

/// <summary>The native side of <see cref="IWindowsRawElementProviderFragmentRoot"/>, with the same identifier and method order.</summary>
[GeneratedComInterface]
[Guid("620ce2a5-ab8f-40a9-86cb-de3c75599b58")]
internal partial interface INativeRawElementProviderFragmentRoot
{
    /// <summary>The <c>ElementProviderFromPoint</c> slot.</summary>
    /// <param name="x">The <c>x</c> argument.</param>
    /// <param name="y">The <c>y</c> argument.</param>
    /// <returns>The result of <c>ElementProviderFromPoint</c>.</returns>
    INativeRawElementProviderFragment? ElementProviderFromPoint(double x, double y);

    /// <summary>The <c>GetFocus</c> slot.</summary>
    /// <returns>The result of <c>GetFocus</c>.</returns>
    INativeRawElementProviderFragment? GetFocus();
}
