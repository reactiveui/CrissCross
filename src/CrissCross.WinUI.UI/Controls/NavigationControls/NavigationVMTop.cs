// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows navigation items in a row.</summary>
[DebuggerDisplay("NavigationVMTop: {ItemsSource}")]
public partial class NavigationVMTop : Microsoft.UI.Xaml.Controls.Control, INavigationList
{
    /// <summary>Property for <see cref="ItemsSource"/>.</summary>
    public static readonly DependencyProperty ItemsSourceProperty = DependencyProperty.Register(
        nameof(ItemsSource),
        typeof(IEnumerable<NavigationModel>),
        typeof(NavigationVMTop),
        NavigationFiltering.ItemsSourceMetadata());

    /// <summary>Property for <see cref="IsExpanded"/>.</summary>
    public static readonly DependencyProperty IsExpandedProperty = DependencyProperty.Register(
        nameof(IsExpanded),
        typeof(bool),
        typeof(NavigationVMTop),
        new(true));

    /// <summary>Property for <see cref="Filter"/>.</summary>
    public static readonly DependencyProperty FilterProperty = DependencyProperty.Register(
        nameof(Filter),
        typeof(string),
        typeof(NavigationVMTop),
        NavigationFiltering.FilterMetadata());

    /// <summary>Initializes a new instance of the <see cref="NavigationVMTop"/> class.</summary>
    public NavigationVMTop() => DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(NavigationVMTop));
}
