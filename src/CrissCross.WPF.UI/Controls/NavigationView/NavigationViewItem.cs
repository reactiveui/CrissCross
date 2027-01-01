// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Input;
using CrissCross.ControlRules;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Converters;
#else
using CrissCross.WPF.UI.Converters;
#endif
using Splat; // for Locator

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>
/// Represents the container for an item in a NavigationView control.
/// When needed, it can be used as a normal button with a <see
/// cref="System.Windows.Controls.Primitives.ButtonBase.Click"/> action.
/// </summary>
[ToolboxItem(true)]
[System.Drawing.ToolboxBitmap(typeof(NavigationViewItem), "NavigationViewItem.bmp")]
[TemplatePart(Name = TemplateElementChevronGrid, Type = typeof(System.Windows.Controls.Grid))]
[DebuggerDisplay("{ToString(),nq}")]
public partial class NavigationViewItem
    : System.Windows.Controls.Primitives.ButtonBase,
        INavigationViewItem,
        IIconControl,
        IDisposable
{
    /// <summary>Identifies the <see cref="MenuItems"/> dependency property.</summary>
    public static readonly DependencyProperty MenuItemsProperty;

    /// <summary>Identifies the <see cref="HasMenuItems"/> dependency property.</summary>
    public static readonly DependencyProperty HasMenuItemsProperty;

    /// <summary>Property for <see cref="IsActive"/>.</summary>
    public static readonly DependencyProperty IsActiveProperty = DependencyProperty.Register(
        nameof(IsActive),
        typeof(bool),
        typeof(NavigationViewItem),
        new(false));

    /// <summary>Property for <see cref="IsPaneOpen"/>.</summary>
    public static readonly DependencyProperty IsPaneOpenProperty = DependencyProperty.Register(
        nameof(IsPaneOpen),
        typeof(bool),
        typeof(NavigationViewItem),
        new(false));

    /// <summary>Property for <see cref="IsExpanded"/>.</summary>
    public static readonly DependencyProperty IsExpandedProperty = DependencyProperty.Register(
        nameof(IsExpanded),
        typeof(bool),
        typeof(NavigationViewItem),
        new(false));

    /// <summary>Property for <see cref="Icon"/>.</summary>
    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
        nameof(Icon),
        typeof(IIconElement),
        typeof(NavigationViewItem),
        new(null, null, IconSourceElementConverter.ConvertToIconElement));

    /// <summary>Property for <see cref="InfoBadge"/>.</summary>
    public static readonly DependencyProperty InfoBadgeProperty = DependencyProperty.Register(
        nameof(InfoBadge),
        typeof(InfoBadge),
        typeof(NavigationViewItem),
        new(null));

    /// <summary>Property for <see cref="NavigationCacheMode"/>.</summary>
    public static readonly DependencyProperty NavigationCacheModeProperty = DependencyProperty.Register(
        nameof(NavigationCacheMode),
        typeof(NavigationCacheMode),
        typeof(NavigationViewItem),
        new FrameworkPropertyMetadata(NavigationCacheMode.Disabled));

    /// <summary>The key used to set the read-only child-menu flag.</summary>
    private static readonly DependencyPropertyKey HasMenuItemsPropertyKey;

    /// <summary>The key used to initialize the read-only child-menu collection property.</summary>
    private static readonly DependencyPropertyKey MenuItemsPropertyKey;

    /// <summary>Initializes static members of the <see cref="NavigationViewItem"/> class.</summary>
    static NavigationViewItem()
    {
        HasMenuItemsPropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(HasMenuItems),
            typeof(bool),
            typeof(NavigationViewItem),
            new(false));
        HasMenuItemsProperty = HasMenuItemsPropertyKey.DependencyProperty;

        MenuItemsPropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(MenuItems),
            typeof(ObservableCollection<object>),
            typeof(NavigationViewItem),
            new(null));
        MenuItemsProperty = MenuItemsPropertyKey.DependencyProperty;

        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(NavigationViewItem),
            new FrameworkPropertyMetadata(typeof(NavigationViewItem)));
    }

    /// <summary>Initializes a new instance of the <see cref="NavigationViewItem"/> class.</summary>
    public NavigationViewItem()
    {
        Id = Guid.NewGuid().ToString("n");

        // Reactive lifecycle handling (avoid .Events() to keep compatibility)
        _ = Observable
            .FromEventPattern<RoutedEventHandler, RoutedEventArgs>(h => Loaded += h, h => Loaded -= h)
            .Subscribe(_ => InitializeNavigationViewEvents());
        _ = Observable
            .FromEventPattern<RoutedEventHandler, RoutedEventArgs>(h => Unloaded += h, h => Unloaded -= h)
            .Subscribe(_ => OnReactiveUnloaded());

        // Initialize the `Items` collection
        var menuItems = new ObservableCollection<object>();
        menuItems.CollectionChanged += OnMenuItems_CollectionChanged;
        SetValue(MenuItemsPropertyKey, menuItems);
    }

    /// <summary>Initializes a new instance of the <see cref="NavigationViewItem"/> class.</summary>
    /// <param name="name">Display name.</param>
    /// <param name="icon">Symbol icon.</param>
    /// <param name="targetPageType">Target page type.</param>
    /// <param name="menuItems">Child menu items.</param>
    public NavigationViewItem(string name, SymbolRegular icon, Type targetPageType, IList menuItems)
        : this(name, icon, targetPageType)
    {
        // The collection property is read-only, so the children are added to it.
        ArgumentExceptionHelper.ThrowIfNull(menuItems);
        for (var index = 0; index < menuItems.Count; index++)
        {
            var item = menuItems[index];
            _ = MenuItems.Add(item);
        }
    }

    /// <summary>Gets or sets what the view that registered this item does when the item's own menu changes.</summary>
    internal Action? SubMenuChanged
    {
        get => _state.SubMenuChanged;
        set => _state = _state with { SubMenuChanged = value };
    }

    /// <summary>Gets or sets the chevron grid element from template.</summary>
    /// <remarks>A template that uses a plain WPF grid works, but this property gives <see langword="null"/> for it.</remarks>
    protected Grid? ChevronGrid
    {
        get => _state.ChevronGrid as Grid;
        set => _state = _state with { ChevronGrid = value };
    }

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        if (GetTemplateChild(TemplateElementChevronGrid) is not System.Windows.Controls.Grid chevronGrid)
        {
            return;
        }

        _state = _state with { ChevronGrid = chevronGrid };
    }

    /// <summary>Reports whether a position is on the chevron at the end of an item.</summary>
    /// <param name="pointer">The horizontal position of the pointer within the item.</param>
    /// <param name="itemWidth">The width of the item.</param>
    /// <param name="chevronWidth">The width of the chevron.</param>
    /// <returns><see langword="true"/> if the position is within the chevron's width of the end.</returns>
    internal static bool IsOnChevron(double pointer, double itemWidth, double chevronWidth) =>
        itemWidth < pointer + chevronWidth;

    /// <summary>Core dispose.</summary>
    /// <param name="disposing">Disposing flag.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
        {
            return;
        }

        if (!disposing)
        {
            return;
        }

        _state.Subscriptions?.Dispose();
        _state = _state with { Subscriptions = null };
    }

    /// <summary>Called when the control is initialized.</summary>
    /// <param name="e">Event args.</param>
    protected override void OnInitialized(EventArgs e)
    {
        base.OnInitialized(e);

        if (!string.IsNullOrWhiteSpace(TargetPageTag) || Content is null)
        {
            return;
        }

        TargetPageTag = CrissCross.ControlRules.PageTags.FromContent(Content);
    }

    /// <summary>Click handler.</summary>
    protected override void OnClick()
    {
        if (NavigationView.GetNavigationParent(this) is not { } navigationView)
        {
            return;
        }

        if (HasMenuItems && navigationView.IsPaneOpen)
        {
            IsExpanded = !IsExpanded;
        }

        var handledVmFirst = false;
        if (TargetViewModelType is not null)
        {
            try
            {
                if (AppLocator.Current.GetService(TargetViewModelType) is IRxObject)
                {
                    // Use mixin NavigateToView via lightweight adapter implementing IUseNavigation
                    var adapter = new NavAdapter(TargetHostName);
                    adapter.NavigateToView(TargetViewModelType);
                    handledVmFirst = true;
                    IsActive = true;
                }
            }
            catch (Exception exception)
            {
                Debug.WriteLine(exception);
            }
        }

        if (!handledVmFirst && TargetPageType is not null)
        {
            navigationView.OnNavigationViewItemClick(this);
        }

        base.OnClick();
    }

    /// <summary>Mouse down logic to manage expansion region.</summary>
    /// <param name="e">Mouse args.</param>
    protected override void OnMouseDown(MouseButtonEventArgs e)
    {
        if (e is { ChangedButton: MouseButton.Left }
            && HasMenuItems
            && _state.ChevronGrid is { } chevron
            && ChevronView() is { } view
            && IsOnChevron(e.GetPosition(this).X, ActualWidth, chevron.ActualWidth))
        {
            ToggleChildren(view);
            e.Handled = true;
            return;
        }

        base.OnMouseDown(e!);
    }

    /// <summary>Replaces the child menu entries with the new source.</summary>
    /// <param name="d">The item whose child menu source changed.</param>
    /// <param name="e">The property change. The new source can be a collection, a single item or null.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnMenuItemsSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        MenuEntries.Replace(((NavigationViewItem)d).MenuItems, e.NewValue);

    /// <summary>Finds the owning view while it shows a chevron that can be pressed.</summary>
    /// <returns>The view with its left pane open, or <see langword="null"/>.</returns>
    private NavigationView? ChevronView() =>
        NavigationView.GetNavigationParent(this) is { IsPaneOpen: true, PaneDisplayMode: NavigationViewPaneDisplayMode.Left } view
            ? view
            : null;

    /// <summary>Opens or closes the child items.</summary>
    /// <param name="navigationView">The view that owns the items.</param>
    private void ToggleChildren(INavigationView navigationView)
    {
        IsExpanded = !IsExpanded;
        UpdateActiveChildExpansion(navigationView);
    }

    /// <summary>Moves the active mark between this item and an active child as the children open or close.</summary>
    /// <param name="navigationView">The view that owns the items.</param>
    private void UpdateActiveChildExpansion(INavigationView navigationView)
    {
        foreach (var menuItem in MenuItems)
        {
            if (menuItem is not INavigationViewItem { IsActive: true })
            {
                continue;
            }

            if (IsExpanded)
            {
                Deactivate(navigationView);
            }
            else
            {
                Activate(navigationView);
            }

            return;
        }
    }

    /// <summary>Updates the child-menu flag and assigns this item as the parent of each navigation child.</summary>
    /// <param name="sender">The changed child-menu collection.</param>
    /// <param name="e">The change notification. The handler reads the current collection.</param>
    private void OnMenuItems_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        SetValue(HasMenuItemsPropertyKey, BooleanBoxes.Of(MenuItems.Count > 0));

        foreach (var candidate in MenuItems)
        {
            if (candidate is INavigationViewItem item)
            {
                item.NavigationViewItemParent = this;
            }
        }

        SubMenuChanged?.Invoke();
    }

    /// <summary>Copies the parent view's pane state and subscribes to future pane changes.</summary>
    private void InitializeNavigationViewEvents()
    {
        _state.Subscriptions?.Dispose();
        _state = _state with { Subscriptions = [] };

        // Unloading clears the children's parent, so set it again.
        foreach (var candidate in MenuItems)
        {
            if (candidate is INavigationViewItem child)
            {
                child.NavigationViewItemParent = this;
            }
        }

        var nav = NavigationView.GetNavigationParent(this);
        if (nav is null)
        {
            return;
        }

        IsPaneOpen = nav.IsPaneOpen;

        _ = Observable
            .FromEventPattern<EventHandler<RoutedEventArgs>, RoutedEventArgs>(
                h => nav.PaneOpened += h,
                h => nav.PaneOpened -= h)
            .Subscribe(_ => IsPaneOpen = true)
            .DisposeWith(_state.Subscriptions);

        _ = Observable
            .FromEventPattern<EventHandler<RoutedEventArgs>, RoutedEventArgs>(
                h => nav.PaneClosed += h,
                h => nav.PaneClosed -= h)
            .Subscribe(_ => IsPaneOpen = false)
            .DisposeWith(_state.Subscriptions);
    }

    /// <summary>Clears the parent and releases pane subscriptions when the item unloads.</summary>
    private void OnReactiveUnloaded()
    {
        NavigationViewItemParent = null;
        _state.Subscriptions?.Dispose();
        _state = _state with { Subscriptions = null };
    }

    /// <summary>Supplies the target host name to view model navigation.</summary>
    /// <param name="name">The host name, or null to pass an empty name to navigation.</param>
    private sealed class NavAdapter(string? name) : IUseNavigation
    {
        /// <summary>Gets the host name forwarded with the navigation request.</summary>
        public string? Name { get; } = name ?? string.Empty;
    }
}
