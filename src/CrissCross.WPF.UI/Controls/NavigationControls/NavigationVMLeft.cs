// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Represents NavigationVMLeft.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public partial class NavigationVMLeft : System.Windows.Controls.Control, INavigationList
{
    /// <summary>The items source property.</summary>
    public static readonly DependencyProperty ItemsSourceProperty = NavigationVMBase.ItemsSourceProperty.AddOwner(
        typeof(NavigationVMLeft),
        NavigationFiltering.ItemsSourceMetadata());

    /// <summary>The is expanded property.</summary>
    public static readonly DependencyProperty IsExpandedProperty = NavigationVMBase.IsExpandedProperty.AddOwner(typeof(NavigationVMLeft));

    /// <summary>The filter property.</summary>
    public static readonly DependencyProperty FilterProperty = NavigationVMBase.FilterProperty.AddOwner(
        typeof(NavigationVMLeft),
        NavigationFiltering.FilterMetadata());
}
