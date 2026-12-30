// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using System.Windows.Input;

using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Displays pages with a header, a destination menu and optional search and breadcrumbs.</summary>
[ToolboxItem(true)]
[System.Drawing.ToolboxBitmap(typeof(NavigationView), "NavigationView.bmp")]
[DebuggerDisplay("{ToString(),nq}")]
public partial class NavigationView : System.Windows.Controls.Control, INavigationView
{
    /// <summary>The attached property that supplies a page title for the navigation item.</summary>
    public static readonly DependencyProperty HeaderContentProperty = DependencyProperty.RegisterAttached(
        "HeaderContent",
        typeof(object),
        typeof(NavigationView),
        new FrameworkPropertyMetadata(null));

    /// <summary>The key used to initialize the read-only main menu collection property.</summary>
    private static readonly DependencyPropertyKey MenuItemsPropertyKey;

    /// <summary>The key used to initialize the read-only footer menu collection property.</summary>
    private static readonly DependencyPropertyKey FooterMenuItemsPropertyKey;

    /// <summary>The page identifier or target tag navigation views dictionary.</summary>
    private readonly Dictionary<string, INavigationViewItem> _pageIdOrTargetTagNavigationViewsDictionary = [];

    /// <summary>The labels available as search suggestions.</summary>
    private readonly ObservableCollection<string> _autoSuggestBoxItems = [];

    /// <summary>The items made for pages that no menu item leads to, which stay when the menus change.</summary>
    private readonly List<NavigationViewItem> _createdItems = [];

    /// <summary>Initializes static members of the <see cref="NavigationView"/> class.</summary>
    static NavigationView()
    {
        MenuItemsPropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(MenuItems),
            typeof(ObservableCollection<object>),
            typeof(NavigationView),
            new(null));
        MenuItemsProperty = MenuItemsPropertyKey.DependencyProperty;

        FooterMenuItemsPropertyKey = DependencyProperty.RegisterReadOnly(
            nameof(FooterMenuItems),
            typeof(ObservableCollection<object>),
            typeof(NavigationView),
            new(null));
        FooterMenuItemsProperty = FooterMenuItemsPropertyKey.DependencyProperty;

        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(NavigationView),
            new FrameworkPropertyMetadata(typeof(NavigationView)));
        MarginProperty.OverrideMetadata(
            typeof(NavigationView),
            new FrameworkPropertyMetadata(new Thickness(0, 0, 0, 0)));
    }

    /// <summary>Initializes a new instance of the <see cref="NavigationView"/> class.</summary>
    public NavigationView()
    {
        BecomeNavigationParent();

        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
        SizeChanged += OnSizeChanged;

        // Initialize MenuItems collection
        var menuItems = new ObservableCollection<object>();
        menuItems.CollectionChanged += OnMenuItems_CollectionChanged;
        SetValue(MenuItemsPropertyKey, menuItems);

        var footerMenuItems = new ObservableCollection<object>();
        footerMenuItems.CollectionChanged += OnMenuItems_CollectionChanged;
        SetValue(FooterMenuItemsPropertyKey, footerMenuItems);
    }

    /// <inheritdoc/>
    public INavigationViewItem? SelectedItem
    {
        get => _state.SelectedItem;
        protected set => _state = _state with { SelectedItem = value };
    }

    /// <summary>Sets the attached header content that navigation can use to label the page.</summary>
    /// <param name="target">The page that supplies the header.</param>
    /// <param name="headerContent">The content to display in its navigation item.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void SetHeaderContent(FrameworkElement target, object headerContent) =>
        target?.SetValue(HeaderContentProperty, headerContent);

    ////internal void ToggleAllExpands()
    ////    // TODO: When shift clicked on navigationviewitem
    /// <summary>Raises the item-invoked event and tries to open the clicked item's page.</summary>
    /// <param name="navigationViewItem">The item the user selected.</param>
    internal void OnNavigationViewItemClick(NavigationViewItem navigationViewItem)
    {
        OnItemInvoked();

        _ = NavigateInternal(navigationViewItem);
    }

    /// <summary>Applies the open or compact visual state in layouts that support both states.</summary>
    /// <param name="navigationView">The view whose pane state controls the visual state.</param>
    protected static void UpdateVisualState(NavigationView navigationView)
    {
        // Skip display modes that don't have multiple states
        if (
            navigationView is null
            || navigationView.PaneDisplayMode
                is NavigationViewPaneDisplayMode.LeftFluent
                    or NavigationViewPaneDisplayMode.Top
                    or NavigationViewPaneDisplayMode.Bottom)
        {
            return;
        }

        _ = VisualStateManager.GoToState(navigationView, navigationView.IsPaneOpen ? "PaneOpen" : "PaneCompact", true);
    }

    /// <inheritdoc />
    protected override void OnInitialized(EventArgs e)
    {
        base.OnInitialized(e);

        _navigationStack.CollectionChanged += NavigationStackOnCollectionChanged;

        InvalidateArrange();
        InvalidateVisual();
        UpdateLayout();

        UpdateAutoSuggestBoxSuggestions();

        AddItemsToDictionaries();
    }

    /// <summary>Detaches event handlers and clears destination lookups and history when the view unloads.</summary>
    /// <param name="sender">The view leaving the visual tree.</param>
    /// <param name="e">The unload event data.</param>
    protected virtual void OnUnloaded(object sender, RoutedEventArgs e)
    {
        // Do not remove Loaded handler so re-load works after reattachment
        Unloaded -= OnUnloaded;
        SizeChanged -= OnSizeChanged;

        _navigationStack.CollectionChanged -= NavigationStackOnCollectionChanged;

        if (MenuItems is ObservableCollection<object> mi)
        {
            mi.CollectionChanged -= OnMenuItems_CollectionChanged;
        }

        if (FooterMenuItems is ObservableCollection<object> fmi)
        {
            fmi.CollectionChanged -= OnMenuItems_CollectionChanged;
        }

        _pageIdOrTargetTagNavigationViewsDictionary.Clear();
        _pageTypeNavigationViewsDictionary.Clear();
        _createdItems.Clear();

        ClearJournal();

        if (AutoSuggestBox is not null)
        {
            AutoSuggestBox.SuggestionChosen -= AutoSuggestBoxOnSuggestionChosen;
            AutoSuggestBox.QuerySubmitted -= AutoSuggestBoxOnQuerySubmitted;
        }

        if (BreadcrumbBar is { } breadcrumbBar)
        {
            breadcrumbBar.ItemClicked -= BreadcrumbBarOnItemClicked;
        }

        DetachTemplateButtons();
    }

    /// <summary>Attempts back navigation when the first side mouse button is pressed.</summary>
    /// <param name="e">The mouse event marked handled for that button.</param>
    protected override void OnMouseDown(MouseButtonEventArgs e)
    {
        // Back button
        if (e?.ChangedButton is MouseButton.XButton1)
        {
            _ = GoBack();
            e.Handled = true;
        }

        base.OnMouseDown(e);
    }

    /// <summary>Toggles the pane and tries to focus the search box.</summary>
    /// <param name="sender">The search symbol button.</param>
    /// <param name="e">The click event data.</param>
    protected virtual void AutoSuggestBoxSymbolButtonOnClick(object sender, RoutedEventArgs e)
    {
        IsPaneOpen = !IsPaneOpen;
        AutoSuggestBox?.Focus();
    }

    /// <summary>Hides the back and pane toggle buttons in the left fluent layout.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The pane display mode is not supported.</exception>
    protected virtual void OnPaneDisplayModeChanged()
    {
        if (PaneDisplayMode == NavigationViewPaneDisplayMode.LeftFluent)
        {
            IsBackButtonVisible = NavigationViewBackButtonVisible.Collapsed;
            IsPaneToggleVisible = false;
            return;
        }

        if (PaneDisplayMode is NavigationViewPaneDisplayMode.Left
            or NavigationViewPaneDisplayMode.LeftMinimal
            or NavigationViewPaneDisplayMode.Top
            or NavigationViewPaneDisplayMode.Bottom)
        {
            return;
        }

        throw new ArgumentOutOfRangeException(nameof(PaneDisplayMode), PaneDisplayMode, null);
    }

    /// <summary>Registers menu items and their descendants by identifier, tag and page type without replacing existing keys.</summary>
    /// <param name="list">The menu items to register.</param>
    protected virtual void AddItemsToDictionaries(IEnumerable list)
    {
        if (list is null)
        {
            return;
        }

        foreach (var candidate in list)
        {
            if (candidate is not NavigationViewItem singleNavigationViewItem)
            {
                continue;
            }

            _ = _pageIdOrTargetTagNavigationViewsDictionary.TryAdd(singleNavigationViewItem.Id, singleNavigationViewItem);

            _ = _pageIdOrTargetTagNavigationViewsDictionary.TryAdd(
                    singleNavigationViewItem.TargetPageTag,
                    singleNavigationViewItem);

            if (
                singleNavigationViewItem.TargetPageType is not null
                && !_pageTypeNavigationViewsDictionary.ContainsKey(singleNavigationViewItem.TargetPageType))
            {
                _pageTypeNavigationViewsDictionary.Add(
                    singleNavigationViewItem.TargetPageType,
                    singleNavigationViewItem);
            }

            singleNavigationViewItem.IsMenuElement = true;
            singleNavigationViewItem.SubMenuChanged = RefreshDestinations;

            if (singleNavigationViewItem.HasMenuItems)
            {
                AddItemsToDictionaries(singleNavigationViewItem.MenuItems);
            }
        }
    }

    /// <summary>Adds nonblank labels for menu items with page types, including descendants.</summary>
    /// <param name="list">The menu items to search for labels.</param>
    protected virtual void AddItemsToAutoSuggestBoxItems(IEnumerable list)
    {
        if (list is null)
        {
            return;
        }

        foreach (var candidate in list)
        {
            if (candidate is not NavigationViewItem singleNavigationViewItem)
            {
                continue;
            }

            if (
                singleNavigationViewItem is { Content: string content, TargetPageType: { } }
                && !string.IsNullOrWhiteSpace(content))
            {
                _autoSuggestBoxItems.Add(content);
            }

            if (singleNavigationViewItem.HasMenuItems)
            {
                AddItemsToAutoSuggestBoxItems(singleNavigationViewItem.MenuItems);
            }
        }
    }

    /// <summary>Finds the first menu item with the selected label, tries to open its page and focuses the item.</summary>
    /// <param name="list">The menu items to search, including their descendants.</param>
    /// <param name="selectedSuggestBoxItem">The exact label of the selected suggestion.</param>
    /// <returns>True if a matching item was found, even if navigation was cancelled; otherwise, false.</returns>
    protected virtual bool NavigateToMenuItemFromAutoSuggestBox(IEnumerable list, string selectedSuggestBoxItem)
    {
        if (list is null)
        {
            return false;
        }

        foreach (var candidate in list)
        {
            if (candidate is not NavigationViewItem singleNavigationViewItem)
            {
                continue;
            }

            if (singleNavigationViewItem.Content is string content && content == selectedSuggestBoxItem)
            {
                _ = NavigateInternal(singleNavigationViewItem);
                singleNavigationViewItem.BringIntoView();
                _ = singleNavigationViewItem.Focus(); // TODO: Element or content?

                return true;
            }

            if (NavigateToMenuItemFromAutoSuggestBox(singleNavigationViewItem.MenuItems, selectedSuggestBoxItem))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Applies the view's non-null item template to navigation items in the list.</summary>
    /// <param name="list">The items to check for a template update.</param>
    protected virtual void UpdateMenuItemsTemplate(IList list)
    {
        if (list is null)
        {
            return;
        }

        for (var i = 0; i < list.Count; i++)
        {
            var singleMenuItem = list[i];

            if (singleMenuItem is not NavigationViewItem singleNavigationViewItem)
            {
                continue;
            }

            if (ItemTemplate is not null && singleNavigationViewItem.Template != ItemTemplate)
            {
                singleNavigationViewItem.Template = ItemTemplate;
            }
        }
    }

    /// <summary>Closes the item menus when the pane closes and preserves the current destination or its parent as active.</summary>
    protected virtual void CloseNavigationViewItemMenus()
    {
        if (_journal.Count == 0 || IsPaneOpen)
        {
            return;
        }

        DeactivateMenuItems(MenuItems);
        DeactivateMenuItems(FooterMenuItems);

        // The page on show may belong to an item that has since left the menus.
        if (!_pageIdOrTargetTagNavigationViewsDictionary.TryGetValue(_journal[_state.CurrentIndexInJournal], out var currentItem))
        {
            return;
        }

        if (currentItem.NavigationViewItemParent is null)
        {
            currentItem.Activate(this);
            return;
        }

        currentItem.Deactivate(this);
        currentItem.NavigationViewItemParent.Activate(this);
    }

    /// <summary>Clears the active state of the navigation items in the list.</summary>
    /// <param name="list">The items to deactivate.</param>
    protected void DeactivateMenuItems(IEnumerable list)
    {
        if (list is null)
        {
            return;
        }

        foreach (var item in list)
        {
            if (item is NavigationViewItem singleNavigationViewItem)
            {
                singleNavigationViewItem.Deactivate(this);
            }
        }
    }

    /// <summary>Lists the navigation items in a menu and under it.</summary>
    /// <param name="list">The menu.</param>
    /// <param name="found">Receives the items.</param>
    private static void CollectItems(IEnumerable list, HashSet<INavigationViewItem> found)
    {
        foreach (var candidate in list)
        {
            if (candidate is not NavigationViewItem item)
            {
                continue;
            }

            _ = found.Add(item);
            CollectItems(item.MenuItems, found);
        }
    }

    /// <summary>Reads the menus again after items left them, and forgets everything that led to those items.</summary>
    private void RefreshDestinations()
    {
        HashSet<INavigationViewItem> gone =
        [
            .. _pageIdOrTargetTagNavigationViewsDictionary.Values,
            .. _pageTypeNavigationViewsDictionary.Values,
        ];
        HashSet<INavigationViewItem> present = [.. _createdItems];
        CollectItems(MenuItems, present);
        CollectItems(FooterMenuItems, present);
        gone.ExceptWith(present);

        _pageIdOrTargetTagNavigationViewsDictionary.Clear();
        _pageTypeNavigationViewsDictionary.Clear();
        AddItemsToDictionaries();
        foreach (var item in _createdItems)
        {
            _ = _pageIdOrTargetTagNavigationViewsDictionary.TryAdd(item.Id, item);
            _ = _pageTypeNavigationViewsDictionary.TryAdd(item.TargetPageType!, item);
        }

        if (gone.Count > 0)
        {
            Forget(gone);
        }

        UpdateAutoSuggestBoxSuggestions();
    }

    /// <summary>Removes items that left the menus from the breadcrumb path, the saved paths and the selection.</summary>
    /// <param name="gone">The items.</param>
    private void Forget(HashSet<INavigationViewItem> gone)
    {
        foreach (var item in gone)
        {
            _ = _complexNavigationStackHistory.Remove(item);
            if (item is NavigationViewItem removed)
            {
                removed.SubMenuChanged = null;
            }
        }

        foreach (var saved in _complexNavigationStackHistory.Values)
        {
            _ = saved.RemoveAll(path => Array.Exists(path, step => gone.Contains(step!)));
        }

        var first = 0;
        while (first < _navigationStack.Count && !gone.Contains(_navigationStack[first]))
        {
            first++;
        }

        // Everything after a removed step was reached through it.
        for (var i = _navigationStack.Count - 1; i >= first; i--)
        {
            _navigationStack[i].Deactivate(this);
            _navigationStack.RemoveAt(i);
        }

        if (SelectedItem is null || !gone.Contains(SelectedItem))
        {
            return;
        }

        SelectedItem = null;
        OnSelectionChanged();
    }

    /// <summary>Reattaches everything unloading removed and refreshes the pane's visual state.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="e">The event arguments.</param>
    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        // ensure handlers are attached when reloaded
        Unloaded -= OnUnloaded;
        Unloaded += OnUnloaded;
        SizeChanged -= OnSizeChanged;
        SizeChanged += OnSizeChanged;
        if (MenuItems is ObservableCollection<object> mi)
        {
            mi.CollectionChanged -= OnMenuItems_CollectionChanged;
            mi.CollectionChanged += OnMenuItems_CollectionChanged;
        }

        if (FooterMenuItems is ObservableCollection<object> fmi)
        {
            fmi.CollectionChanged -= OnMenuItems_CollectionChanged;
            fmi.CollectionChanged += OnMenuItems_CollectionChanged;
        }

        _navigationStack.CollectionChanged -= NavigationStackOnCollectionChanged;
        _navigationStack.CollectionChanged += NavigationStackOnCollectionChanged;

        // Unloading empties the destination lookups, so the menus are read again.
        AddItemsToDictionaries();

        if (AutoSuggestBox is { } autoSuggestBox)
        {
            autoSuggestBox.SuggestionChosen -= AutoSuggestBoxOnSuggestionChosen;
            autoSuggestBox.SuggestionChosen += AutoSuggestBoxOnSuggestionChosen;
            autoSuggestBox.QuerySubmitted -= AutoSuggestBoxOnQuerySubmitted;
            autoSuggestBox.QuerySubmitted += AutoSuggestBoxOnQuerySubmitted;
        }

        if (BreadcrumbBar is { } breadcrumbBar)
        {
            breadcrumbBar.ItemClicked -= BreadcrumbBarOnItemClicked;
            breadcrumbBar.ItemClicked += BreadcrumbBarOnItemClicked;
        }

        AttachTemplateButtons();
        UpdateVisualState((NavigationView)sender);
    }

    /// <summary>Rebuilds the suggestion list from the menus when the view has a search box.</summary>
    private void UpdateAutoSuggestBoxSuggestions()
    {
        if (AutoSuggestBox is null)
        {
            return;
        }

        _autoSuggestBoxItems.Clear();

        AddItemsToAutoSuggestBoxItems();
    }

    /// <summary>Navigate to the page after its name is selected in <see cref="AutoSuggestBox"/>.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="args">The event arguments.</param>
    private void AutoSuggestBoxOnSuggestionChosen(object? sender, AutoSuggestBoxSuggestionChosenEventArgs args)
    {
        if (sender is not AutoSuggestBox autoSuggestBox || autoSuggestBox.IsSuggestionListOpen)
        {
            return;
        }

        if (args.SelectedItem is not string selectedSuggestBoxItem)
        {
            return;
        }

        if (NavigateToMenuItemFromAutoSuggestBox(MenuItems, selectedSuggestBoxItem))
        {
            return;
        }

        _ = NavigateToMenuItemFromAutoSuggestBox(FooterMenuItems, selectedSuggestBoxItem);
    }

    /// <summary>Tries to open the first suggestion that contains every query word, ignoring case.</summary>
    /// <param name="sender">The search box that raised the event.</param>
    /// <param name="args">The submitted query text.</param>
    private void AutoSuggestBoxOnQuerySubmitted(object? sender, AutoSuggestBoxQuerySubmittedEventArgs args)
    {
        if (NavigationSuggestions.FindBest(_autoSuggestBoxItems, args.QueryText) is not { } element)
        {
            return;
        }

        if (NavigateToMenuItemFromAutoSuggestBox(MenuItems, element))
        {
            return;
        }

        _ = NavigateToMenuItemFromAutoSuggestBox(FooterMenuItems, element);
    }

    /// <summary>Mirrors additions, removals and root replacement in the breadcrumb list.</summary>
    /// <param name="sender">The active path collection.</param>
    /// <param name="e">The change to mirror.</param>
    [DebuggerStepThrough]
    private void NavigationStackOnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == NotifyCollectionChangedAction.Add)
        {
            _breadcrumbBarItems.Add(new((INavigationViewItem)e.NewItems![0]!));
            return;
        }

        if (e.Action == NotifyCollectionChangedAction.Remove)
        {
            _breadcrumbBarItems.RemoveAt(e.OldStartingIndex);
            return;
        }

        // The path is never reordered or cleared, so the change left is a new first step.
        _breadcrumbBarItems[0] = new((INavigationViewItem)e.NewItems![0]!);
    }
}
