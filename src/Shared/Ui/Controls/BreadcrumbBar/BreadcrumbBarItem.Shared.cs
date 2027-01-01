// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;

#if CRISSCROSS_WINUI
using UiIcon = Microsoft.UI.Xaml.Controls.IconElement;
#elif REACTIVELIST_REACTIVE
using UiIcon = CrissCross.Reactive.WPF.UI.Controls.IIconElement;
#else
using UiIcon = CrissCross.WPF.UI.Controls.IIconElement;
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Converters;

namespace CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Converters;

namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
public partial class BreadcrumbBarItem
{
    /// <summary>Property for <see cref="IconMargin"/>.</summary>
    public static readonly DependencyProperty IconMarginProperty = DependencyProperty.Register(
        nameof(IconMargin),
        typeof(Thickness),
        typeof(BreadcrumbBarItem),
        new(new Thickness(0)));

    /// <summary>Property for <see cref="Self"/>.</summary>
    public static readonly DependencyProperty SelfProperty = DependencyProperty.Register(
        nameof(Self),
        typeof(BreadcrumbBarItem),
        typeof(BreadcrumbBarItem),
        new(null));

    /// <summary>Property for <see cref="NavigationType"/>.</summary>
    public static readonly DependencyProperty NavigationTypeProperty = DependencyProperty.Register(
        nameof(NavigationType),
        typeof(Type),
        typeof(BreadcrumbBarItem),
        new(null));

    /// <summary>Gets or sets the view model type that the bar navigates to when the item is clicked.</summary>
    /// <value>Set this to a type registered with the navigation host.</value>
    public Type NavigationType
    {
        get => (Type)GetValue(NavigationTypeProperty);
        set => SetValue(NavigationTypeProperty, value);
    }

    /// <summary>Gets a reference to this item for use in template bindings.</summary>
    public BreadcrumbBarItem Self
    {
        get => (BreadcrumbBarItem)GetValue(SelfProperty);
        private set => SetValue(SelfProperty, value);
    }

    /// <summary>Gets or sets the icon beside the item content. The default is no icon.</summary>
    public UiIcon? Icon
    {
        get => (UiIcon)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>Gets or sets the space around the icon in device-independent pixels. The default is zero.</summary>
    public Thickness IconMargin
    {
        get => (Thickness)GetValue(IconMarginProperty);
        set => SetValue(IconMarginProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the current item is the last one.</summary>
    public bool IsLast
    {
        get => (bool)GetValue(IsLastProperty);
        set => SetValue(IsLastProperty, BooleanBoxes.Of(value));
    }
}
