// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using CrissCross.ControlRules;

#if CRISSCROSS_WINUI
using UiIcon = Microsoft.UI.Xaml.Controls.IconElement;
#elif REACTIVELIST_REACTIVE
using UiIcon = CrissCross.Reactive.WPF.UI.Controls.IIconElement;
#else
using UiIcon = CrissCross.WPF.UI.Controls.IIconElement;
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Microsoft.UI.Input;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Microsoft.UI.Input;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
using System.Threading;
using System.Windows.Input;
using CrissCross.Reactive.WPF.UI.Converters;
using Splat;

namespace CrissCross.Reactive.WPF.UI.Controls;
#else
using System.Threading;
using System.Windows.Input;
using CrissCross.WPF.UI.Converters;
using Splat;

namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
public partial class NavigationViewItem
{
    /// <summary>Property for <see cref="MenuItemsSource"/>.</summary>
    public static readonly DependencyProperty MenuItemsSourceProperty = DependencyProperty.Register(
        nameof(MenuItemsSource),
        typeof(object),
        typeof(NavigationViewItem),
        new(null, OnMenuItemsSourceChanged));

    /// <summary>Property for <see cref="TargetPageTag"/>.</summary>
    public static readonly DependencyProperty TargetPageTagProperty = DependencyProperty.Register(
        nameof(TargetPageTag),
        typeof(string),
        typeof(NavigationViewItem),
        new(string.Empty));

    /// <summary>Property for <see cref="TargetPageType"/>.</summary>
    public static readonly DependencyProperty TargetPageTypeProperty = DependencyProperty.Register(
        nameof(TargetPageType),
        typeof(Type),
        typeof(NavigationViewItem),
        new(null));

    /// <summary>Target ViewModel type (ViewModel-first navigation).</summary>
    public static readonly DependencyProperty TargetViewModelTypeProperty = DependencyProperty.Register(
        nameof(TargetViewModelType),
        typeof(Type),
        typeof(NavigationViewItem),
        new(null));

    /// <summary>Target host name for ViewModel-first navigation.</summary>
    public static readonly DependencyProperty TargetHostNameProperty = DependencyProperty.Register(
        nameof(TargetHostName),
        typeof(string),
        typeof(NavigationViewItem),
        new(string.Empty));

    /// <summary>The template element chevron grid.</summary>
    private const string TemplateElementChevronGrid = "PART_ChevronGrid";

    /// <summary>The values that change while the instance is in use.</summary>
    private NavigationViewItemState _state;

    /// <summary>Prevents repeated disposal of the item's subscriptions.</summary>
    private int _disposed;

    /// <summary>Initializes a new instance of the <see cref="NavigationViewItem"/> class.</summary>
    /// <param name="targetPageType">Target page type.</param>
    public NavigationViewItem(Type targetPageType)
        : this() => SetValue(TargetPageTypeProperty, targetPageType);

    /// <summary>Initializes a new instance of the <see cref="NavigationViewItem"/> class.</summary>
    /// <param name="name">Display name.</param>
    /// <param name="targetPageType">Target page type.</param>
    public NavigationViewItem(string name, Type targetPageType)
        : this(targetPageType) => SetValue(ContentProperty, name);

    /// <summary>Initializes a new instance of the <see cref="NavigationViewItem"/> class.</summary>
    /// <param name="name">Display name.</param>
    /// <param name="icon">Symbol icon.</param>
    /// <param name="targetPageType">Target page type.</param>
    public NavigationViewItem(string name, SymbolRegular icon, Type targetPageType)
        : this(targetPageType)
    {
        SetValue(ContentProperty, name);
        SetValue(IconProperty, new SymbolIcon { Symbol = icon });
    }

    /// <summary>Initializes a new instance of the <see cref="NavigationViewItem"/> class.</summary>
    /// <param name="name">The label to display in the menu.</param>
    /// <param name="targetPageTag">The key used to open the destination by name.</param>
    /// <param name="targetPageType">The page type to create for the destination.</param>
    internal NavigationViewItem(string name, string targetPageTag, Type targetPageType)
        : this(name, targetPageType) => TargetPageTag = targetPageTag;

    /// <summary>Gets the menu items.</summary>
    public IList MenuItems => (ObservableCollection<object>)GetValue(MenuItemsProperty);

    /// <summary>Gets or sets a source for menu items.</summary>
    [Bindable(true)]
    public object? MenuItemsSource
    {
        get => GetValue(MenuItemsSourceProperty);
        set
        {
            if (value is null)
            {
                ClearValue(MenuItemsSourceProperty);
            }
            else
            {
                SetValue(MenuItemsSourceProperty, value);
            }
        }
    }

    /// <summary>Gets a value indicating whether this item has menu items.</summary>
    [Browsable(false)]
    [ReadOnly(true)]
    public bool HasMenuItems => (bool)GetValue(HasMenuItemsProperty);

    /// <summary>Gets or sets a value indicating whether this item is active.</summary>
    [Browsable(false)]
    [ReadOnly(true)]
    public bool IsActive
    {
        get => (bool)GetValue(IsActiveProperty);
        set => SetValue(IsActiveProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets a value indicating whether this item is expanded.</summary>
    [Browsable(false)]
    [ReadOnly(true)]
    public bool IsExpanded
    {
        get => (bool)GetValue(IsExpandedProperty);
        set => SetValue(IsExpandedProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets a value indicating whether the parent pane is open.</summary>
    [Browsable(false)]
    [ReadOnly(true)]
    public bool IsPaneOpen
    {
        get => (bool)GetValue(IsPaneOpenProperty);
        set => SetValue(IsPaneOpenProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets the icon.</summary>
    [Bindable(true)]
    [Category("Appearance")]
    public UiIcon? Icon
    {
        get => (UiIcon)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>Gets or sets the target page tag.</summary>
    public string TargetPageTag
    {
        get => (string)GetValue(TargetPageTagProperty);
        set => SetValue(TargetPageTagProperty, value);
    }

    /// <summary>Gets or sets the target page type.</summary>
    public Type? TargetPageType
    {
        get => (Type)GetValue(TargetPageTypeProperty);
        set => SetValue(TargetPageTypeProperty, value);
    }

    /// <summary>Gets or sets the target ViewModel type (ViewModel-first navigation).</summary>
    public Type? TargetViewModelType
    {
        get => (Type?)GetValue(TargetViewModelTypeProperty);
        set => SetValue(TargetViewModelTypeProperty, value);
    }

    /// <summary>Gets or sets the target host name for ViewModel-first navigation. Empty uses default host.</summary>
    public string? TargetHostName
    {
        get => (string?)GetValue(TargetHostNameProperty);
        set => SetValue(TargetHostNameProperty, value);
    }

    /// <summary>Gets or sets the parent navigation view item.</summary>
    public INavigationViewItem? NavigationViewItemParent { get; set; }

    /// <summary>Gets or sets a value indicating whether this item is a menu element.</summary>
    public bool IsMenuElement { get; set; }

    /// <summary>Gets the identifier assigned when the item was created.</summary>
    public string Id { get; }

    /// <summary>Gets or sets an info badge.</summary>
    public InfoBadge? InfoBadge
    {
        get => (InfoBadge?)GetValue(InfoBadgeProperty);
        set => SetValue(InfoBadgeProperty, value);
    }

    /// <summary>Gets or sets the navigation cache mode.</summary>
    public NavigationCacheMode NavigationCacheMode
    {
        get => (NavigationCacheMode)GetValue(NavigationCacheModeProperty);
        set => SetValue(NavigationCacheModeProperty, value);
    }

    /// <summary>Activates this item.</summary>
    /// <param name="navigationView">The navigation view.</param>
    public virtual void Activate(INavigationView navigationView)
    {
        if (navigationView is null)
        {
            return;
        }

        IsActive = true;

        if (!navigationView.IsPaneOpen && NavigationViewItemParent is not null)
        {
            NavigationViewItemParent.Activate(navigationView);
        }

        NavigationViewItemParent?.IsExpanded =
            navigationView.IsPaneOpen && navigationView.PaneDisplayMode != NavigationViewPaneDisplayMode.Top;

        if (
            Icon is not SymbolIcon symbolIcon
            || navigationView.PaneDisplayMode != NavigationViewPaneDisplayMode.LeftFluent)
        {
            return;
        }

        symbolIcon.Filled = true;
    }

    /// <summary>Deactivates this item.</summary>
    /// <param name="navigationView">The navigation view.</param>
    public virtual void Deactivate(INavigationView navigationView)
    {
        if (navigationView is null)
        {
            return;
        }

        IsActive = false;
        NavigationViewItemParent?.Deactivate(navigationView);

        if (!navigationView.IsPaneOpen && HasMenuItems)
        {
            IsExpanded = false;
        }

        if (
            Icon is not SymbolIcon symbolIcon
            || navigationView.PaneDisplayMode != NavigationViewPaneDisplayMode.LeftFluent)
        {
            return;
        }

        symbolIcon.Filled = false;
    }

    /// <summary>Performs application-defined tasks associated with freeing resources.</summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}
