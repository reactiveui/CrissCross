// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="CommonToggleButtonBase"/> that change.</summary>
internal readonly record struct CommonToggleButtonBaseState
{
    /// <summary>Gets the template border that shows the outline.</summary>
    internal Microsoft.UI.Xaml.Controls.Border? Indicator { get; init; }

    /// <summary>Gets a value indicating whether the pointer is over the button.</summary>
    internal bool IsPointerOver { get; init; }
}
