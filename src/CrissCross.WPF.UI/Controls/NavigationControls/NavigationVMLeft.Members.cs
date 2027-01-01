// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>The members this type repeats from its sibling types, which it does not inherit from.</content>
public partial class NavigationVMLeft
{
    /// <summary>Gets or sets the items shown by the navigation control.</summary>
    [System.ComponentModel.Bindable(true)]
    [System.ComponentModel.Category("Content")]
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public IEnumerable<NavigationModel>? ItemsSource
    {
        get => (IEnumerable<NavigationModel>?)GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the navigation control is expanded.</summary>
    [System.ComponentModel.Bindable(true)]
    [System.ComponentModel.Category("Control")]
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public bool IsExpanded
    {
        get => (bool)GetValue(IsExpandedProperty);
        set => SetValue(IsExpandedProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets text used to filter navigation item names.</summary>
    [System.ComponentModel.Bindable(true)]
    [System.ComponentModel.Category("Control")]
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public string? Filter
    {
        get => (string?)GetValue(FilterProperty);
        set => SetValue(FilterProperty, value);
    }
}
