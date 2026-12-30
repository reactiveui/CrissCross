// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows navigation items in a column.</summary>
[DebuggerDisplay("NavigationVMLeft: {ItemsSource}")]
public partial class NavigationVMLeft : Microsoft.UI.Xaml.Controls.Control, INavigationList
{
    /// <summary>Property for <see cref="ItemsSource"/>.</summary>
    public static readonly DependencyProperty ItemsSourceProperty = DependencyProperty.Register(
        nameof(ItemsSource),
        typeof(IEnumerable<NavigationModel>),
        typeof(NavigationVMLeft),
        NavigationFiltering.ItemsSourceMetadata());

    /// <summary>Property for <see cref="IsExpanded"/>.</summary>
    public static readonly DependencyProperty IsExpandedProperty = DependencyProperty.Register(
        nameof(IsExpanded),
        typeof(bool),
        typeof(NavigationVMLeft),
        new(true));

    /// <summary>Property for <see cref="Filter"/>.</summary>
    public static readonly DependencyProperty FilterProperty = DependencyProperty.Register(
        nameof(Filter),
        typeof(string),
        typeof(NavigationVMLeft),
        NavigationFiltering.FilterMetadata());

    /// <summary>Initializes a new instance of the <see cref="NavigationVMLeft"/> class.</summary>
    public NavigationVMLeft() => DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(NavigationVMLeft));
}
