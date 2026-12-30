// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using CsCheck;
using static CrissCross.Reactive.WPF.UI.Tests.NavigationViewPropertyTests;
using Border = System.Windows.Controls.Border;
using Button = System.Windows.Controls.Button;
using Canvas = System.Windows.Controls.Canvas;
using Grid = System.Windows.Controls.Grid;
using TextBlock = System.Windows.Controls.TextBlock;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using CsCheck;
using static CrissCross.WPF.UI.Tests.NavigationViewPropertyTests;
using Border = System.Windows.Controls.Border;
using Button = System.Windows.Controls.Button;
using Canvas = System.Windows.Controls.Canvas;
using Grid = System.Windows.Controls.Grid;
using TextBlock = System.Windows.Controls.TextBlock;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks navigation, the journal, selection and the handlers of <c>NavigationView</c>.</summary>
public sealed partial class NavigationViewPropertyTests
{
    /// <summary>The number of generated cases that each build a view.</summary>
    private const int Scenes = 20;

    /// <summary>The number of items in a scene.</summary>
    private const int ItemCount = 4;

    /// <summary>The number of kinds of journal command.</summary>
    private const int CommandKinds = 8;

    /// <summary>The longest generated command list.</summary>
    private const int LongestRun = 30;

    /// <summary>The number of times each page source is asked in the page source test.</summary>
    private const int RequestsPerSource = 2;

    /// <summary>The title of a nested item.</summary>
    private const string Nested = "Nested";

    /// <summary>Verifies the journal, the selection and the back state against a list and a position.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigation_FollowsTheJournalModel()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var command = Gen.Select(Gen.Int[0, CommandKinds - 1], Gen.Int[0, ItemCount - 1], static (kind, item) => Drawn.Of((Command)kind, item));
            command.Array[0, LongestRun].Sample(
                static commands =>
                {
                    var scene = new NavigationScene();
                    var cancel = false;
                    scene.View.Navigating += (_, args) => args.Cancel = cancel;
                    var model = new JournalModel();
                    foreach (var (kind, item) in commands)
                    {
                        cancel = kind == Command.Cancelled;
                        if (Apply(scene, kind, item) != model.Apply(kind, item) || !model.Matches(scene))
                        {
                            return false;
                        }
                    }

                    return true;
                },
                iter: Scenes,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies hierarchy navigation builds a path, and breadcrumb clicks walk back along it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigateWithHierarchy_BuildsThePathShownByTheBreadcrumbs()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Int[0, ItemCount - 1].Array[1, LongestRun].Sample(
                static visits =>
                {
                    var scene = new NavigationScene();
                    var bar = new BreadcrumbBar();
                    scene.View.BreadcrumbBar = bar;
                    List<int> path = [];
                    foreach (var visit in visits)
                    {
                        var page = scene.Items[visit].TargetPageType!;
                        var expected = path.Count == 0 || path[^1] != visit;
                        if (scene.View.NavigateWithHierarchy(page) != expected)
                        {
                            return false;
                        }

                        var at = path.IndexOf(visit);
                        if (at < 0)
                        {
                            path.Add(visit);
                        }
                        else
                        {
                            path.RemoveRange(at + 1, path.Count - at - 1);
                        }

                        if (scene.Selected != path[0] || !Shows(bar, scene, path))
                        {
                            return false;
                        }
                    }

                    var first = scene.Items[path[0]];
                    scene.View.ExposedBreadcrumbClicked(new(BreadcrumbBar.ItemClickedRoutedEvent, bar, Crumbs(bar)[0], 0));
                    scene.View.ExposedBreadcrumbClicked(new(BreadcrumbBar.ItemClickedRoutedEvent, bar, new object(), 0));
                    scene.View.ExposedBreadcrumbClicked(null!);
                    return Shows(bar, scene, [path[0]]) && ReferenceEquals(scene.View.SelectedItem, first);
                },
                iter: Scenes,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies going back restores the path a plain navigation replaced.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GoBack_RestoresTheReplacedPath()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Shuffle(ItemPositions()).Sample(
                static order =>
                {
                    var scene = new NavigationScene();
                    var bar = new BreadcrumbBar();
                    scene.View.BreadcrumbBar = bar;
                    var root = scene.Items[order[0]];
                    var child = scene.Items[order[1]];
                    var other = scene.Items[order[^1]];
                    _ = scene.View.Navigate(root.Id);
                    _ = scene.View.NavigateWithHierarchy(child.TargetPageType!);
                    _ = scene.View.Navigate(other.Id);
                    var replaced = Shows(bar, scene, [order[^1]]);
                    return replaced && scene.View.GoBack() && Shows(bar, scene, [order[0], order[1]])
                        && ReferenceEquals(scene.View.SelectedItem, root);
                },
                iter: Scenes,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies pages without a menu item can be navigated to and returned to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigate_AcceptsPagesWithoutAMenuItem()
    {
        var scene = new NavigationScene();
        var data = new object();
        var first = scene.View.Navigate(typeof(Grid), data);
        var again = scene.View.Navigate(typeof(Grid));
        var deeper = scene.View.NavigateWithHierarchy(typeof(Canvas), data);
        var direct = new NavigationScene().View.NavigateWithHierarchy(typeof(Grid));
        await Assert.That(first && !again && deeper && direct && scene.View.CanGoBack && scene.View.GoBack()
            && scene.View.CanGoForward && !scene.View.Navigate("missing") && !scene.View.Navigate("missing", data)).IsTrue();
    }

    /// <summary>Verifies page instances come from the service provider or the page service when one is set.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigate_AsksTheConfiguredPageSource()
    {
        var provided = new NavigationScene();
        var services = new CountingPageSource();
        provided.View.SetServiceProvider(services);
        var served = new NavigationScene();
        var pages = new CountingPageSource();
        served.View.SetPageService(pages);
        await Assert.That(provided.View.Navigate(typeof(Border)) && provided.View.ReplaceContent(typeof(Border))
            && services.Requests == RequestsPerSource
            && served.View.Navigate(typeof(Border)) && served.View.ReplaceContent(typeof(Border))
            && pages.Requests == RequestsPerSource).IsTrue();
    }

    /// <summary>Verifies content can be replaced without changing the journal.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReplaceContent_LeavesTheJournalAlone()
    {
        var scene = new NavigationScene();
        var page = new TextBlock();
        var data = new object();
        await Assert.That(!scene.View.ReplaceContent((Type?)null) && !scene.View.ReplaceContent(typeof(Border))
            && scene.View.ReplaceContent(page) && scene.View.ReplaceContent(new Button(), data)
            && !scene.View.CanGoBack && !scene.View.CanGoForward && page.DataContext is null).IsTrue();
    }

    /// <summary>Verifies closing the pane marks the current page's item, not the newest journal entry.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClosingThePane_ActivatesTheCurrentItem()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Shuffle(ItemPositions()).Sample(
                static order =>
                {
                    var scene = new NavigationScene();
                    var current = scene.Items[order[0]];
                    var newest = scene.Items[order[1]];
                    var opened = 0;
                    var closed = 0;
                    scene.View.PaneOpened += (_, _) => opened++;
                    scene.View.PaneClosed += (_, _) => closed++;
                    scene.View.ExposedCloseMenus();
                    _ = scene.View.Navigate(current.Id);
                    _ = scene.View.Navigate(newest.Id);
                    _ = scene.View.GoBack();
                    scene.View.IsPaneOpen = false;
                    var marked = current.IsActive && !newest.IsActive;
                    scene.View.IsPaneOpen = true;
                    return marked && closed == 1 && opened == 1;
                },
                iter: Scenes,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies closing the pane activates the parent of a nested current item.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClosingThePane_ActivatesTheParentOfANestedItem()
    {
        var view = new NavigationScene().View;
        var parent = new NavigationViewItem("Parent", typeof(Grid));
        var child = new NavigationViewItem("Child", typeof(Canvas));
        _ = parent.MenuItems.Add(child);
        _ = view.MenuItems.Add(parent);
        var moved = view.Navigate(child.Id);
        view.IsPaneOpen = false;
        var closed = moved && parent.IsActive;
        view.ExposedDeactivate(view.MenuItems);
        view.ExposedDeactivate(null!);
        await Assert.That(closed && !parent.IsActive).IsTrue();
    }

    /// <summary>Verifies the pane buttons and the side mouse button.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Buttons_ToggleThePaneAndGoBack()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Bool.Sample(
                static open =>
                {
                    var scene = new NavigationScene(new AutoSuggestBox());
                    var view = scene.View;
                    view.IsPaneOpen = open;
                    view.ExposedOnToggleButtonClick();
                    var toggled = view.IsPaneOpen != open;
                    view.ExposedSearchButtonClick();
                    var searched = view.IsPaneOpen == open;
                    Click(view.ExposedToggleButton!);
                    Click(view.ExposedSearchButton!);
                    var wired = view.IsPaneOpen == open;

                    _ = view.Navigate(typeof(Border));
                    _ = view.Navigate(typeof(TextBlock));
                    Click(view.ExposedBackButton!);
                    var back = scene.Selected == 0;
                    _ = view.GoForward();
                    view.ExposedOnBackButtonClick();
                    var again = scene.Selected == 0;
                    _ = view.GoForward();
                    var mouse = new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.XButton1) { RoutedEvent = UIElement.MouseDownEvent };
                    view.ExposedOnMouseDown(mouse);
                    view.ExposedOnSizeChanged();
                    return toggled && searched && wired && back && again && mouse.Handled && scene.Selected == 0;
                },
                iter: Scenes,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies a search box that has been replaced no longer navigates the view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AutoSuggestBox_Replaced_NoLongerNavigates()
    {
        var first = ExposedAutoSuggestBox.Templated();
        var scene = new NavigationScene(first);
        var second = new AutoSuggestBox();
        scene.View.AutoSuggestBox = second;
        first.ExposedQuery("Text");
        var ignored = !ReferenceEquals(scene.View.SelectedItem, scene.Items[1]);
        scene.View.AutoSuggestBox = first;
        first.ExposedQuery("Text");
        await Assert.That(ignored && ReferenceEquals(scene.View.SelectedItem, scene.Items[1])).IsTrue();
    }

    /// <summary>Verifies unloading detaches the buttons and loading attaches each of them once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Unloading_DetachesTheButtonsAndLoadingRestoresThem()
    {
        var scene = new NavigationScene(new AutoSuggestBox());
        var view = scene.View;
        var bar = new BreadcrumbBar();
        view.BreadcrumbBar = bar;
        _ = view.Navigate(typeof(Border));
        view.ExposedOnUnloaded();
        var open = view.IsPaneOpen;
        Click(view.ExposedToggleButton!);
        var detached = view.IsPaneOpen == open && !view.CanGoBack && !view.IsBackEnabled && !view.Navigate("Text");
        for (var load = 0; load < RequestsPerSource; load++)
        {
            view.RaiseEvent(new(FrameworkElement.LoadedEvent));
        }

        Click(view.ExposedToggleButton!);
        var restored = view.IsPaneOpen != open && view.Navigate("Text") && view.Navigate("Button") && view.CanGoBack;
        const int ButtonItem = 2;
        await Assert.That(detached && restored && Shows(bar, scene, [ButtonItem])).IsTrue();
    }

    /// <summary>Verifies the template parts are found, and missing required parts are reported.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_FindsTheParts()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var view = new NavigationScene().View;
            var found = view.ExposedPresenter is not null
                && ReferenceEquals(view.ExposedMenuHost.ItemsSource, view.MenuItems)
                && ReferenceEquals(view.ExposedFooterHost.ItemsSource, view.FooterMenuItems)
                && view.ExposedBackButton is not null && view.ExposedToggleButton is not null && view.ExposedSearchButton is not null
                && ReferenceEquals(view.ExposedTemplateChild<Button>("PART_BackButton"), view.ExposedBackButton);
            try
            {
                _ = view.ExposedTemplateChild<Button>("PART_Missing");
                return false;
            }
            catch (ArgumentNullException)
            {
                return found;
            }
        }
    }

    /// <summary>Verifies each pane display mode adjusts the buttons as documented.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PaneDisplayMode_AdjustsThePaneButtons() =>
        await Assert.That(await UiProperty.Sample(
            static () => new NavigationScene(),
            Gen.Enum<NavigationViewPaneDisplayMode>(),
            static (scene, mode) =>
            {
                var view = scene.View;
                view.IsPaneToggleVisible = true;
                view.IsBackButtonVisible = NavigationViewBackButtonVisible.Visible;
                view.PaneDisplayMode = mode;
                view.ExposedOnPaneDisplayModeChanged();
                ExposedNavigationView.ExposedUpdateVisualState(view);
                ExposedNavigationView.ExposedUpdateVisualState(null!);
                var fluent = mode == NavigationViewPaneDisplayMode.LeftFluent;
                return view.IsPaneToggleVisible != fluent
                    && view.IsBackButtonVisible == (fluent ? NavigationViewBackButtonVisible.Collapsed : NavigationViewBackButtonVisible.Visible);
            })).IsTrue();

    /// <summary>Verifies the item template reaches every menu item.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ItemTemplate_IsAppliedToEveryItem()
    {
        var scene = new NavigationScene();
        var template = new ControlTemplate(typeof(NavigationViewItem));
        scene.View.ItemTemplate = template;
        var applied = true;
        foreach (var item in scene.Items)
        {
            applied &= ReferenceEquals(item.Template, template);
        }

        var added = new NavigationViewItem();
        var list = new ObservableCollection<object> { added, new() };
        scene.View.ExposedUpdateTemplates(list);
        scene.View.ExposedUpdateTemplates(null!);
        scene.View.ExposedUpdateTemplates();
        scene.View.ExposedOnItemTemplateChanged();
        await Assert.That(applied && ReferenceEquals(added.Template, template)).IsTrue();
    }

    /// <summary>Verifies only titled destinations become suggestions, and a title navigates to its item.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Suggestions_ComeFromTitledDestinations()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Int[0, ItemCount - 1].Sample(
                static pick =>
                {
                    var search = new AutoSuggestBox();
                    var scene = new NavigationScene(search);
                    var suggestions = (ObservableCollection<string>)search.OriginalItemsSource;
                    var titles = new string[ItemCount];
                    var listed = suggestions.Count == ItemCount;
                    for (var i = 0; i < ItemCount && listed; i++)
                    {
                        titles[i] = (string)scene.Items[i].Content;
                        listed = suggestions[i] == titles[i];
                    }

                    var parent = new NavigationViewItem { Content = "Untargeted" };
                    _ = parent.MenuItems.Add(new NavigationViewItem(Nested, typeof(Grid)));
                    object[] extra = [parent, new object(), new NavigationViewItem(" ", typeof(Grid))];
                    scene.View.ExposedAddSuggestions(extra);
                    scene.View.ExposedAddSuggestions(null!);
                    var nested = suggestions.Count == titles.Length + 1 && suggestions[^1] == Nested;
                    suggestions.Clear();
                    scene.View.ExposedAddSuggestions();

                    scene.View.ExposedAddItemsToDictionaries(extra);
                    var found = scene.View.ExposedNavigateToSuggestion(scene.View.MenuItems, titles[pick])
                        || scene.View.ExposedNavigateToSuggestion(scene.View.FooterMenuItems, titles[pick]);
                    var deep = scene.View.ExposedNavigateToSuggestion(extra, Nested);
                    return listed && nested && suggestions.Count == titles.Length && found && deep
                        && !scene.View.ExposedNavigateToSuggestion(extra, "Absent")
                        && !scene.View.ExposedNavigateToSuggestion(null!, Nested);
                },
                iter: Scenes,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies destinations are read from nested menus and other objects are ignored.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AddItemsToDictionaries_ReadsNestedMenus()
    {
        var view = new NavigationScene().View;
        var parent = new NavigationViewItem();
        var child = new NavigationViewItem(Nested, typeof(Grid));
        _ = parent.MenuItems.Add(child);
        object[] list = [new object(), parent];
        view.ExposedAddItemsToDictionaries(list);
        view.ExposedAddItemsToDictionaries(null!);
        view.ExposedAddItemsToDictionaries();
        await Assert.That(parent.IsMenuElement && child.IsMenuElement && view.Navigate(child.Id)).IsTrue();
    }

    /// <summary>Verifies each notification raises its routed event and carries the page.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Notifications_RaiseTheirEvents() =>
        await Assert.That(await UiProperty.Sample(
            static () => new NavigationScene(),
            Gen.Bool,
            static (scene, cancel) =>
            {
                var view = scene.View;
                var page = new object();
                List<RoutedEvent> raised = [];
                EventHandler<RoutedEventArgs> record = (_, args) => raised.Add(args.RoutedEvent);
                EventHandler<NavigatingCancelEventArgs> navigating = (_, args) =>
                {
                    args.Cancel = cancel && ReferenceEquals(args.Page, page);
                    raised.Add(args.RoutedEvent);
                };
                EventHandler<NavigatedEventArgs> navigated = (_, args) => raised.Add(args.RoutedEvent);
                view.PaneOpened += record;
                view.PaneClosed += record;
                view.SelectionChanged += record;
                view.ItemInvoked += record;
                view.BackRequested += record;
                view.Navigating += navigating;
                view.Navigated += navigated;
                var cancelled = view.ExposedRaiseNotifications(page);
                view.PaneOpened -= record;
                view.PaneClosed -= record;
                view.SelectionChanged -= record;
                view.ItemInvoked -= record;
                view.BackRequested -= record;
                view.Navigating -= navigating;
                view.Navigated -= navigated;
                var again = view.ExposedRaiseNotifications(page);
                RoutedEvent[] expected =
                [
                    NavigationView.PaneOpenedEvent,
                    NavigationView.PaneClosedEvent,
                    NavigationView.SelectionChangedEvent,
                    NavigationView.ItemInvokedEvent,
                    NavigationView.BackRequestedEvent,
                    NavigationView.NavigatingEvent,
                    NavigationView.NavigatedEvent,
                ];
                return cancelled == cancel && !again && CollectionsMarshal.AsSpan(raised).SequenceEqual(expected);
            })).IsTrue();

    /// <summary>Verifies disposal can be repeated.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_CanBeRepeated()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Bool.Array[1, CommandKinds].Sample(
                static calls =>
                {
                    var scene = new NavigationScene();
                    _ = scene.View.Navigate(typeof(Border));
                    foreach (var disposing in calls)
                    {
                        scene.View.ExposedDispose(disposing);
                    }

                    scene.View.Dispose();
                    scene.View.ExposedOnInitialized();
                    return scene.Selected == 0;
                },
                iter: Scenes,
                threads: 1);
            return true;
        }
    }

    /// <summary>Runs one command against the view.</summary>
    /// <param name="scene">The view and its items.</param>
    /// <param name="command">The command.</param>
    /// <param name="item">The item the command names.</param>
    /// <returns>What the view answered.</returns>
    private static bool Apply(NavigationScene scene, Command command, int item)
    {
        var view = scene.View;
        var target = scene.Items[item];
        switch (command)
        {
            case Command.ByType or Command.Cancelled:
                {
                    return view.Navigate(target.TargetPageType!);
                }

            case Command.ById:
                {
                    return view.Navigate(target.Id);
                }

            case Command.ByTag:
                {
                    return view.Navigate(target.TargetPageTag);
                }

            case Command.Back:
                {
                    return view.GoBack();
                }

            case Command.Forward:
                {
                    return view.GoForward();
                }

            case Command.Clear:
                {
                    view.ClearJournal();
                    return true;
                }

            default:
                {
                    // Loading again keeps the selection but starts a new journal.
                    view.ExposedOnUnloaded();
                    view.RaiseEvent(new(FrameworkElement.LoadedEvent));
                    return true;
                }
        }
    }

    /// <summary>Gets the positions of the items of a scene.</summary>
    /// <returns>The positions.</returns>
    private static int[] ItemPositions()
    {
        var positions = new int[ItemCount];
        for (var i = 0; i < ItemCount; i++)
        {
            positions[i] = i;
        }

        return positions;
    }

    /// <summary>Gets the breadcrumbs of a bar fed by a navigation view.</summary>
    /// <param name="bar">The bar.</param>
    /// <returns>The breadcrumbs.</returns>
    private static ObservableCollection<NavigationViewBreadcrumbItem> Crumbs(BreadcrumbBar bar) =>
        (ObservableCollection<NavigationViewBreadcrumbItem>)bar.ItemsSource;

    /// <summary>Checks the breadcrumbs name the items of a path.</summary>
    /// <param name="bar">The bar.</param>
    /// <param name="scene">The view and its items.</param>
    /// <param name="path">The expected item positions.</param>
    /// <returns>True when the breadcrumbs match.</returns>
    private static bool Shows(BreadcrumbBar bar, NavigationScene scene, List<int> path)
    {
        var crumbs = Crumbs(bar);
        if (crumbs.Count != path.Count)
        {
            return false;
        }

        for (var i = 0; i < path.Count; i++)
        {
            var item = scene.Items[path[i]];
            if (crumbs[i].PageId != item.Id || !Equals(crumbs[i].Content, item.Content))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Clicks a button.</summary>
    /// <param name="button">The button.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Click(Button button) => button.RaiseEvent(new(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));

    /// <summary>Supplies pages and counts how often it was asked.</summary>
    private sealed class CountingPageSource : IServiceProvider, IPageService
    {
        /// <summary>Gets the number of requests.</summary>
        internal int Requests { get; private set; }

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public object GetService(Type serviceType) => GetPage(serviceType);

        /// <inheritdoc/>
        public T? GetPage<T>(PageNavigationRequest<T> request)
            where T : class => GetPage(typeof(T)) as T;

        /// <inheritdoc/>
        public FrameworkElement GetPage(Type pageType)
        {
            Requests++;
            return new Border();
        }
    }

    /// <summary>The history a navigation view should keep: the visited items and a position.</summary>
    private sealed class JournalModel
    {
        /// <summary>The visited items.</summary>
        private readonly List<int> _entries = [];

        /// <summary>The position in the history.</summary>
        private int _current = -1;

        /// <summary>The selected item.</summary>
        private int _selected = -1;

        /// <summary>Runs one command against the model.</summary>
        /// <param name="command">The command.</param>
        /// <param name="item">The item the command names.</param>
        /// <returns>What the view should answer.</returns>
        internal bool Apply(Command command, int item)
        {
            switch (command)
            {
                case Command.Back:
                    {
                        return Move(_current - 1);
                    }

                case Command.Forward:
                    {
                        return Move(_current + 1);
                    }

                case Command.Clear or Command.Reload:
                    {
                        _entries.Clear();
                        _current = -1;
                        return true;
                    }

                case Command.Cancelled:
                    {
                        return false;
                    }

                default:
                    {
                        return Visit(item);
                    }
            }
        }

        /// <summary>Checks the view agrees with the model.</summary>
        /// <param name="scene">The view and its items.</param>
        /// <returns>True when it agrees.</returns>
        internal bool Matches(NavigationScene scene) =>
            scene.Selected == _selected
            && scene.View.CanGoBack == (_current > 0)
            && scene.View.CanGoForward == (_current >= 0 && _current < _entries.Count - 1)
            && scene.View.IsBackEnabled == (_current > 0);

        /// <summary>Visits an item, dropping the entries ahead of the position.</summary>
        /// <param name="item">The item.</param>
        /// <returns>False when the item is already selected.</returns>
        private bool Visit(int item)
        {
            if (item == _selected)
            {
                return false;
            }

            _entries.RemoveRange(_current + 1, _entries.Count - _current - 1);
            _entries.Add(item);
            _current = _entries.Count - 1;
            _selected = item;
            return true;
        }

        /// <summary>Moves to another entry when there is one.</summary>
        /// <param name="next">The entry to move to.</param>
        /// <returns>True when the position moved.</returns>
        private bool Move(int next)
        {
            if (next < 0 || next >= _entries.Count || _current < 0)
            {
                return false;
            }

            _current = next;
            _selected = _entries[next];
            return true;
        }
    }
}
