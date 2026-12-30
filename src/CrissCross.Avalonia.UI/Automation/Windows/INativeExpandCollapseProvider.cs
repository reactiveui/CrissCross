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

/// <summary>The native side of <see cref="IWindowsExpandCollapseProvider"/>, with the same identifier and method order.</summary>
[GeneratedComInterface]
[Guid("d847d3a5-cab0-4a98-8c32-ecb45c59ad24")]
internal partial interface INativeExpandCollapseProvider
{
    /// <summary>The <c>Expand</c> slot.</summary>
    void Expand();

    /// <summary>The <c>Collapse</c> slot.</summary>
    void Collapse();

    /// <summary>The <c>GetExpandCollapseState</c> slot.</summary>
    /// <returns>The result of <c>GetExpandCollapseState</c>.</returns>
    [return: MarshalAs(UnmanagedType.I4)]
    int GetExpandCollapseState();
}
