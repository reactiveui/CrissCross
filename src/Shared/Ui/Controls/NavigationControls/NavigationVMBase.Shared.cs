// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
public partial class NavigationVMBase
{
    /// <summary>The items source property.</summary>
    public static readonly DependencyProperty ItemsSourceProperty = DependencyProperty.Register(
        nameof(ItemsSource),
        typeof(IEnumerable<NavigationModel>),
        typeof(NavigationVMBase),
        NavigationFiltering.ItemsSourceMetadata());

    /// <summary>The is expanded property.</summary>
    public static readonly DependencyProperty IsExpandedProperty = DependencyProperty.Register(
        nameof(IsExpanded),
        typeof(bool),
        typeof(NavigationVMBase),
        new(true));

    /// <summary>The filter property.</summary>
    public static readonly DependencyProperty FilterProperty = DependencyProperty.Register(
        nameof(Filter),
        typeof(string),
        typeof(NavigationVMBase),
        NavigationFiltering.FilterMetadata());

    /// <summary>Gets or sets a value indicating whether the navigation control is expanded.</summary>
    /// <value>True for the expanded state. The default is true.</value>
    [Bindable(true)]
    [Category("Control")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsExpanded
    {
        get => (bool)GetValue(IsExpandedProperty);
        set => SetValue(IsExpandedProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets text used to filter navigation item names.</summary>
    /// <value>A case-sensitive substring. An empty string shows every item. Null leaves visibility unchanged.</value>
    [Bindable(true)]
    [Category("Control")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string? Filter
    {
        get => (string?)GetValue(FilterProperty);
        set => SetValue(FilterProperty, value);
    }
}
