// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>What a press on a navigation item did.</summary>
internal enum NavigationViewItemPress
{
    /// <summary>The press was below the item, on its child menu.</summary>
    Ignored = 0,

    /// <summary>The press is a normal press of the item.</summary>
    PressItem = 1,

    /// <summary>The press on the arrow opened or closed the child menu.</summary>
    Toggled = 2,
}
