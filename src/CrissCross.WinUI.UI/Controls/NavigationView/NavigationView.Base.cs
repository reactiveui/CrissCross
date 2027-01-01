// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Diagnostics.CodeAnalysis;
using CrissCross.ControlRules;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media.Animation;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Displays pages with a header, a destination menu and optional search and breadcrumbs.</summary>
[DebuggerDisplay("NavigationView: {SelectedItem}")]
[Microsoft.UI.Xaml.Data.Bindable]
public partial class NavigationView : Microsoft.UI.Xaml.Controls.Control, INavigationView
{
    /// <summary>The attached property that supplies a page title for the navigation item.</summary>
    public static readonly DependencyProperty HeaderContentProperty = DependencyProperty.RegisterAttached(
        "HeaderContent",
        typeof(object),
        typeof(NavigationView),
        new(null));

    /// <summary>The length of the animation that opens or closes the pane, in milliseconds.</summary>
    private const double PaneAnimationMilliseconds = 160D;

    /// <summary>The smallest change of the pane width that is animated.</summary>
    private const double MinimumPaneChange = 0.5D;

    /// <summary>The key of the view template that the left layouts share.</summary>
    private const string LeftTemplateKey = "LeftNavigationViewTemplate";

    /// <summary>The menu items by identifier and by tag.</summary>
    private readonly Dictionary<string, INavigationViewItem> _pageIdOrTargetTagNavigationViewsDictionary =
        [with(StringComparer.Ordinal)];

    /// <summary>The values that the display mode gave to properties without a value of their own.</summary>
    private readonly Dictionary<DependencyProperty, object> _displayModeValues = [];

    /// <summary>Initializes a new instance of the <see cref="NavigationView"/> class.</summary>
    public NavigationView()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(NavigationView));
        SetValue(MenuItemsProperty, _menuItems);
        SetValue(FooterMenuItemsProperty, _footerMenuItems);
        _menuItems.CollectionChanged += OnMenuItems_CollectionChanged;
        _footerMenuItems.CollectionChanged += OnMenuItems_CollectionChanged;
        _navigationStack.CollectionChanged += NavigationStackOnCollectionChanged;

        Loaded += OnLoaded;
        Unloaded += UnloadedEvents.Create<NavigationView>(static view => view.OnUnloaded(view, new()));
        SizeChanged += OnSizeChanged;
    }

    /// <inheritdoc/>
    public INavigationViewItem? SelectedItem { get; protected set; }

    /// <summary>Sets the attached header content that navigation can use to label the page.</summary>
    /// <param name="target">The page that supplies the header.</param>
    /// <param name="headerContent">The content to display in its navigation item.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void SetHeaderContent(FrameworkElement target, object? headerContent) =>
        target?.SetValue(HeaderContentProperty, headerContent);

    /// <summary>Replaces the entries of a menu with those of a source.</summary>
    /// <param name="items">The menu.</param>
    /// <param name="source">A collection, a single item or null.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ReplaceItems(IList items, object? source) => ListContents.Replace(items, source);

    /// <summary>Gets the pane width for a display mode.</summary>
    /// <param name="mode">The display mode.</param>
    /// <param name="isPaneOpen">True if the pane is open.</param>
    /// <param name="openLength">The width of the open pane.</param>
    /// <param name="compactLength">The width of the compact pane.</param>
    /// <returns>The width, or <see cref="double.NaN"/> for a pane that fits its content.</returns>
    internal static double GetPaneWidth(
        NavigationViewPaneDisplayMode mode,
        bool isPaneOpen,
        double openLength,
        double compactLength) => mode switch
        {
            NavigationViewPaneDisplayMode.Top or NavigationViewPaneDisplayMode.Bottom => double.NaN,
            NavigationViewPaneDisplayMode.LeftFluent => openLength,
            _ => isPaneOpen ? openLength : compactLength,
        };

    /// <summary>Gets the resource keys of the templates for a display mode.</summary>
    /// <param name="mode">The display mode.</param>
    /// <returns>The key of the view template and the key of the item template.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The mode is not supported.</exception>
    internal static NavigationTemplateKeys GetTemplateKeys(NavigationViewPaneDisplayMode mode) => mode switch
    {
        NavigationViewPaneDisplayMode.Left => new(LeftTemplateKey, "LeftCompactNavigationViewItemTemplate"),
        NavigationViewPaneDisplayMode.LeftMinimal => new(LeftTemplateKey, "LeftMinimalCompactNavigationViewItemTemplate"),
        NavigationViewPaneDisplayMode.LeftFluent => new(LeftTemplateKey, "LeftFluentNavigationViewItemTemplate"),
        NavigationViewPaneDisplayMode.Top => new("TopNavigationViewTemplate", "TopCompactNavigationViewItemTemplate"),
        NavigationViewPaneDisplayMode.Bottom => new("BottomNavigationViewTemplate", "BottomCompactNavigationViewItemTemplate"),
        _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, null),
    };

    /// <summary>Raises the item-invoked event and opens the clicked item's view model or page.</summary>
    /// <param name="navigationViewItem">The item the user selected.</param>
    internal void OnNavigationViewItemClick(NavigationViewItem navigationViewItem)
    {
        OnItemInvoked();

        if (TryNavigateToViewModel(navigationViewItem) || navigationViewItem.TargetPageType is null)
        {
            return;
        }

        _ = NavigateInternal(navigationViewItem);
    }

    /// <summary>Registers the items of a changed menu and refreshes the search suggestions.</summary>
    /// <param name="e">The change of a menu of this view or of one of its items.</param>
    internal void OnMenuChanged(NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == NotifyCollectionChangedAction.Add && e.NewItems is not null)
        {
            AddItemsToDictionaries(e.NewItems);
        }
        else
        {
            RemoveMissingItemsFromDictionaries();
            AddItemsToDictionaries();
        }

        UpdateAutoSuggestBoxSuggestions();
    }

    /// <summary>Attempts back navigation when the first side mouse button is pressed.</summary>
    /// <param name="isBackButtonPressed">True if the first side button is pressed.</param>
    /// <returns>True if the press asked to go back, whether or not there was a page to go back to.</returns>
    internal bool HandlePointerPress(bool isBackButtonPressed)
    {
        if (!isBackButtonPressed)
        {
            return false;
        }

        _ = GoBack();
        return true;
    }

    /// <summary>Applies the open or compact visual state in layouts that support both states.</summary>
    /// <param name="navigationView">The view whose pane state controls the visual state.</param>
    protected static void UpdateVisualState(NavigationView navigationView)
    {
        if (navigationView is null)
        {
            return;
        }

        var isOpen = navigationView.PaneDisplayMode == NavigationViewPaneDisplayMode.LeftFluent || navigationView.IsPaneOpen;
        _ = VisualStateManager.GoToState(navigationView, isOpen ? "PaneOpen" : "PaneCompact", true);
        _ = VisualStateManager.GoToState(navigationView, GetSearchState(navigationView.AutoSuggestBox is not null, isOpen), true);
    }

    /// <summary>Disconnects the search box and the breadcrumb bar while the view is not loaded.</summary>
    /// <param name="sender">The view leaving the visual tree.</param>
    /// <param name="e">The unload event data.</param>
    /// <remarks>The view keeps its menus, page and history, because it can load again.</remarks>
    protected virtual void OnUnloaded(object sender, RoutedEventArgs e)
    {
        DisconnectSearchBox();
        DisconnectBreadcrumbBar();
    }

    /// <summary>Attempts back navigation when the first side mouse button is pressed.</summary>
    /// <param name="e">The pointer event, marked handled for that button.</param>
    [ExcludeFromCodeCoverage]
    protected override void OnPointerPressed(PointerRoutedEventArgs e)
    {
        ArgumentExceptionHelper.ThrowIfNull(e);
        e.Handled |= HandlePointerPress(e.GetCurrentPoint(this).Properties.IsXButton1Pressed);
        base.OnPointerPressed(e);
    }

    /// <summary>Hides the back and pane toggle buttons in the left fluent layout.</summary>
    protected virtual void OnPaneDisplayModeChanged()
    {
        if (PaneDisplayMode != NavigationViewPaneDisplayMode.LeftFluent)
        {
            return;
        }

        IsBackButtonVisible = NavigationViewBackButtonVisible.Collapsed;
        IsPaneToggleVisible = false;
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
            if (candidate is not NavigationViewItem item)
            {
                continue;
            }

            item.ParentView = this;
            item.IsPaneOpen = IsPaneOpen;
            item.IsMenuElement = true;
            item.EnsureTargetPageTag();

            _ = _pageIdOrTargetTagNavigationViewsDictionary.TryAdd(item.Id, item);
            if (!string.IsNullOrEmpty(item.TargetPageTag))
            {
                _ = _pageIdOrTargetTagNavigationViewsDictionary.TryAdd(item.TargetPageTag, item);
            }

            if (item.TargetPageType is { } pageType)
            {
                _ = _pageTypeNavigationViewsDictionary.TryAdd(pageType, item);
            }

            AddItemsToDictionaries(item.MenuItems);
        }
    }

    /// <summary>Applies the view's non-null item template to navigation items in the list.</summary>
    /// <param name="list">The items to check for a template update.</param>
    protected virtual void UpdateMenuItemsTemplate(IList list)
    {
        if (list is null || ItemTemplate is not { } template)
        {
            return;
        }

        for (var index = 0; index < list.Count; index++)
        {
            var candidate = list[index];
            if (candidate is NavigationViewItem item && item.Template != template)
            {
                item.Template = template;
            }
        }
    }

    /// <summary>Closes the item menus with the pane and shows the current destination, or its parent, as active.</summary>
    protected virtual void CloseNavigationViewItemMenus()
    {
        DeactivateMenuItems(MenuItems);
        DeactivateMenuItems(FooterMenuItems);

        if (_state.CurrentIndexInJournal < 0
            || !_pageIdOrTargetTagNavigationViewsDictionary.TryGetValue(_journal[_state.CurrentIndexInJournal], out var currentItem))
        {
            return;
        }

        currentItem.Activate(this);
        if (IsPaneOpen || currentItem.NavigationViewItemParent is not { } parent)
        {
            return;
        }

        currentItem.Deactivate(this);
        parent.Activate(this);
    }

    /// <summary>Clears the active state of the navigation items in the list and their descendants.</summary>
    /// <param name="list">The items to deactivate.</param>
    protected void DeactivateMenuItems(IEnumerable list)
    {
        if (list is null)
        {
            return;
        }

        foreach (var candidate in list)
        {
            if (candidate is not NavigationViewItem item)
            {
                continue;
            }

            DeactivateMenuItems(item.MenuItems);
            item.Deactivate(this);
        }
    }

    /// <summary>Gets the state of the search box and of the button that replaces it.</summary>
    /// <param name="hasSearchBox">True if the view has a search box.</param>
    /// <param name="isPaneOpen">True if the pane has room for the box.</param>
    /// <returns>The state name.</returns>
    private static string GetSearchState(bool hasSearchBox, bool isPaneOpen)
    {
        if (!hasSearchBox)
        {
            return "NoSearch";
        }

        return isPaneOpen ? "SearchBox" : "SearchButton";
    }

    /// <summary>Connects the search box and the breadcrumb bar and refreshes the menus.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="e">The event arguments.</param>
    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        // The tags of items can change after they join a menu.
        AddItemsToDictionaries();
        ConnectSearchBox();
        ConnectBreadcrumbBar();
        UpdateVisualState(this);
    }

    /// <summary>Forgets the items that are no longer in a menu, so that menus which are rebuilt do not add up.</summary>
    private void RemoveMissingItemsFromDictionaries()
    {
        HashSet<INavigationViewItem> currentItems = [.. EnumerateAllItems()];
        HashSet<INavigationViewItem> gone = [];
        foreach (var (pageType, item) in _pageTypeNavigationViewsDictionary)
        {
            if (!item.IsMenuElement || currentItems.Contains(item))
            {
                continue;
            }

            _ = gone.Add(item);
            _ = _pageTypeNavigationViewsDictionary.Remove(pageType);
        }

        foreach (var (key, item) in _pageIdOrTargetTagNavigationViewsDictionary)
        {
            if (!item.IsMenuElement || currentItems.Contains(item))
            {
                continue;
            }

            _ = gone.Add(item);
            _ = _pageIdOrTargetTagNavigationViewsDictionary.Remove(key);
        }

        if (gone.Count == 0)
        {
            return;
        }

        Forget(gone);
    }

    /// <summary>Drops the history, the breadcrumbs, the journal entries and the selection of removed items.</summary>
    /// <param name="gone">The removed items.</param>
    private void Forget(HashSet<INavigationViewItem> gone)
    {
        foreach (var item in gone)
        {
            _ = _complexNavigationStackHistory.Remove(item);
        }

        foreach (var saved in _complexNavigationStackHistory.Values)
        {
            _ = saved.RemoveAll(path => Array.Exists(path, gone.Contains));
        }

        var first = 0;
        while (first < _navigationStack.Count && !gone.Contains(_navigationStack[first]))
        {
            first++;
        }

        // Everything after a removed step was reached through it.
        TrimNavigationStack(first);
        PruneJournal();

        if (SelectedItem is null || !gone.Contains(SelectedItem))
        {
            return;
        }

        SelectedItem = null;
        OnSelectionChanged();
    }

    /// <summary>Applies the templates and the pane width of the current display mode.</summary>
    private void ApplyPaneDisplayMode()
    {
        var (templateKey, itemTemplateKey) = GetTemplateKeys(PaneDisplayMode);
        var template = ThemeResources.Find(this, templateKey);
        var itemTemplate = ThemeResources.Find(this, itemTemplateKey);

        ReleaseReplacedTemplates(
            template is not null && !Equals(template, Template) && UsesDisplayModeValue(TemplateProperty),
            itemTemplate is not null && !Equals(itemTemplate, ItemTemplate) && UsesDisplayModeValue(ItemTemplateProperty));

        SetDisplayModeValue(TemplateProperty, template);
        SetDisplayModeValue(ItemTemplateProperty, itemTemplate);
        SetDisplayModeValue(
            OpenPaneLengthProperty,
            PaneDisplayMode == NavigationViewPaneDisplayMode.LeftFluent ? double.NaN : null);
    }

    /// <summary>Takes the shared elements out of the templates that are about to be replaced.</summary>
    /// <param name="releaseView">True if the view gets another template.</param>
    /// <param name="releaseItems">True if the menu items get another template.</param>
    private void ReleaseReplacedTemplates(bool releaseView, bool releaseItems)
    {
        if (!IsLoaded || (!releaseView && !releaseItems))
        {
            return;
        }

        if (releaseItems)
        {
            foreach (var candidate in EnumerateAllItems())
            {
                if (candidate is NavigationViewItem { NavigationViewItemParent: null } item)
                {
                    item.ReleaseTemplate();
                }
            }
        }

        if (releaseView)
        {
            ReleaseTemplate();
        }

        // The panels of the menus let go of their items during layout.
        UpdateLayout();
    }

    /// <summary>Checks whether the application left a property to the display mode.</summary>
    /// <param name="property">The property.</param>
    /// <returns>True if the property has no value of its own.</returns>
    private bool UsesDisplayModeValue(DependencyProperty property)
    {
        var localValue = ReadLocalValue(property);
        return localValue == DependencyProperty.UnsetValue
            || (_displayModeValues.TryGetValue(property, out var lastValue) && Equals(localValue, lastValue));
    }

    /// <summary>Gives a property the value of the display mode, unless the application set its own value.</summary>
    /// <param name="property">The property.</param>
    /// <param name="value">The value, or null to return to the value of the style.</param>
    private void SetDisplayModeValue(DependencyProperty property, object? value)
    {
        if (!UsesDisplayModeValue(property))
        {
            return;
        }

        if (value is null)
        {
            _ = _displayModeValues.Remove(property);
            ClearValue(property);
            return;
        }

        _displayModeValues[property] = value;
        SetValue(property, value);
    }

    /// <summary>Resizes the pane for its open or compact state.</summary>
    /// <param name="animate">True to animate the change.</param>
    private void UpdatePaneWidth(bool animate)
    {
        if (_state.PaneGrid is not { } pane)
        {
            return;
        }

        var width = GetPaneWidth(PaneDisplayMode, IsPaneOpen, OpenPaneLength, CompactPaneLength);
        var oldWidth = pane.ActualWidth;
        pane.Width = width;
        if (!animate || double.IsNaN(width) || oldWidth <= 0D || Math.Abs(oldWidth - width) < MinimumPaneChange)
        {
            return;
        }

        var animation = new DoubleAnimation
        {
            From = oldWidth,
            To = width,
            Duration = new(TimeSpan.FromMilliseconds(PaneAnimationMilliseconds)),
            EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseInOut },
            EnableDependentAnimation = true,
            FillBehavior = FillBehavior.Stop,
        };
        Storyboard.SetTarget(animation, pane);
        Storyboard.SetTargetProperty(animation, nameof(Width));
        var storyboard = new Storyboard();
        storyboard.Children.Add(animation);
        storyboard.Begin();
    }

    /// <summary>Shows or hides the toggle button and its title. The title needs an open pane.</summary>
    private void UpdateToggleButton()
    {
        if (ToggleButton is not { } toggleButton)
        {
            return;
        }

        toggleButton.Visibility = IsPaneToggleVisible ? Visibility.Visible : Visibility.Collapsed;
        toggleButton.Content = IsPaneOpen ? PaneTitle : null;
        toggleButton.HorizontalAlignment = PaneTitle is null ? HorizontalAlignment.Left : HorizontalAlignment.Stretch;
    }

    /// <summary>Tells every menu item whether the pane shows its label.</summary>
    private void UpdateItemPaneState()
    {
        foreach (var candidate in EnumerateAllItems())
        {
            if (candidate is NavigationViewItem item)
            {
                item.IsPaneOpen = IsPaneOpen;
            }
        }
    }

    /// <summary>Mirrors additions, removals and root replacement in the breadcrumb list.</summary>
    /// <param name="sender">The active path collection.</param>
    /// <param name="e">The change to mirror. The path is never moved or cleared as a whole.</param>
    private void NavigationStackOnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        switch (e.Action)
        {
            case NotifyCollectionChangedAction.Add:
            {
                _breadcrumbBarItems.Add(new((INavigationViewItem)e.NewItems![0]!));
                break;
            }

            case NotifyCollectionChangedAction.Remove:
            {
                _breadcrumbBarItems.RemoveAt(e.OldStartingIndex);
                break;
            }

            default:
            {
                _breadcrumbBarItems[e.NewStartingIndex] = new((INavigationViewItem)e.NewItems![0]!);
                break;
            }
        }
    }
}
