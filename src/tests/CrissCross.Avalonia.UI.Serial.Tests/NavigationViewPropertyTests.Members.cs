// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Animations;
using CrissCross.Reactive.Avalonia.UI.Controls;
using Transition = CrissCross.Reactive.Avalonia.UI.Animations.Transition;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Animations;
using CrissCross.Avalonia.UI.Controls;
using Transition = CrissCross.Avalonia.UI.Animations.Transition;
#endif
using Border = Avalonia.Controls.Border;
using TextBlock = Avalonia.Controls.TextBlock;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the members of the navigation view through the interfaces applications use.</summary>
public sealed partial class NavigationViewPropertyTests
{
    /// <summary>Gets a view as applications see it.</summary>
    /// <param name="view">The view.</param>
    /// <returns>The interface of the view.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static INavigationView Through(NavigationView view) => view;

    /// <summary>Checks every setting made through the interface is what the view and its styled property hold.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_AreSharedByTheInterfaceAndTheView()
    {
        Gen.Select(Gen.Bool, Gen.Int[1, 500], Gen.String, Gen.Enum<NavigationViewPaneDisplayMode>(), Gen.Enum<NavigationViewBackButtonVisible>(), Drawn.Of).Sample(
            static (flag, length, text, mode, back) =>
            {
                var view = new NavigationView();
                var nav = Through(view);
                var content = new Border();
                nav.Header = text;
                nav.HeaderVisibility = flag;
                nav.AlwaysShowHeader = !flag;
                nav.ContentOverlay = content;
                nav.IsBackButtonVisible = back;
                nav.IsPaneToggleVisible = flag;
                nav.IsPaneVisible = !flag;
                nav.OpenPaneLength = length;
                nav.CompactPaneLength = length + 1;
                nav.PaneHeader = text;
                nav.PaneTitle = text;
                nav.PaneFooter = content;
                nav.PaneDisplayMode = mode;

                return ReferenceEquals(view.GetValue(NavigationView.HeaderProperty), view.Header) && Equals(view.Header, text)
                    && view.GetValue(NavigationView.HeaderVisibilityProperty) == flag && view.HeaderVisibility == flag
                    && view.GetValue(NavigationView.AlwaysShowHeaderProperty) != flag && view.AlwaysShowHeader != flag
                    && ReferenceEquals(view.GetValue(NavigationView.ContentOverlayProperty), content) && ReferenceEquals(view.ContentOverlay, content)
                    && view.GetValue(NavigationView.IsBackButtonVisibleProperty) == back && view.IsBackButtonVisible == back
                    && view.GetValue(NavigationView.IsPaneToggleVisibleProperty) == flag && view.IsPaneToggleVisible == flag
                    && view.GetValue(NavigationView.IsPaneVisibleProperty) != flag && view.IsPaneVisible != flag
                    && view.GetValue(NavigationView.OpenPaneLengthProperty).CompareTo(view.OpenPaneLength) == 0 && view.OpenPaneLength.CompareTo(length) == 0
                    && view.GetValue(NavigationView.CompactPaneLengthProperty).CompareTo(view.CompactPaneLength) == 0
                    && view.CompactPaneLength.CompareTo(length + 1) == 0
                    && ReferenceEquals(view.GetValue(NavigationView.PaneHeaderProperty), view.PaneHeader)
                    && view.GetValue(NavigationView.PaneTitleProperty) == text && view.PaneTitle == text
                    && ReferenceEquals(view.GetValue(NavigationView.PaneFooterProperty), content) && ReferenceEquals(view.PaneFooter, content)
                    && view.GetValue(NavigationView.PaneDisplayModeProperty) == mode && view.PaneDisplayMode == mode;
            },
            iter: MostMoves,
            threads: 1);

        await Assert.That(NavigationView.ContentProperty.Name).IsEqualTo(nameof(NavigationView.Content));
        await Assert.That(NavigationView.IsBackEnabledProperty.Name).IsEqualTo(nameof(NavigationView.IsBackEnabled));
    }

    /// <summary>Checks the parts set through the interface are what the view and its styled property hold.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Parts_AreSharedByTheInterfaceAndTheView()
    {
        Gen.Int[1, 500].Sample(
            static length =>
            {
                var view = new NavigationView();
                var nav = Through(view);
                var titleBar = new TitleBar();
                var search = new AutoSuggestBox();
                var trail = new BreadcrumbBar();
                var template = new FuncControlTemplate<TemplatedControl>(static (_, _) => new Border());
                var margin = new global::Avalonia.Thickness(length);
                nav.TitleBar = titleBar;
                nav.AutoSuggestBox = search;
                nav.BreadcrumbBar = trail;
                nav.ItemTemplate = template;
                nav.TransitionDuration = length;
                nav.Transition = Transition.FadeIn;
                nav.FrameMargin = margin;

                return ReferenceEquals(view.GetValue(NavigationView.TitleBarProperty), titleBar) && ReferenceEquals(view.TitleBar, titleBar)
                    && ReferenceEquals(view.GetValue(NavigationView.AutoSuggestBoxProperty), search) && ReferenceEquals(view.AutoSuggestBox, search)
                    && ReferenceEquals(view.GetValue(NavigationView.BreadcrumbBarProperty), trail) && ReferenceEquals(view.BreadcrumbBar, trail)
                    && ReferenceEquals(view.GetValue(NavigationView.ItemTemplateProperty), template) && ReferenceEquals(view.ItemTemplate, template)
                    && view.GetValue(NavigationView.TransitionDurationProperty) == length && view.TransitionDuration == length
                    && view.GetValue(NavigationView.TransitionProperty) == Transition.FadeIn && view.Transition == Transition.FadeIn
                    && view.GetValue(NavigationView.FrameMarginProperty) == margin && view.FrameMargin == margin;
            },
            iter: MostMoves,
            threads: 1);

        await Assert.That(NavigationView.TransitionProperty.Name).IsEqualTo(nameof(NavigationView.Transition));
    }

    /// <summary>Checks a source fills the menu with its items, a lone value with itself, and null empties it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ItemSources_FillTheMenus()
    {
        Gen.Int[0, MostMoves].Sample(
            static count =>
            {
                var view = new NavigationView();
                var nav = Through(view);
                var items = new List<NavigationViewItem>(count);
                for (var index = 0; index < count; index++)
                {
                    items.Add(CreateItem($"item {index}"));
                }

                nav.MenuItemsSource = items;
                nav.FooterMenuItemsSource = "lone";
                var isFilled = view.MenuItems.Count == count
                    && view.FooterMenuItems.Count == 1
                    && ReferenceEquals(view.GetValue(NavigationView.MenuItemsSourceProperty), items)
                    && Equals(view.GetValue(NavigationView.FooterMenuItemsSourceProperty), "lone")
                    && ReferenceEquals(nav.MenuItemsSource, items)
                    && Equals(nav.FooterMenuItemsSource, "lone")
                    && ReferenceEquals(view.GetValue(NavigationView.MenuItemsProperty), view.MenuItems)
                    && ReferenceEquals(view.GetValue(NavigationView.FooterMenuItemsProperty), view.FooterMenuItems)
                    && ReferenceEquals(nav.FooterMenuItems, view.FooterMenuItems);
                nav.MenuItemsSource = null;
                return isFilled && view.MenuItems.Count == 0;
            },
            iter: MostMoves,
            threads: 1);

        await Assert.That(new NavigationView().SelectedItem).IsNull();
    }

    /// <summary>Checks pages can be reached by type, identifier and tag, with the data context given, and announced.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigation_FindsPagesByTypeIdentifierAndTag()
    {
        const int ByType = 0;
        const int ByTypeWithContext = 1;
        const int ById = 2;
        const int ByTagWithContext = 3;
        const int ByHierarchy = 4;
        const int ByHierarchyWithContext = 5;
        Gen.Select(Gen.Int[0, 5], Gen.Bool, Drawn.Of).Sample(
            static (route, cancel) =>
            {
                var view = new NavigationView();
                var nav = Through(view);
                var item = new NavigationViewItem("Home", typeof(Border), static () => new Border()) { TargetPageTag = "tag" };
                _ = view.MenuItems.Add(item);
                view.RaiseEvent(new(NavigationView.BackRequestedEvent));
                nav.MenuItemsSource = new[] { item };
                var navigating = 0;
                var navigated = 0;
                EventHandler<NavigatingCancelEventArgs> before = (_, e) =>
                {
                    navigating++;
                    e.Cancel = cancel;
                };
                EventHandler<NavigatedEventArgs> after = (_, _) => navigated++;
                nav.Navigating += before;
                nav.Navigated += after;
                var context = new object();
                var moved = route switch
                {
                    ByType => nav.Navigate(typeof(Border)),
                    ByTypeWithContext => nav.Navigate(typeof(Border), context),
                    ById => nav.Navigate(item.Id),
                    ByTagWithContext => nav.Navigate("tag", context),
                    ByHierarchy => nav.NavigateWithHierarchy(typeof(Border)),
                    _ => nav.NavigateWithHierarchy(typeof(Border), context),
                };
                var hasContext = route is ByTypeWithContext or ByTagWithContext or ByHierarchyWithContext;
                var isShown = cancel
                    ? view.Content is null && view.SelectedItem is null
                    : view.Content is Border page && ReferenceEquals(page.DataContext, hasContext ? context : null) && view.SelectedItem == item;
                nav.Navigating -= before;
                nav.Navigated -= after;
                nav.ClearJournal();

                return moved != cancel && isShown && navigating == 1 && navigated == (cancel ? 0 : 1) && !nav.Navigate("missing") && !nav.GoBack();
            },
            iter: MostMoves,
            threads: 1);

        await Assert.That(new NavigationView().Navigate("missing", null)).IsFalse();
    }

    /// <summary>Checks content is replaced by an instance, or by a page from the services or the page service.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReplaceContent_ShowsTheGivenPage()
    {
        Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (byServices, hasContext) =>
            {
                var view = new NavigationView();
                var nav = Through(view);
                var nothing = !nav.ReplaceContent(typeof(Border)) && !view.ReplaceContent((Type?)null);
                if (byServices)
                {
                    nav.SetServiceProvider(new PageSource());
                }
                else
                {
                    nav.SetPageService(new PageSource());
                }

                var isByType = nav.ReplaceContent(typeof(Border)) && view.Content is Border;
                var context = hasContext ? new object() : null;
                var page = new TextBlock();
                var isByInstance = nav.ReplaceContent(page, context) && ReferenceEquals(view.Content, page) && ReferenceEquals(page.DataContext, context);
                var other = new Border();
                var navigated = nav.Navigate(typeof(TextBlock));
                return nothing && isByType && isByInstance && nav.ReplaceContent(other) && ReferenceEquals(view.Content, other) && navigated;
            },
            iter: MostMoves,
            threads: 1);

        await Assert.That(static () => new NavigationView().Navigate(typeof(Border))).Throws<InvalidOperationException>();
    }

    /// <summary>Checks opening and closing the pane raises the matching event once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Pane_RaisesAnEventForEachChange()
    {
        Gen.Bool.Array[0, MostMoves].Sample(
            static states =>
            {
                var view = new NavigationView();
                var nav = Through(view);
                var opened = 0;
                var closed = 0;
                nav.PaneOpened += (_, _) => opened++;
                nav.PaneClosed += (_, _) => closed++;
                var isOpen = view.IsPaneOpen;
                var expectedOpened = 0;
                var expectedClosed = 0;
                foreach (var state in states)
                {
                    nav.IsPaneOpen = state;
                    expectedOpened += state && !isOpen ? 1 : 0;
                    expectedClosed += !state && isOpen ? 1 : 0;
                    isOpen = state;
                }

                return opened == expectedOpened
                    && closed == expectedClosed
                    && view.GetValue(NavigationView.IsPaneOpenProperty) == isOpen
                    && nav.IsPaneOpen == isOpen;
            },
            iter: MostMoves,
            threads: 1);

        await Assert.That(NavigationView.PaneOpenedEvent.Name).IsEqualTo(nameof(NavigationView.PaneOpened));
        await Assert.That(NavigationView.PaneClosedEvent.Name).IsEqualTo(nameof(NavigationView.PaneClosed));
        await Assert.That(NavigationView.SelectionChangedEvent.Name).IsEqualTo(nameof(NavigationView.SelectionChanged));
        await Assert.That(NavigationView.ItemInvokedEvent.Name).IsEqualTo(nameof(NavigationView.ItemInvoked));
        await Assert.That(NavigationView.BackRequestedEvent.Name).IsEqualTo(nameof(NavigationView.BackRequested));
        await Assert.That(NavigationView.NavigatingEvent.Name).IsEqualTo(nameof(NavigationView.Navigating));
        await Assert.That(NavigationView.NavigatedEvent.Name).IsEqualTo(nameof(NavigationView.Navigated));
    }
}
