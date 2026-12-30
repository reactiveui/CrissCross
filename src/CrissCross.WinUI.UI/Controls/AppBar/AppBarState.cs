// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>The values of a <see cref="AppBar"/> that change.</summary>
internal readonly record struct AppBarState
{
    /// <summary>Gets the content of the window while the bar is loaded.</summary>
    internal UIElement? Root { get; init; }

    /// <summary>Gets a value indicating whether the bar has started showing and has not started hiding.</summary>
    internal bool AppBarVisible { get; init; }

    /// <summary>Gets a value indicating whether the pointer is over the bar so clicks there do not hide it.</summary>
    internal bool IsPointerOver { get; init; }
}
