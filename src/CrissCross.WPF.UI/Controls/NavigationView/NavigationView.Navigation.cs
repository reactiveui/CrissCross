// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using CrissCross.Collections;
#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Resolves destinations and manages the navigation journal and breadcrumb trail.</summary>
/// <seealso cref="System.Windows.Controls.Control" />
/// <seealso cref="INavigationView" />
public partial class NavigationView
{
    /// <summary>The identifiers of visited items in journal order.</summary>
    private readonly List<string> _journal = [];

    /// <summary>Saves breadcrumb paths for destinations that may be revisited through the journal.</summary>
    private readonly Dictionary<INavigationViewItem, List<INavigationViewItem?[]>> _complexNavigationStackHistory = [];

    /// <inheritdoc />
    public virtual bool GoForward()
    {
        PruneJournal();

        // Pruning leaves only pages that still have an item.
        return NavigationJournal.TryMoveForward(_journal, _state.CurrentIndexInJournal, out var nextIndex, out var itemId)
            && NavigateInternal(_pageIdOrTargetTagNavigationViewsDictionary[itemId!], null, false, false, true, nextIndex);
    }

    /// <inheritdoc />
    public virtual bool GoBack()
    {
        PruneJournal();

        if (!NavigationJournal.TryMoveBack(_journal, _state.CurrentIndexInJournal, out var nextIndex, out var itemId))
        {
            return false;
        }

        OnBackRequested();
        return NavigateInternal(_pageIdOrTargetTagNavigationViewsDictionary[itemId!], null, false, true, true, nextIndex);
    }

    /// <inheritdoc />
    public virtual void ClearJournal()
    {
        var index = _state.CurrentIndexInJournal;
        NavigationJournal.Clear(_journal, ref index);
        _state = _state with { CurrentIndexInJournal = index };
        _complexNavigationStackHistory.Clear();
        IsBackEnabled = CanGoBack;
    }

    /// <summary>Saves a path before its final destination so a later visit to that destination can restore it.</summary>
    /// <param name="history">The saved paths of each destination.</param>
    /// <param name="stack">The active path. Its last item is the destination.</param>
    /// <param name="viewItem">The item marking where to start the saved path. If absent, start at the root.</param>
    /// <param name="maxSaved">The most paths kept for one destination. The oldest are dropped.</param>
    internal static void SavePath(
        Dictionary<INavigationViewItem, List<INavigationViewItem?[]>> history,
        IList<INavigationViewItem> stack,
        INavigationViewItem viewItem,
        int maxSaved)
    {
        var lastItem = stack[^1];
        var startIndex = stack.IndexOf(viewItem);

        if (startIndex < 0)
        {
            startIndex = 0;
        }

        // Room for the few paths most destinations are reached by.
        var historyList = DictionaryEntries.GetOrAdd(history, lastItem, static () => [with(capacity: 5)]);

        var path = new INavigationViewItem?[stack.Count - 1 - startIndex];
        for (var i = 0; i < path.Length; i++)
        {
            path[i] = stack[startIndex + i];
        }

        NavigationHistory.Save(historyList, path, maxSaved);
    }

    /// <summary>Creates an item for a page that has no registered destination.</summary>
    /// <param name="pageType">The destination page type.</param>
    /// <param name="addToNavigationStack">True to extend the active breadcrumb trail; false to switch its root.</param>
    /// <param name="dataContext">The optional data context to give the page.</param>
    /// <returns>True if navigation succeeds and the new item is registered; otherwise, false.</returns>
    private bool TryToNavigateWithoutINavigationViewItem(
        Type pageType,
        bool addToNavigationStack,
        object? dataContext = null)
    {
        var navigationViewItem = new NavigationViewItem(pageType);

        if (!NavigateInternal(navigationViewItem, dataContext, addToNavigationStack))
        {
            return false;
        }

        _createdItems.Add(navigationViewItem);
        _pageTypeNavigationViewsDictionary.Add(pageType, navigationViewItem);
        _pageIdOrTargetTagNavigationViewsDictionary.Add(navigationViewItem.Id, navigationViewItem);

        return true;
    }

    /// <summary>Adds a page to the journal and keeps the journal within its limit.</summary>
    /// <param name="pageId">The page navigated to.</param>
    private void RecordInJournal(string pageId)
    {
        var index = _state.CurrentIndexInJournal;
        NavigationJournal.Record(_journal, ref index, pageId);
        _state = _state with { CurrentIndexInJournal = index };

        PruneJournal();

        index = _state.CurrentIndexInJournal;
        NavigationHistory.TrimJournal(_journal, ref index, MaxSavedPaths);
        _state = _state with { CurrentIndexInJournal = index };
    }

    /// <summary>Drops the journal entries whose items have left the view, so going back does not stick on them.</summary>
    private void PruneJournal()
    {
        var index = _state.CurrentIndexInJournal;
        NavigationHistory.Prune(_journal, ref index, _pageIdOrTargetTagNavigationViewsDictionary.ContainsKey);
        _state = _state with { CurrentIndexInJournal = index };
        IsBackEnabled = CanGoBack;
    }

    /// <summary>Opens a destination unless navigation is cancelled or repeats the current item outside the journal.</summary>
    /// <param name="viewItem">The item that identifies the destination page.</param>
    /// <param name="dataContext">The optional data context to give a page that supports it.</param>
    /// <param name="addToNavigationStack">True to extend the breadcrumb trail; false to switch its root.</param>
    /// <param name="isBackwardsNavigated">True to restore a saved trail when revisiting an earlier destination.</param>
    /// <param name="isJournalNavigation">True to move the journal index rather than add a new entry.</param>
    /// <param name="journalIndex">The destination's index when moving within the journal.</param>
    /// <returns>True if the destination was accepted or an existing journal entry was selected; otherwise, false.</returns>
    private bool NavigateInternal(
        INavigationViewItem viewItem,
        object? dataContext = null,
        bool addToNavigationStack = false,
        bool isBackwardsNavigated = false,
        bool isJournalNavigation = false,
        int journalIndex = -1)
    {
        if (_navigationStack.Count > 0 && _navigationStack[^1] == viewItem)
        {
            if (isJournalNavigation)
            {
                AddToJournal(viewItem, true, journalIndex);
                return true;
            }

            return false;
        }

        var pageInstance = GetNavigationItemInstance(viewItem);

        if (OnNavigating(pageInstance))
        {
#if DEBUG
            System.Diagnostics.Debug.WriteLineIf(EnableDebugMessages, "Navigation canceled");
#endif

            return false;
        }

#if DEBUG
        System.Diagnostics.Debug.WriteLineIf(
            EnableDebugMessages,
            $"DEBUG | {viewItem.Id} - "
                + $"{(string.IsNullOrEmpty(viewItem.TargetPageTag) ? "NO_TAG" : viewItem.TargetPageTag)} - "
                + $"{viewItem.TargetPageType} | NAVIGATED");
#endif

        // Wired before the event is raised, so the first navigation selects its item too.
        EnsureViewModelFirstWiring();

        OnNavigated(pageInstance);

        ApplyAttachedProperties(viewItem, pageInstance);
        UpdateContent(pageInstance, dataContext);

        AddToNavigationStack(viewItem, addToNavigationStack, isBackwardsNavigated);
        AddToJournal(viewItem, isJournalNavigation, journalIndex);

        if (_navigationStack.Count == 0 || SelectedItem == _navigationStack[0] || !_navigationStack[0].IsMenuElement)
        {
            return true;
        }

        SelectedItem = _navigationStack[0];
        OnSelectionChanged();

        return true;
    }

    /// <summary>Updates the journal and refreshes the back button state.</summary>
    /// <param name="viewItem">The destination item whose identifier is recorded for a new visit.</param>
    /// <param name="isJournalNavigation">True to select an existing entry rather than record a visit.</param>
    /// <param name="journalIndex">The new position when selecting an existing entry.</param>
    private void AddToJournal(INavigationViewItem viewItem, bool isJournalNavigation, int journalIndex)
    {
        if (isJournalNavigation)
        {
            _state = _state with { CurrentIndexInJournal = journalIndex };
        }
        else
        {
            RecordInJournal(viewItem.Id);
        }

        IsBackEnabled = CanGoBack;

#if DEBUG
        System.Diagnostics.Debug.WriteLineIf(EnableDebugMessages, $"JOURNAL INDEX {_state.CurrentIndexInJournal}");

        System.Diagnostics.Debug.WriteLineIf(
            EnableDebugMessages && _journal.Count > 0,
            $"JOURNAL LAST ELEMENT {_journal[^1]}");
#endif
    }

    /// <summary>Resolves the page from the service provider, page service or cache, in that order.</summary>
    /// <param name="viewItem">The item that specifies the page type and cache policy.</param>
    /// <returns>The page instance for the destination.</returns>
    /// <exception cref="InvalidOperationException">The configured provider or page service returned no page.</exception>
    /// <exception cref="ArgumentNullException">The item has no page type, or the cache returned no page.</exception>
    private object GetNavigationItemInstance(INavigationViewItem viewItem)
    {
        ArgumentExceptionHelper.ThrowIfNull(viewItem.TargetPageType, "viewItem.TargetPageType");
        var targetPageType = viewItem.TargetPageType!;

        if (_state.ServiceProvider is { } serviceProvider)
        {
            return serviceProvider.GetService(targetPageType)
                ?? throw new InvalidOperationException($"{nameof(_state.ServiceProvider.GetService)} returned null");
        }

        return _state.PageService is { } pageService
            ? pageService.GetPage(targetPageType) ?? throw new InvalidOperationException($"{nameof(_state.PageService.GetPage)} returned null")
            : _cache.Remember(targetPageType, viewItem.NavigationCacheMode, CreatePage)!;

        // Without services or a page service the page is built here.
        object CreatePage() => NavigationViewActivator.CreateInstance(targetPageType)!;
    }

    /// <summary>Sets any supplied data context and tells the content presenter to show the page.</summary>
    /// <param name="content">The page or element to display, or null to clear the frame.</param>
    /// <param name="dataContext">The data context for a framework element. Pass null to keep its existing context.</param>
    private void UpdateContent(object? content, object? dataContext = null)
    {
        if (dataContext is not null && content is FrameworkElement frameworkViewContent)
        {
            frameworkViewContent.DataContext = dataContext;
        }

        _ = NavigationViewContentPresenter?.Navigate(content);
    }

    /// <summary>Updates the active breadcrumb path to end at the destination.</summary>
    /// <param name="viewItem">The new destination item.</param>
    /// <param name="addToNavigationStack">True to append an item if missing; false to switch the root if needed.</param>
    /// <param name="isBackwardsNavigated">True to restore the destination's saved path before updating it.</param>
    private void AddToNavigationStack(
        INavigationViewItem viewItem,
        bool addToNavigationStack,
        bool isBackwardsNavigated)
    {
        if (isBackwardsNavigated)
        {
            RecreateNavigationStackFromHistory(viewItem);
        }

        if (addToNavigationStack && !_navigationStack.Contains(viewItem))
        {
            viewItem.Activate(this);
            _navigationStack.Add(viewItem);
        }

        if (!addToNavigationStack)
        {
            UpdateCurrentNavigationStackItem(viewItem);
        }

        ClearNavigationStack(viewItem);
    }

    /// <summary>Switches to a new breadcrumb root while preserving a multi-item path for a later visit.</summary>
    /// <param name="viewItem">The destination to use as root if it is not on the active path.</param>
    private void UpdateCurrentNavigationStackItem(INavigationViewItem viewItem)
    {
        if (_navigationStack.Contains(viewItem))
        {
            return;
        }

        if (_navigationStack.Count > 1)
        {
            SavePath(_complexNavigationStackHistory, _navigationStack, viewItem, MaxSavedPaths);
        }

        if (_navigationStack.Count == 0)
        {
            viewItem.Activate(this);
            _navigationStack.Add(viewItem);
        }
        else
        {
            ReplaceFirstElementInNavigationStack(viewItem);
        }

        ClearNavigationStack(1);
    }

    /// <summary>Restores and removes the latest saved breadcrumb path for the destination.</summary>
    /// <param name="item">The destination whose breadcrumb path is being restored.</param>
    private void RecreateNavigationStackFromHistory(INavigationViewItem item)
    {
        if (!_complexNavigationStackHistory.TryGetValue(item, out var historyList) || historyList.Count == 0)
        {
            return;
        }

        var latestHistory = historyList[^1];
        var startIndex = 0;

        if (latestHistory[0]!.IsMenuElement)
        {
            startIndex = 1;
            ReplaceFirstElementInNavigationStack(latestHistory[0]!);
        }

        for (var i = startIndex; i < latestHistory.Length; i++)
        {
            AddToNavigationStack(latestHistory[i]!, true, false);
        }

        _ = historyList.Remove(latestHistory);
        /*if (historyList.Count == 0)
            _complexNavigationStackHistory.Remove(item);
        */

        AddToNavigationStack(item, true, false);
    }

    /// <summary>Removes the specified breadcrumb item and all items after it.</summary>
    /// <param name="navigationStackItemIndex">The zero-based index at which to start removing items.</param>
    private void ClearNavigationStack(int navigationStackItemIndex)
    {
        var navigationStackCount = _navigationStack.Count;
        var length = navigationStackCount - navigationStackItemIndex;

        if (length == 0)
        {
            return;
        }

        for (var j = navigationStackCount - 1; j >= navigationStackCount - length; j--)
        {
            _ = _navigationStack.Remove(_navigationStack[j]);
        }
    }

    /// <summary>Saves the active path and trims its entries after the destination.</summary>
    /// <param name="item">The last destination to keep on the active path.</param>
    private void ClearNavigationStack(INavigationViewItem item)
    {
        var navigationStackCount = _navigationStack.Count;
        if (navigationStackCount <= 1)
        {
            return;
        }

        var index = _navigationStack.IndexOf(item);
        if (index >= navigationStackCount - 1)
        {
            return;
        }

        SavePath(_complexNavigationStackHistory, _navigationStack, item, MaxSavedPaths);
        index++;
        ClearNavigationStack(index);
    }

    /// <summary>Deactivates the current breadcrumb root and activates its replacement.</summary>
    /// <param name="newItem">The item that becomes the first entry on the path.</param>
    private void ReplaceFirstElementInNavigationStack(INavigationViewItem newItem)
    {
        _navigationStack[0].Deactivate(this);
        _navigationStack[0] = newItem;
        _navigationStack[0].Activate(this);
    }

    /// <summary>Handles frame navigation without capturing a navigation view instance.</summary>
    internal static class NavigationFrameEventHandler
    {
        /// <summary>The one handler added to and removed from a presenter.</summary>
        internal static readonly System.Windows.Navigation.NavigatedEventHandler Handler = OnNavigated;

        /// <summary>Removes the frame journal entry created by content navigation.</summary>
        /// <param name="sender">The event sender.</param>
        /// <param name="e">The navigation event arguments.</param>
        internal static void OnNavigated(object sender, System.Windows.Navigation.NavigationEventArgs e)
        {
            // A frame that is not on screen yet has no journal of its own, and asking it to drop an entry throws.
            if (sender is not System.Windows.Controls.Frame { CanGoBack: true } frame)
            {
                return;
            }

            _ = frame.RemoveBackEntry();
        }
    }
}
