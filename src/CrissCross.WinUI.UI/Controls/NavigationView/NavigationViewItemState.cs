// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using Microsoft.UI.Input;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="NavigationViewItem"/> that change.</summary>
internal readonly record struct NavigationViewItemState
{
    /// <summary>Gets the element that shows the item without its child menu.</summary>
    internal Microsoft.UI.Xaml.Controls.Border? MainBorder { get; init; }

    /// <summary>Gets the popup with the child menu, in the templates that use one.</summary>
    internal Microsoft.UI.Xaml.Controls.Primitives.Popup? SubMenuPopup { get; init; }

    /// <summary>Gets the element that shows the icon.</summary>
    internal ContentPresenter? IconPresenter { get; init; }

    /// <summary>Gets the icon whose size comes from the template.</summary>
    internal Microsoft.UI.Xaml.Controls.FontIcon? SizedIcon { get; init; }

    /// <summary>Gets a value indicating whether the pointer is over the item itself and not over its child menu.</summary>
    internal bool IsPointerOver { get; init; }

    /// <summary>Gets the value of <c>ParentView</c>.</summary>
    internal NavigationView? ParentView { get; init; }
}
