// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>The values that change while the instance is in use.</summary>
/// <param name="Subscriptions">Reactive subscriptions per instance.</param>
/// <param name="SubMenuChanged">What the view that registered this item does when the item's own menu changes.</param>
/// <param name="ChevronGrid">Chevron grid element from template.</param>
internal readonly record struct NavigationViewItemState(
    CompositeDisposable? Subscriptions,
    Action? SubMenuChanged,
    System.Windows.Controls.Grid? ChevronGrid);
