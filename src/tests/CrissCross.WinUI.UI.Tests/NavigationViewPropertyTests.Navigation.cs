// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using System.Runtime.CompilerServices;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Automation.Provider;
using Microsoft.UI.Xaml.Controls;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;
using AutoSuggestBox = CrissCross.Reactive.WinUI.UI.Controls.AutoSuggestBox;
using Border = Microsoft.UI.Xaml.Controls.Border;
using BreadcrumbBar = CrissCross.Reactive.WinUI.UI.Controls.BreadcrumbBar;
using Button = Microsoft.UI.Xaml.Controls.Button;
using CheckBox = Microsoft.UI.Xaml.Controls.CheckBox;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using NavigationView = CrissCross.Reactive.WinUI.UI.Controls.NavigationView;
using NavigationViewItem = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewItem;
using NavigationViewPaneDisplayMode = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewPaneDisplayMode;
using StackPanel = Microsoft.UI.Xaml.Controls.StackPanel;
using TextBlock = Microsoft.UI.Xaml.Controls.TextBlock;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;
using AutoSuggestBox = CrissCross.WinUI.UI.Controls.AutoSuggestBox;
using Border = Microsoft.UI.Xaml.Controls.Border;
using BreadcrumbBar = CrissCross.WinUI.UI.Controls.BreadcrumbBar;
using Button = Microsoft.UI.Xaml.Controls.Button;
using CheckBox = Microsoft.UI.Xaml.Controls.CheckBox;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using NavigationView = CrissCross.WinUI.UI.Controls.NavigationView;
using NavigationViewItem = CrissCross.WinUI.UI.Controls.NavigationViewItem;
using NavigationViewPaneDisplayMode = CrissCross.WinUI.UI.Controls.NavigationViewPaneDisplayMode;
using StackPanel = Microsoft.UI.Xaml.Controls.StackPanel;
using TextBlock = Microsoft.UI.Xaml.Controls.TextBlock;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks navigation, the journal, the breadcrumbs, the search box and the template of <see cref="NavigationView"/>.</summary>
public sealed partial class NavigationViewPropertyTests
{
    /// <summary>The title of the footer item.</summary>
    private const string SettingsTitle = "Settings";

    /// <summary>The name of the pane toggle button in the template.</summary>
    private const string ToggleName = "PART_ToggleButton";

    /// <summary>The number of generated cases that each build a view.</summary>
    private const int Scenes = 20;

    /// <summary>The number of items in a scene.</summary>
    private const int ItemCount = 4;

    /// <summary>The number of kinds of journal command.</summary>
    private const int CommandKinds = 8;

    /// <summary>The longest generated command list.</summary>
    private const int LongestRun = 30;

    /// <summary>Registers the framework elements the scenes use as pages. A navigation view creates only registered pages.</summary>
    static NavigationViewPropertyTests()
    {
        PageRegistrations.Register(static data => new Border { DataContext = data });
        PageRegistrations.Register(static data => new TextBlock { DataContext = data });
        PageRegistrations.Register(static data => new Button { DataContext = data });
        PageRegistrations.Register(static data => new CheckBox { DataContext = data });
        PageRegistrations.Register(static data => new Grid { DataContext = data });
        PageRegistrations.Register(static data => new Canvas { DataContext = data });
    }

    /// <summary>A change made to the view by a generated command.</summary>
    private enum Command
    {
        /// <summary>Navigates by page type.</summary>
        ByType = 0,

        /// <summary>Navigates by item identifier.</summary>
        ById = 1,

        /// <summary>Navigates by page tag.</summary>
        ByTag = 2,

        /// <summary>Goes back.</summary>
        Back = 3,

        /// <summary>Goes forward.</summary>
        Forward = 4,

        /// <summary>Clears the journal.</summary>
        Clear = 5,

        /// <summary>Navigates while a handler cancels it.</summary>
        Cancelled = 6,

        /// <summary>Replaces the content without navigating.</summary>
        Replace = 7,
    }

    /// <summary>The journal, the selection and the back state agree with a list and a position.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Navigation_FollowsTheJournalModel()
    {
        var command = Gen.Select(Gen.Int[0, CommandKinds - 1], Gen.Int[0, ItemCount - 1], static (kind, item) => new CommandStep((Command)kind, item));
        await Assert.That(() => command.Array[0, LongestRun].Sample(
                static commands =>
                {
                    var scene = new Scene();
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
                threads: 1)).ThrowsNothing();
    }

    /// <summary>Hierarchy navigation builds a path, and a breadcrumb click walks back along it.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task NavigateWithHierarchy_BuildsThePathShownByTheBreadcrumbs() =>
        await Assert.That(static () => Gen.Int[0, ItemCount - 1].Array[1, LongestRun].Sample(
                static visits =>
                {
                    var scene = new Scene();
                    scene.Load();
                    List<int> path = [];
                    foreach (var visit in visits)
                    {
                        var expected = path.Count == 0 || path[^1] != visit;
                        if (scene.View.NavigateWithHierarchy(scene.Items[visit].TargetPageType!) != expected)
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

                        if (scene.Selected != path[0] || scene.Trail() != scene.Titles(path))
                        {
                            return false;
                        }
                    }

                    scene.View.Click(scene.FirstCrumb());
                    scene.View.Click(new());
                    scene.View.Click(null);
                    return scene.Trail() == scene.Titles([path[0]]) && scene.Selected == path[0];
                },
                iter: Scenes,
                threads: 1)).ThrowsNothing();

    /// <summary>Going back restores the path that a plain navigation replaced.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task GoBack_RestoresTheReplacedPath()
    {
        var scene = new Scene();
        scene.Load();
        _ = scene.View.Navigate(scene.Items[0].Id);
        _ = scene.View.NavigateWithHierarchy(scene.Items[1].TargetPageType!);
        _ = scene.View.NavigateWithHierarchy(scene.Items[2].TargetPageType!);
        var deep = scene.Trail();
        _ = scene.View.Navigate(scene.Items[3].Id);
        var replaced = scene.Trail();
        var went = scene.View.GoBack();
        var seen = ($"{deep}|{replaced}|{went}|{scene.Trail()}|{scene.View.GoForward()}|{scene.Trail()}");

        await Assert.That(seen).IsEqualTo("Home,Text,Button|Settings|True|Home,Text,Button|True|Settings");
    }

    /// <summary>A page without a menu item can be opened, extended and returned to.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Navigate_AcceptsPagesWithoutAMenuItem()
    {
        var scene = new Scene();
        var data = new object();
        var first = scene.View.Navigate(typeof(Grid), data);
        var again = scene.View.Navigate(typeof(Grid));
        var deeper = scene.View.NavigateWithHierarchy(typeof(Canvas), data);
        var repeated = scene.View.NavigateWithHierarchy(typeof(Canvas));
        var direct = new Scene().View.NavigateWithHierarchy(typeof(Grid));
        var back = scene.View.GoBack();
        var seen = ($"{first} {again} {deeper} {repeated} {direct} {back} {scene.View.CanGoForward} "
                + $"{scene.View.Navigate("missing")} {scene.View.Navigate("missing", data)}");

        await Assert.That(seen).IsEqualTo("True False True False True True True False False");
    }

    /// <summary>Pages come from the service provider or the page service when one is set.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Navigate_AsksTheConfiguredPageSource()
    {
        var services = new PageSource(true);
        var provided = new Scene();
        provided.View.SetServiceProvider(services);
        var pages = new PageSource(true);
        var served = new Scene();
        served.View.SetPageService(pages);
        var empty = new Scene();
        empty.View.SetPageService(new PageSource(false));
        var refused = false;
        try
        {
            _ = empty.View.Navigate(typeof(StackPanel));
        }
        catch (InvalidOperationException)
        {
            refused = true;
        }

        var seen = ($"{provided.View.Navigate(typeof(StackPanel))} {provided.View.ReplaceContent(typeof(StackPanel))} {services.Requests} "
                + $"{served.View.Navigate(typeof(StackPanel))} {served.View.ReplaceContent(typeof(StackPanel))} {pages.Requests} {refused}");

        await Assert.That(seen).IsEqualTo("True True 2 True True 2 True");
    }

    /// <summary>Replacing the content leaves the journal alone and gives the page its data context.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ReplaceContent_LeavesTheJournalAlone()
    {
        var scene = new Scene();
        var page = new TextBlock();
        var other = new Button();
        var data = new object();
        var answers = $"{scene.View.ReplaceContent((Type?)null)} {scene.View.ReplaceContent(typeof(Border))} "
            + $"{scene.View.ReplaceContent(page)} {scene.View.ReplaceContent(other, data)}";
        var seen = ($"{answers} {scene.View.CanGoBack} {page.DataContext is null} {ReferenceEquals(other.DataContext, data)}");

        await Assert.That(seen).IsEqualTo("False False True True False True True");
    }

    /// <summary>A navigation that asks for the header of a page relabels its item.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Navigate_UsesTheHeaderOfThePage()
    {
        var scene = new Scene();
        var page = new Grid();
        NavigationView.SetHeaderContent(page, "Attached");
        NavigationView.SetHeaderContent(null!, "Ignored");
        scene.View.SetServiceProvider(new TestPageProvider(page));
        scene.View.EnableDebugMessages = true;
        _ = scene.View.Navigate(scene.Items[0].Id);
        var seen = ($"{scene.Items[0].Content} {NavigationView.GetHeaderContent(page)} {NavigationView.GetHeaderContent(null!) is null}");

        await Assert.That(seen).IsEqualTo("Attached Attached True");
    }

    /// <summary>Closing the pane marks the item of the current page, or its parent, and not the newest journal entry.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task IsPaneOpen_Closed_ActivatesTheCurrentItemOrItsParent()
    {
        var scene = new Scene();
        var child = new NavigationViewItem("Child", typeof(Canvas));
        _ = scene.Items[1].MenuItems.Add(child);
        var opened = 0;
        var closed = 0;
        scene.View.PaneOpened += (_, _) => opened++;
        scene.View.PaneClosed += (_, _) => closed++;
        scene.View.IsPaneOpen = false;
        var empty = scene.Items[0].IsActive;
        scene.View.IsPaneOpen = true;
        _ = scene.View.Navigate(scene.Items[0].Id);
        _ = scene.View.Navigate(scene.Items[2].Id);
        _ = scene.View.GoBack();
        scene.View.IsPaneOpen = false;
        var marked = $"{scene.Items[0].IsActive} {scene.Items[2].IsActive}";
        scene.View.IsPaneOpen = true;
        _ = scene.View.Navigate(child.Id);
        scene.View.IsPaneOpen = false;
        var parent = $"{scene.Items[1].IsActive}";
        scene.View.Deactivate(scene.View.MenuItems);
        scene.View.Deactivate(null);
        var seen = ($"{empty} {marked} {parent} {scene.Items[1].IsActive} {opened} {closed}");

        await Assert.That(seen).IsEqualTo("False True False True False 2 3");
    }

    /// <summary>Removing items from the menus drops them from the journal, the path and the selection.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task MenuItems_Removed_CannotBeReached()
    {
        var scene = new Scene();
        scene.Load();
        var selections = 0;
        scene.View.SelectionChanged += (_, _) => selections++;
        _ = scene.View.Navigate(scene.Items[0].Id);
        _ = scene.View.NavigateWithHierarchy(scene.Items[1].TargetPageType!);
        _ = scene.View.Navigate(scene.Items[2].Id);
        scene.View.MenuItems.Remove(scene.Items[1]);
        var withoutMiddle = $"{scene.View.Navigate(scene.Items[1].Id)} {scene.View.CanGoBack} {scene.Trail()}";
        _ = scene.View.GoBack();
        var back = scene.Trail();
        scene.View.MenuItems.Clear();
        var cleared = $"{scene.View.SelectedItem is null} {scene.View.Navigate(scene.Items[0].Id)} {scene.View.CanGoBack} [{scene.Trail()}]";
        _ = scene.View.MenuItems.Add(new NavigationViewItem("Home", typeof(Border)) { TargetPageTag = "Home" });
        var seen = ($"{withoutMiddle}|{back}|{cleared}|{scene.View.Navigate("Home")}|{selections > 0}");

        await Assert.That(seen).IsEqualTo("False True Button|Home|True False False []|True|True");
    }

    /// <summary>A menu source replaces the menu with a collection, one item or nothing.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task MenuItemsSource_ReplacesTheMenu()
    {
        using var view = new ExposedView();
        var one = new NavigationViewItem("One", typeof(Grid));
        var two = new NavigationViewItem("Two", typeof(Canvas));
        List<int> counts = [];
        view.MenuItemsSource = new List<object> { one, two };
        counts.Add(view.MenuItems.Count);
        view.MenuItemsSource = one;
        counts.Add(view.MenuItems.Count);
        view.MenuItemsSource = "text";
        counts.Add(view.MenuItems.Count);
        view.MenuItemsSource = null;
        counts.Add(view.MenuItems.Count);
        view.FooterMenuItemsSource = two;
        counts.Add(view.FooterMenuItems.Count);
        _ = view.MenuItems.Add(new());
        view.Register(new object[] { new() });
        view.Register(null);
        view.RegisterAll();
        var seen = string.Join(" ", counts);

        await Assert.That(seen).IsEqualTo("2 1 1 0 1");
    }

    /// <summary>The item template reaches every menu item, the ones added later too.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ItemTemplate_IsAppliedToEveryItem()
    {
        var scene = new Scene();
        var template = new ControlTemplate();
        scene.View.ItemTemplate = template;
        var added = new NavigationViewItem();
        _ = scene.View.MenuItems.Add(added);
        var all = ReferenceEquals(added.Template, template);
        foreach (var item in scene.Items)
        {
            all &= ReferenceEquals(item.Template, template);
        }

        scene.View.Retemplate(new object[] { new(), added });
        scene.View.Retemplate(null);
        scene.View.RetemplateAll();

        await Assert.That(all).IsTrue();
    }

    /// <summary>The search box lists the titled destinations and navigates to the one that is asked for.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task AutoSuggestBox_NavigatesToTheTitle()
    {
        var search = new SearchProbe();
        var scene = new Scene();
        var parent = new NavigationViewItem { Content = "Untargeted" };
        _ = parent.MenuItems.Add(new NavigationViewItem("Nested", typeof(Grid)));
        _ = parent.MenuItems.Add(new());
        _ = scene.View.MenuItems.Add(parent);
        _ = scene.View.MenuItems.Add(new NavigationViewItem(" ", typeof(Canvas)));
        scene.View.AutoSuggestBox = search;
        scene.Load();
        var listed = Join(search.OriginalItemsSource);
        search.Query("Text");
        var queried = scene.Selected;
        search.Choose(SettingsTitle);
        var chosen = scene.Selected;
        search.Choose(new());
        search.Query("no such page");
        var nested = scene.View.Find(scene.View.MenuItems, "Nested");
        var absent = scene.View.Find(scene.View.MenuItems, "Absent") || scene.View.Find(null, "Text");
        scene.View.SearchClick();
        var toggled = scene.View.IsPaneOpen;
        var other = new SearchProbe();
        scene.View.AutoSuggestBox = other;
        search.Query("Home");
        var ignored = scene.Selected;
        scene.View.AutoSuggestBox = null;
        other.Query("Home");
        scene.View.Suggest(null);
        var seen = ($"{listed} {queried} {chosen} {nested} {absent} {toggled} {ignored}");

        await Assert.That(seen).IsEqualTo("Home,Text,Button,Nested,Settings 1 3 True False False -1");
    }

    /// <summary>A breadcrumb bar that is replaced loses the path, and unloading lets go of both.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task BreadcrumbBar_Replaced_LetsGoOfThePath()
    {
        var scene = new Scene();
        var first = new BreadcrumbBar();
        var second = new BreadcrumbBar();
        scene.View.BreadcrumbBar = first;
        _ = scene.View.Navigate(scene.Items[0].Id);
        var held = first.ItemsSource is not null;
        scene.View.BreadcrumbBar = second;
        var released = first.ItemsSource is null && second.ItemsSource is not null;
        var own = new List<object>();
        second.ItemsSource = own;
        scene.View.Unload();
        var kept = ReferenceEquals(second.ItemsSource, own);
        scene.View.BreadcrumbBar = null;
        var seen = ($"{held} {released} {kept}");

        await Assert.That(seen).IsEqualTo("True True True");
    }

    /// <summary>Disposal can be repeated and leaves the journal alone.</summary>
    /// <param name="disposing">Whether managed resources are released first.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task Dispose_CanBeRepeated(bool disposing)
    {
        var scene = new Scene();
        scene.View.BreadcrumbBar = new();
        _ = scene.View.Navigate(scene.Items[0].Id);
        scene.View.Release(disposing);
        scene.View.Dispose();

        await Assert.That(scene.Selected).IsEqualTo(0);
    }

    /// <summary>An item with a view model that is not registered does not navigate.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Navigate_WithAnUnregisteredViewModel_DoesNothing()
    {
        var scene = new Scene();
        var item = new NavigationViewItem { Content = "Model", TargetViewModelType = typeof(PageSource) };
        _ = scene.View.MenuItems.Add(item);
        var invoked = 0;
        scene.View.ItemInvoked += (_, _) => invoked++;
        var byId = scene.View.Navigate(item.Id);
        scene.View.Invoke(item);
        scene.View.Invoke(new());
        _ = scene.View.Navigate(typeof(Grid));
        scene.View.Invoke(scene.Items[0]);
        var seen = ($"{byId} {invoked} {scene.Selected}");

        await Assert.That(seen).IsEqualTo("False 3 0");
    }

    /// <summary>The buttons of the template toggle the pane and go back, and a new template shows the page again.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Template_ButtonsToggleThePaneAndGoBack()
    {
        var seen = string.Empty;

        // The view is shown as itself: XAML cannot apply its style to a class that only the tests know.
        using var view = CreateShownView();
        _ = view.Navigate(typeof(Grid));
        await TestWindow.Show(view, async () =>
        {
            Microsoft.UI.Xaml.Controls.Button? Part(string name) => TestWindow.Find<Microsoft.UI.Xaml.Controls.Button>(view, name);
            _ = await TestWindow.WaitUntil(() => Part(ToggleName) is not null);
            _ = view.Navigate(typeof(Canvas));
            var open = view.IsPaneOpen;
            InvokeButton(Part(ToggleName)!);
            var toggled = await TestWindow.WaitUntil(() => view.IsPaneOpen != open);
            InvokeButton(Part("PART_BackButton")!);
            var back = await TestWindow.WaitUntil(() => !view.CanGoBack);
            var template = view.Template;
            view.Template = new();
            _ = view.ApplyTemplate();
            view.Template = template;
            _ = view.ApplyTemplate();
            var again = await TestWindow.WaitUntil(() => Part(ToggleName) is not null);
            seen = $"{toggled} {back} {again}";
        });

        await Assert.That(seen).IsEqualTo("True True True");
    }

    /// <summary>Every display mode gives the view a template, and the fluent mode hides the pane buttons.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task PaneDisplayMode_AdjustsThePaneButtons()
    {
        List<string> seen = [];
        using var view = CreateShownView();
        view.PaneTitle = "Pages";
        await TestWindow.Show(view, async () =>
        {
            foreach (var mode in Enum.GetValues<NavigationViewPaneDisplayMode>())
            {
                view.IsPaneToggleVisible = true;
                view.PaneDisplayMode = mode;
                _ = view.ApplyTemplate();
                _ = await TestWindow.WaitUntil(() => view.ActualWidth > 0D);
                view.IsPaneOpen = false;
                view.IsPaneOpen = true;
                ExposedView.State(view);
                seen.Add($"{mode}:{view.IsPaneToggleVisible}");
            }

            ExposedView.State(null);
        });

        seen.Sort(StringComparer.Ordinal);
        await Assert.That(string.Join(" ", seen))
            .IsEqualTo("Bottom:True Left:True LeftFluent:False LeftMinimal:True Top:True");
    }

    /// <summary>Creates a view of the library with one menu item and one footer item.</summary>
    /// <returns>The view.</returns>
    private static NavigationView CreateShownView()
    {
        var view = new NavigationView();
        _ = view.MenuItems.Add(new NavigationViewItem("Home", typeof(Border)));
        _ = view.FooterMenuItems.Add(new NavigationViewItem(SettingsTitle, typeof(CheckBox)));
        return view;
    }

    /// <summary>Joins the text of items.</summary>
    /// <param name="items">The items.</param>
    /// <returns>The texts, separated by commas.</returns>
    private static string Join(object items)
    {
        List<object> all = [];
        foreach (var item in (IEnumerable)items)
        {
            all.Add(item);
        }

        return string.Join(",", all);
    }

    /// <summary>Runs one command against the view.</summary>
    /// <param name="scene">The view and its items.</param>
    /// <param name="command">The command.</param>
    /// <param name="item">The item the command names.</param>
    /// <returns>What the view answered.</returns>
    private static bool Apply(Scene scene, Command command, int item)
    {
        var view = scene.View;
        var target = scene.Items[item];
        switch (command)
        {
            case Command.ById:
                {
                    return view.Navigate(target.Id);
                }

            case Command.ByTag:
                {
                    return view.Navigate(target.TargetPageTag!);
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

            case Command.Replace:
                {
                    return view.ReplaceContent(new Grid());
                }

            default:
                {
                    return view.Navigate(target.TargetPageType!);
                }
        }
    }

    /// <summary>Presses a button.</summary>
    /// <param name="button">The button.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void InvokeButton(Microsoft.UI.Xaml.Controls.Button button) =>
        ((IInvokeProvider)new ButtonAutomationPeer(button).GetPattern(PatternInterface.Invoke)).Invoke();

    /// <summary>A generated command and the item it names.</summary>
    /// <param name="Kind">The command.</param>
    /// <param name="Item">The index of the item.</param>
    private readonly record struct CommandStep(Command Kind, int Item);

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

                case Command.Clear:
                    {
                        _entries.Clear();
                        _current = -1;
                        return true;
                    }

                case Command.Cancelled:
                    {
                        return false;
                    }

                case Command.Replace:
                    {
                        return true;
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
        internal bool Matches(Scene scene) =>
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
        /// <returns>False when there is no such entry.</returns>
        private bool Move(int next)
        {
            if (next < 0 || next >= _entries.Count)
            {
                return false;
            }

            _current = next;
            _selected = _entries[next];
            return true;
        }
    }

    /// <summary>A view with four menu items, the last of them in the footer.</summary>
    private sealed class Scene
    {
        /// <summary>Initializes a new instance of the <see cref="Scene"/> class.</summary>
        internal Scene()
        {
            Items =
            [
                Item("Home", typeof(Border)),
                Item("Text", typeof(TextBlock)),
                Item("Button", typeof(Button)),
                Item(SettingsTitle, typeof(CheckBox)),
            ];
            View = new();
            for (var i = 0; i < Items.Count - 1; i++)
            {
                _ = View.MenuItems.Add(Items[i]);
            }

            _ = View.FooterMenuItems.Add(Items[^1]);
        }

        /// <summary>Gets the view.</summary>
        internal ExposedView View { get; }

        /// <summary>Gets the items, the footer item last.</summary>
        internal List<NavigationViewItem> Items { get; }

        /// <summary>Gets the position of the selected item.</summary>
        internal int Selected
        {
            get
            {
                for (var i = 0; i < Items.Count; i++)
                {
                    if (ReferenceEquals(Items[i], View.SelectedItem))
                    {
                        return i;
                    }
                }

                return -1;
            }
        }

        /// <summary>Gives the view a breadcrumb bar, so that the path can be read.</summary>
        internal void Load() => View.BreadcrumbBar ??= new();

        /// <summary>Reads the path as the breadcrumb bar shows it.</summary>
        /// <returns>The titles, the root first.</returns>
        internal string Trail()
        {
            Load();
            return Join(View.BreadcrumbBar!.ItemsSource);
        }

        /// <summary>Gets the titles of items.</summary>
        /// <param name="path">The positions of the items.</param>
        /// <returns>The titles.</returns>
        internal string Titles(List<int> path)
        {
            List<object> titles = [];
            foreach (var position in path)
            {
                titles.Add(Items[position].Content!);
            }

            return Join(titles);
        }

        /// <summary>Gets the first breadcrumb.</summary>
        /// <returns>The breadcrumb.</returns>
        internal object? FirstCrumb()
        {
            var crumbs = ((IEnumerable)View.BreadcrumbBar!.ItemsSource).GetEnumerator();
            using var owned = crumbs as IDisposable;
            return crumbs.MoveNext() ? crumbs.Current : null;
        }

        /// <summary>Creates a menu item whose tag is its title.</summary>
        /// <param name="title">The title.</param>
        /// <param name="page">The page type.</param>
        /// <returns>The item.</returns>
        private static NavigationViewItem Item(string title, Type page) => new(title, page) { TargetPageTag = title };
    }

    /// <summary>Reaches the members that a derived view can use.</summary>
    private sealed class ExposedView : NavigationView
    {
        /// <summary>Gets the pane toggle button of the template.</summary>
        internal Microsoft.UI.Xaml.Controls.Button? Toggle => ToggleButton;

        /// <summary>Gets the back button of the template.</summary>
        internal Microsoft.UI.Xaml.Controls.Button? Back => BackButton;

        /// <summary>Applies the pane visual state.</summary>
        /// <param name="view">The view.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static void State(NavigationView? view) => UpdateVisualState(view!);

        /// <summary>Clicks a breadcrumb.</summary>
        /// <param name="item">The breadcrumb.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Click(object? item) => BreadcrumbBarOnItemClicked(null, item is null ? null! : new(item, 0));

        /// <summary>Deactivates items.</summary>
        /// <param name="list">The items.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Deactivate(IEnumerable? list) => DeactivateMenuItems(list!);

        /// <summary>Registers items.</summary>
        /// <param name="list">The items.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Register(IEnumerable? list) => AddItemsToDictionaries(list!);

        /// <summary>Registers both menus.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void RegisterAll() => AddItemsToDictionaries();

        /// <summary>Applies the item template.</summary>
        /// <param name="list">The items.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Retemplate(IList? list) => UpdateMenuItemsTemplate(list!);

        /// <summary>Applies the item template to both menus.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void RetemplateAll() => UpdateMenuItemsTemplate();

        /// <summary>Lists suggestions.</summary>
        /// <param name="list">The items.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Suggest(IEnumerable? list) => AddItemsToAutoSuggestBoxItems(list!);

        /// <summary>Navigates to a suggestion.</summary>
        /// <param name="list">The items.</param>
        /// <param name="label">The suggestion.</param>
        /// <returns>Whether it was found.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal bool Find(IEnumerable? list, string label) => NavigateToMenuItemFromAutoSuggestBox(list!, label);

        /// <summary>Clicks the search button.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void SearchClick() => AutoSuggestBoxSymbolButtonOnClick(this, new());

        /// <summary>Clicks an item of the menu.</summary>
        /// <param name="item">The item.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Invoke(NavigationViewItem item) => OnNavigationViewItemClick(item);

        /// <summary>Unloads the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Unload() => OnUnloaded(this, new());

        /// <summary>Disposes as a derived view would.</summary>
        /// <param name="disposing">Whether managed resources are released.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Release(bool disposing) => Dispose(disposing);
    }

    /// <summary>A search box whose answers can be raised.</summary>
    private sealed class SearchProbe : AutoSuggestBox
    {
        /// <summary>Submits a query.</summary>
        /// <param name="text">The query.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Query(string text) => OnQuerySubmitted(text);

        /// <summary>Chooses a suggestion.</summary>
        /// <param name="item">The suggestion.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Choose(object item) => OnSuggestionChosen(item);
    }

    /// <summary>Supplies pages and counts how often it was asked.</summary>
    /// <param name="hasPages">Whether a page is returned.</param>
    private sealed class PageSource(bool hasPages) : IServiceProvider, IPageService
    {
        /// <summary>Gets the number of requests.</summary>
        internal int Requests { get; private set; }

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public object? GetService(Type serviceType) => GetPage(serviceType);

        /// <inheritdoc/>
        public T? GetPage<T>(PageNavigationRequest<T> request)
            where T : class => GetPage(typeof(T)) as T;

        /// <inheritdoc/>
        public FrameworkElement? GetPage(Type pageType)
        {
            Requests++;
            return hasPages ? new Border() : null;
        }
    }
}
