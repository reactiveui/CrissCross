// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
using System.Runtime.CompilerServices;

namespace CrissCross.Reactive.WPF.UI.Controls;
#else
using System.Runtime.CompilerServices;

namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
public partial class NavigationView
{
    /// <summary>The active path shown in the breadcrumb trail.</summary>
    private readonly ObservableCollection<INavigationViewItem> _navigationStack = [];

    /// <summary>Reuses page instances when no service creates them and the item permits caching.</summary>
    private readonly NavigationCache _cache = new();

    /// <inheritdoc />
    public bool CanGoBack => NavigationJournal.CanGoBack(_journal, _state.CurrentIndexInJournal);

    /// <inheritdoc />
    public bool CanGoForward => NavigationJournal.CanGoForward(_journal, _state.CurrentIndexInJournal);

    /// <inheritdoc />
    public void SetPageService(IPageService pageService) => _state = _state with { PageService = pageService };

    /// <inheritdoc />
    public void SetServiceProvider(IServiceProvider serviceProvider) => _state = _state with { ServiceProvider = serviceProvider };

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Navigate(Type pageType) => Navigate(pageType, null);

    /// <inheritdoc />
    public virtual bool Navigate(Type pageType, object? dataContext) => !_pageTypeNavigationViewsDictionary.TryGetValue(pageType, out var navigationViewItem)
        ? TryToNavigateWithoutINavigationViewItem(pageType, false, dataContext)
        : NavigateInternal(navigationViewItem, dataContext);

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Navigate(string pageIdOrTargetTag) => Navigate(pageIdOrTargetTag, null);

    /// <inheritdoc />
    public virtual bool Navigate(string pageIdOrTargetTag, object? dataContext) =>
        _pageIdOrTargetTagNavigationViewsDictionary.TryGetValue(pageIdOrTargetTag, out var navigationViewItem)
        && NavigateInternal(navigationViewItem, dataContext);

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool NavigateWithHierarchy(Type pageType) => NavigateWithHierarchy(pageType, null);

    /// <inheritdoc />
    public virtual bool NavigateWithHierarchy(Type pageType, object? dataContext) => !_pageTypeNavigationViewsDictionary.TryGetValue(pageType, out var navigationViewItem)
        ? TryToNavigateWithoutINavigationViewItem(pageType, true, dataContext)
        : NavigateInternal(navigationViewItem, dataContext, true);

    /// <inheritdoc />
    public virtual bool ReplaceContent(Type? pageTypeToEmbed)
    {
        if (pageTypeToEmbed is null)
        {
            return false;
        }

        if (_state.ServiceProvider is not null)
        {
            UpdateContent(_state.ServiceProvider.GetService(pageTypeToEmbed));

            return true;
        }

        if (_state.PageService is null)
        {
            return false;
        }

        UpdateContent(_state.PageService.GetPage(pageTypeToEmbed));

        return true;
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool ReplaceContent(UIElement pageInstanceToEmbed) => ReplaceContent(pageInstanceToEmbed, null);

    /// <inheritdoc />
    public virtual bool ReplaceContent(UIElement pageInstanceToEmbed, object? dataContext)
    {
        UpdateContent(pageInstanceToEmbed, dataContext);

        return true;
    }

    /// <summary>Uses the page's attached header as the item's label if one is set.</summary>
    /// <param name="viewItem">The navigation item to relabel.</param>
    /// <param name="pageInstance">The page that may expose an attached header.</param>
    private static void ApplyAttachedProperties(INavigationViewItem viewItem, object pageInstance)
    {
        if (
            pageInstance is not FrameworkElement frameworkElement
            || GetHeaderContent(frameworkElement) is not { } headerContent)
        {
            return;
        }

        viewItem.Content = headerContent;
    }
}
