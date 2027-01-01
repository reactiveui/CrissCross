// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using CrissCross.ControlRules;
using Microsoft.UI.Input;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>
/// Represents the container for an item in a NavigationView control.
/// When needed, it can be used as a normal button with a <see
/// cref="Microsoft.UI.Xaml.Controls.Primitives.ButtonBase.Click"/> action.
/// </summary>
[DebuggerDisplay("NavigationViewItem: {Content}")]
[TemplatePart(Name = TemplateElementMainBorder, Type = typeof(Microsoft.UI.Xaml.Controls.Border))]
[TemplateVisualState(GroupName = "CommonStates", Name = NavigationViewItemStates.Normal)]
[TemplateVisualState(GroupName = "CommonStates", Name = NavigationViewItemStates.PointerOver)]
[TemplateVisualState(GroupName = "CommonStates", Name = NavigationViewItemStates.Pressed)]
[TemplateVisualState(GroupName = "CommonStates", Name = NavigationViewItemStates.Active)]
[TemplateVisualState(GroupName = "CommonStates", Name = NavigationViewItemStates.ActivePointerOver)]
[TemplateVisualState(GroupName = "CommonStates", Name = NavigationViewItemStates.ActivePressed)]
[TemplateVisualState(GroupName = "CommonStates", Name = NavigationViewItemStates.Disabled)]
[TemplateVisualState(GroupName = "SelectionStates", Name = NavigationViewItemStates.Unselected)]
[TemplateVisualState(GroupName = "SelectionStates", Name = NavigationViewItemStates.Selected)]
[TemplateVisualState(GroupName = "IconStates", Name = IconStates.IconAndContent)]
[TemplateVisualState(GroupName = "IconStates", Name = IconStates.IconOnly)]
[TemplateVisualState(GroupName = "IconStates", Name = IconStates.NoIcon)]
public partial class NavigationViewItem
    : Microsoft.UI.Xaml.Controls.Primitives.ButtonBase,
        INavigationViewItem,
        IIconControl,
        IDisposable
{
    /// <summary>Identifies the <see cref="MenuItems"/> dependency property.</summary>
    public static readonly DependencyProperty MenuItemsProperty = DependencyProperty.Register(
        nameof(MenuItems),
        typeof(object),
        typeof(NavigationViewItem),
        new(null));

    /// <summary>Identifies the <see cref="HasMenuItems"/> dependency property.</summary>
    public static readonly DependencyProperty HasMenuItemsProperty = DependencyProperty.Register(
        nameof(HasMenuItems),
        typeof(bool),
        typeof(NavigationViewItem),
        new(false, OnStatePropertyChanged));

    /// <summary>Property for <see cref="IsActive"/>.</summary>
    public static readonly DependencyProperty IsActiveProperty = DependencyProperty.Register(
        nameof(IsActive),
        typeof(bool),
        typeof(NavigationViewItem),
        new(false, OnStatePropertyChanged));

    /// <summary>Property for <see cref="IsPaneOpen"/>.</summary>
    public static readonly DependencyProperty IsPaneOpenProperty = DependencyProperty.Register(
        nameof(IsPaneOpen),
        typeof(bool),
        typeof(NavigationViewItem),
        new(false, OnStatePropertyChanged));

    /// <summary>Property for <see cref="IsExpanded"/>.</summary>
    public static readonly DependencyProperty IsExpandedProperty = DependencyProperty.Register(
        nameof(IsExpanded),
        typeof(bool),
        typeof(NavigationViewItem),
        new(false, OnStatePropertyChanged));

    /// <summary>Property for <see cref="Icon"/>.</summary>
    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
        nameof(Icon),
        typeof(IconElement),
        typeof(NavigationViewItem),
        new(null, OnIconChanged));

    /// <summary>Property for <see cref="InfoBadge"/>.</summary>
    public static readonly DependencyProperty InfoBadgeProperty = DependencyProperty.Register(
        nameof(InfoBadge),
        typeof(InfoBadge),
        typeof(NavigationViewItem),
        new(null, OnStatePropertyChanged));

    /// <summary>Property for <see cref="NavigationCacheMode"/>.</summary>
    public static readonly DependencyProperty NavigationCacheModeProperty = DependencyProperty.Register(
        nameof(NavigationCacheMode),
        typeof(NavigationCacheMode),
        typeof(NavigationViewItem),
        new(NavigationCacheMode.Disabled));

    /// <summary>The name of the element that shows the item without its child menu.</summary>
    private const string TemplateElementMainBorder = "MainBorder";

    /// <summary>The name of the element that shows the icon.</summary>
    private const string TemplateElementIconPresenter = "IconContentPresenter";

    /// <summary>The names of the elements that show the icon, the label, the badge and the child menu.</summary>
    private static readonly string[] contentPartNames =
    [
        TemplateElementIconPresenter,
        "ElementContentPresenter",
        "PART_InfoBadge",
        "MenuItemsPresenter",
        "SubMenuItemsPresenter",
    ];

    /// <summary>The parts of the current template that show elements of the application.</summary>
    private readonly TemplateContent _templateContent = new();

    /// <summary>Initializes a new instance of the <see cref="NavigationViewItem"/> class.</summary>
    public NavigationViewItem()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(NavigationViewItem));
        Id = Guid.NewGuid().ToString("n");
        ProtectedCursor = InputSystemCursor.Create(InputSystemCursorShape.Hand);

        var menuItems = new ObservableCollection<object>();
        menuItems.CollectionChanged += OnMenuItems_CollectionChanged;
        SetValue(MenuItemsProperty, menuItems);

        Click += OnItemClick;
        Loaded += static (sender, _) => ((NavigationViewItem)sender).EnsureTargetPageTag();
        IsEnabledChanged += static (sender, _) => ((NavigationViewItem)sender).UpdateVisualStates(true);
        _ = RegisterPropertyChangedCallback(IsPressedProperty, OnIsPressedChanged);
        _ = RegisterPropertyChangedCallback(ContentProperty, static (sender, _) =>
        {
            var item = (NavigationViewItem)sender;
            item.UpdateVisualStates(false);
            item.ParentView?.RefreshSuggestions();
        });
    }

    /// <summary>Initializes a new instance of the <see cref="NavigationViewItem"/> class.</summary>
    /// <param name="name">Display name.</param>
    /// <param name="icon">Symbol icon.</param>
    /// <param name="targetPageType">Target page type.</param>
    /// <param name="menuItems">Child menu items.</param>
    public NavigationViewItem(string name, SymbolRegular icon, Type targetPageType, IList menuItems)
        : this(name, icon, targetPageType)
    {
        ArgumentExceptionHelper.ThrowIfNull(menuItems);
        for (var index = 0; index < menuItems.Count; index++)
        {
            var menuItem = menuItems[index];
            _ = MenuItems.Add(menuItem);
        }
    }

    /// <summary>Gets a value indicating whether a click opens a page or a view model.</summary>
    internal bool HasDestination => TargetPageType is not null || TargetViewModelType is not null;

    /// <summary>Gets or sets the view that shows this item.</summary>
    internal NavigationView? ParentView
    {
        get => _state.ParentView;
        set => _state = _state with { ParentView = value };
    }

    /// <summary>Gets or sets the chevron grid element from template.</summary>
    protected Microsoft.UI.Xaml.Controls.Grid? ChevronGrid { get; set; }

    /// <summary>Decides whether a press is on the arrow that opens the child menu.</summary>
    /// <param name="canToggle">Whether the item has a child menu, the left button is pressed and the left pane is open.</param>
    /// <param name="x">The horizontal position of the press within the item.</param>
    /// <param name="width">The width of the item.</param>
    /// <param name="chevronWidth">The width of the arrow, or <see langword="null"/> when the template has none.</param>
    /// <returns>Whether the press is on the arrow.</returns>
    internal static bool IsChevronPress(bool canToggle, double x, double width, double? chevronWidth) =>
        canToggle && x > width - chevronWidth;

    /// <summary>Opens or closes the child menu for a press on the arrow.</summary>
    /// <param name="item">The pressed item.</param>
    /// <param name="position">The position of the press within the item.</param>
    /// <param name="isLeftButton">Whether the left button is pressed.</param>
    /// <returns>What the press did.</returns>
    internal static NavigationViewItemPress HandlePress(NavigationViewItem item, Windows.Foundation.Point position, bool isLeftButton)
    {
        // The child menu is part of this control, so a press between its items must not press this item.
        if (item._state.MainBorder is not null && position.Y > item._state.MainBorder.ActualHeight)
        {
            return NavigationViewItemPress.Ignored;
        }

        var navigationView = NavigationView.GetNavigationParent(item);
        var isOpenLeftPane = navigationView is { IsPaneOpen: true, PaneDisplayMode: NavigationViewPaneDisplayMode.Left };
        if (!IsChevronPress(item.HasMenuItems && isLeftButton && isOpenLeftPane, position.X, item.ActualWidth, item.ChevronGrid?.ActualWidth))
        {
            return NavigationViewItemPress.PressItem;
        }

        item.IsExpanded = !item.IsExpanded;
        UpdateActiveChildExpansion(item, item.IsExpanded, navigationView!);
        return NavigationViewItemPress.Toggled;
    }

    /// <summary>Moves the mark between an item and its active child after the child menu opens or closes.</summary>
    /// <param name="item">The item with the child menu.</param>
    /// <param name="isExpanded">Whether the child menu is now open.</param>
    /// <param name="navigationView">The navigation view.</param>
    internal static void UpdateActiveChildExpansion(INavigationViewItem item, bool isExpanded, INavigationView navigationView)
    {
        foreach (var menuItem in item.MenuItems)
        {
            if (menuItem is not INavigationViewItem { IsActive: true })
            {
                continue;
            }

            if (isExpanded)
            {
                item.Deactivate(navigationView);
            }
            else
            {
                item.Activate(navigationView);
            }

            return;
        }
    }

    /// <summary>Handles a click on an item.</summary>
    /// <param name="sender">The clicked item.</param>
    /// <param name="e">The event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void OnItemClick(object sender, RoutedEventArgs e) => ((NavigationViewItem)sender).OnClick();

    /// <summary>Shows the pressed or released state of an item.</summary>
    /// <param name="sender">The item.</param>
    /// <param name="property">The pressed property.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void OnIsPressedChanged(DependencyObject sender, DependencyProperty property) =>
        ((NavigationViewItem)sender).UpdateVisualStates(true);

    /// <summary>Tracks the pointer over the element that shows this item.</summary>
    /// <param name="isPointerOver">True if the pointer is over the element.</param>
    internal void SetPointerOver(bool isPointerOver)
    {
        _state = _state with { IsPointerOver = isPointerOver };
        UpdateVisualStates(true);
    }

    /// <summary>Takes the icon, the label, the badge and the child menu out of a template that will be replaced.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ReleaseTemplate() => _templateContent.Release();

    /// <summary>Gives an item without a tag the default tag of its content.</summary>
    internal void EnsureTargetPageTag()
    {
        if (!string.IsNullOrWhiteSpace(TargetPageTag) || Content is null)
        {
            return;
        }

        TargetPageTag = NavigationViewItemStates.GetDefaultTag(Content);
    }

    /// <summary>Finds the parts of a new template and shows the current state in it.</summary>
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        _templateContent.Release();
        foreach (var name in contentPartNames)
        {
            _templateContent.Track(GetTemplateChild(name));
        }

        ChevronGrid = GetTemplateChild(TemplateElementChevronGrid) as Microsoft.UI.Xaml.Controls.Grid;

        if (_state.MainBorder is not null)
        {
            _state.MainBorder.PointerEntered -= OnMainBorderPointerEntered;
            _state.MainBorder.PointerExited -= OnMainBorderPointerExited;
        }

        AttachSubMenuPopup(GetTemplateChild("SubMenuPopup") as Microsoft.UI.Xaml.Controls.Primitives.Popup);

        _state = _state with { IsPointerOver = false, MainBorder = GetTemplateChild(TemplateElementMainBorder) as Microsoft.UI.Xaml.Controls.Border };
        if (_state.MainBorder is not null)
        {
            _state.MainBorder.PointerEntered += OnMainBorderPointerEntered;
            _state.MainBorder.PointerExited += OnMainBorderPointerExited;
        }

        _state = _state with { IconPresenter = GetTemplateChild(TemplateElementIconPresenter) as ContentPresenter };
        UpdateIconSize();
        UpdateVisualStates(false);
    }

    /// <summary>Releases the links to the view and to the parent item.</summary>
    /// <param name="disposing">True to release managed resources; otherwise, false.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0 || !disposing)
        {
            return;
        }

        ReleaseChildren(MenuItems);
        NavigationViewItemParent = null;
        ParentView = null;
    }

    /// <summary>Expands or collapses the child menu and asks the view to open the destination.</summary>
    protected virtual void OnClick()
    {
        if (NavigationView.GetNavigationParent(this) is not { } navigationView)
        {
            return;
        }

        if (HasMenuItems && navigationView.IsPaneOpen)
        {
            IsExpanded = !IsExpanded;
        }

        navigationView.OnNavigationViewItemClick(this);
    }

    /// <summary>Expands or collapses the child menu when the arrow is pressed.</summary>
    /// <param name="e">The pointer data.</param>
    [ExcludeFromCodeCoverage]
    protected override void OnPointerPressed(PointerRoutedEventArgs e)
    {
        ArgumentExceptionHelper.ThrowIfNull(e);

        var point = e.GetCurrentPoint(this);
        var press = HandlePress(this, point.Position, point.Properties.IsLeftButtonPressed);
        if (press == NavigationViewItemPress.PressItem)
        {
            base.OnPointerPressed(e);
        }

        e.Handled |= press == NavigationViewItemPress.Toggled;
    }

    /// <summary>Replaces the child menu entries with the new source.</summary>
    /// <param name="d">The item whose child menu source changed.</param>
    /// <param name="e">The property change. The new source can be a collection, a single item or null.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnMenuItemsSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        // The property system lets any object hold the value, and only an item has child items to replace.
        if (d is not NavigationViewItem item)
        {
            return;
        }

        // Clearing the list names no old items, so the children let go of this item first.
        item.ReleaseChildren(item.MenuItems);
        NavigationView.ReplaceItems(item.MenuItems, e.NewValue);
    }

    /// <summary>Shows the state that a property describes.</summary>
    /// <param name="d">The item whose property changed.</param>
    /// <param name="e">The property change. The item reads its current values.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnStatePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((NavigationViewItem)d).UpdateVisualStates(true);

    /// <summary>Accepts an icon source element and shows or hides the icon.</summary>
    /// <param name="d">The item whose icon changed.</param>
    /// <param name="e">The new icon.</param>
    private static void OnIconChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (IconValue.TryUnwrap(d, IconProperty, e.NewValue))
        {
            return;
        }

        var item = (NavigationViewItem)d;
        item.UpdateIconSize();
        item.UpdateVisualStates(false);
    }

    /// <summary>Unlinks child items from this item. A child that moved elsewhere keeps its new parent.</summary>
    /// <param name="children">The items that leave the child menu.</param>
    private void ReleaseChildren(IList children)
    {
        for (var index = 0; index < children.Count; index++)
        {
            var candidate = children[index];
            if (candidate is INavigationViewItem child && ReferenceEquals(child.NavigationViewItemParent, this))
            {
                child.NavigationViewItemParent = null;
            }
        }
    }

    /// <summary>Updates the child-menu flag and links the children to this item and its view.</summary>
    /// <param name="sender">The changed child-menu collection.</param>
    /// <param name="e">The change notification. The handler reads the current collection.</param>
    private void OnMenuItems_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        SetValue(HasMenuItemsProperty, BooleanBoxes.Of(MenuItems.Count > 0));

        if (e.OldItems is { } removed)
        {
            ReleaseChildren(removed);
        }

        foreach (var candidate in MenuItems)
        {
            if (candidate is INavigationViewItem item)
            {
                item.NavigationViewItemParent = this;
            }
        }

        NavigationView.GetNavigationParent(this)?.OnMenuChanged(e);
    }

    /// <summary>Follows the popup of a new template.</summary>
    /// <param name="popup">The popup, or null if the template has none.</param>
    private void AttachSubMenuPopup(Microsoft.UI.Xaml.Controls.Primitives.Popup? popup)
    {
        if (_state.SubMenuPopup is not null)
        {
            _state.SubMenuPopup.Loaded -= OnSubMenuPopupLoaded;
            _state.SubMenuPopup.Closed -= OnSubMenuPopupClosed;
            _state.SubMenuPopup.IsOpen = false;
        }

        _state = _state with { SubMenuPopup = popup };
        if (popup is null)
        {
            return;
        }

        popup.Loaded += OnSubMenuPopupLoaded;
        popup.Closed += OnSubMenuPopupClosed;
    }

    /// <summary>Opens or closes the popup with the child menu.</summary>
    /// <remarks>WinUI ends the process if a popup opens while its template is being applied, so the popup waits until it is loaded.</remarks>
    private void UpdateSubMenuPopup()
    {
        if (_state.SubMenuPopup is not { IsLoaded: true } popup)
        {
            return;
        }

        popup.IsOpen = IsExpanded;
    }

    /// <summary>Opens the popup if the item was expanded before the popup was ready.</summary>
    /// <param name="sender">The popup.</param>
    /// <param name="e">The event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnSubMenuPopupLoaded(object sender, RoutedEventArgs e) => UpdateSubMenuPopup();

    /// <summary>Collapses the item when a click outside closes the popup.</summary>
    /// <param name="sender">The popup.</param>
    /// <param name="e">The event data.</param>
    /// <remarks>The item stays expanded if it opened the popup again before the event arrived, or if the popup closed because the item got a new template.</remarks>
    private void OnSubMenuPopupClosed(object? sender, object e)
    {
        if (_state.SubMenuPopup is not { IsOpen: false, IsLoaded: true })
        {
            return;
        }

        IsExpanded = false;
    }

    /// <summary>Draws the icon in the size that the template chose.</summary>
    private void UpdateIconSize()
    {
        if (_state.IconPresenter is not { } presenter)
        {
            return;
        }

        var sizedIcon = _state.SizedIcon;
        IconValue.ApplySize(Icon, ref sizedIcon, presenter.FontSize);
        _state = _state with { SizedIcon = sizedIcon };
    }

    /// <summary>Handles the pointer entering the item.</summary>
    /// <param name="sender">The element that shows the item.</param>
    /// <param name="e">The pointer data.</param>
    [ExcludeFromCodeCoverage]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnMainBorderPointerEntered(object sender, PointerRoutedEventArgs e) => SetPointerOver(true);

    /// <summary>Handles the pointer leaving the item.</summary>
    /// <param name="sender">The element that shows the item.</param>
    /// <param name="e">The pointer data.</param>
    [ExcludeFromCodeCoverage]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnMainBorderPointerExited(object sender, PointerRoutedEventArgs e) => SetPointerOver(false);

    /// <summary>Moves the template to the states of the current values.</summary>
    /// <param name="useTransitions">True to animate the changes.</param>
    private void UpdateVisualStates(bool useTransitions)
    {
        UpdateSubMenuPopup();
        IconStates.Update(this, Icon, Content);
        GoToState(NavigationViewItemStates.GetCommonState(IsEnabled, IsActive, _state.IsPointerOver, IsPressed), useTransitions);
        GoToState(IsActive ? NavigationViewItemStates.Selected : NavigationViewItemStates.Unselected, useTransitions);
        GoToState(NavigationViewItemStates.GetInfoBadgeState(InfoBadge is not null, IsPaneOpen), useTransitions);
        GoToState(HasMenuItems ? NavigationViewItemStates.HasMenuItems : NavigationViewItemStates.NoMenuItems, useTransitions);
        GoToState(IsExpanded ? NavigationViewItemStates.Expanded : NavigationViewItemStates.Collapsed, useTransitions);
    }

    /// <summary>Moves the template to one state, if the template has it.</summary>
    /// <param name="state">The state name.</param>
    /// <param name="useTransitions">True to animate the change.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void GoToState(string state, bool useTransitions) =>
        _ = VisualStateManager.GoToState(this, state, useTransitions);
}
