// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>A control that shows navigation items and filters them by name.</summary>
public interface INavigationList
{
    /// <summary>Gets or sets the items shown by the control.</summary>
    IEnumerable<NavigationModel>? ItemsSource { get; set; }

    /// <summary>Gets or sets a value indicating whether the control is expanded.</summary>
    bool IsExpanded { get; set; }

    /// <summary>Gets or sets text used to filter item names.</summary>
    string? Filter { get; set; }
}
