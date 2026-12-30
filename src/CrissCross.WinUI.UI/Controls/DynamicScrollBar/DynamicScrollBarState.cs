// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="DynamicScrollBar"/> that change.</summary>
internal readonly record struct DynamicScrollBarState
{
    /// <summary>Gets the native scroll bar of the current template.</summary>
    internal ScrollBar? ScrollBar { get; init; }

    /// <summary>Gets a value indicating whether the pointer is over the bar.</summary>
    internal bool IsPointerOver { get; init; }

    /// <summary>Gets a value indicating whether values are being copied to the native scroll bar.</summary>
    internal bool IsCopyingRange { get; init; }
}
