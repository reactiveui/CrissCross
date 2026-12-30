// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Splat;

#if REACTIVE_SHIM
using CrissCross.Reactive;
using CrissCross.Reactive.WinUI.UI.Controls;
using Border = Microsoft.UI.Xaml.Controls.Border;
using Button = Microsoft.UI.Xaml.Controls.Button;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using NavigationView = CrissCross.Reactive.WinUI.UI.Controls.NavigationView;
using NavigationViewItem = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewItem;
using NavigationViewPaneDisplayMode = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewPaneDisplayMode;
using SymbolIcon = CrissCross.Reactive.WinUI.UI.Controls.SymbolIcon;
using TextBlock = Microsoft.UI.Xaml.Controls.TextBlock;
using TitleBar = CrissCross.Reactive.WinUI.UI.Controls.TitleBar;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Border = Microsoft.UI.Xaml.Controls.Border;
using Button = Microsoft.UI.Xaml.Controls.Button;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using NavigationView = CrissCross.WinUI.UI.Controls.NavigationView;
using NavigationViewItem = CrissCross.WinUI.UI.Controls.NavigationViewItem;
using NavigationViewPaneDisplayMode = CrissCross.WinUI.UI.Controls.NavigationViewPaneDisplayMode;
using SymbolIcon = CrissCross.WinUI.UI.Controls.SymbolIcon;
using TextBlock = Microsoft.UI.Xaml.Controls.TextBlock;
using TitleBar = CrissCross.WinUI.UI.Controls.TitleBar;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the journal after cancellations and removals, and the items that open view models.</summary>
public sealed partial class NavigationViewPropertyTests
{
    /// <summary>The text of an item that opens a view model.</summary>
    private const string ModelText = "Model";

    /// <summary>A compact pane width that differs from the open one.</summary>
    private const double CompactLength = 2D;

    /// <summary>A page without a menu item is not remembered when a handler cancels it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigate_CancelledWithoutAMenuItem_CanBeAskedAgain()
    {
        var scene = new Scene();
        var cancel = true;
        scene.View.Navigating += (_, args) => args.Cancel = cancel;

        var cancelled = scene.View.Navigate(typeof(Grid));
        cancel = false;
        var accepted = scene.View.Navigate(typeof(Grid));

        await Assert.That(cancelled).IsFalse();
        await Assert.That(accepted).IsTrue();
        await Assert.That(scene.View.CanGoBack).IsFalse();
    }

    /// <summary>Going back to the page that is already shown, after the pages between were removed, only moves the journal.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GoBack_ToTheShownPage_MovesTheJournalOnly()
    {
        var scene = new Scene();
        _ = scene.View.Navigate(scene.Items[0].Id);
        _ = scene.View.Navigate(scene.Items[1].Id);
        _ = scene.View.Navigate(scene.Items[0].Id);
        scene.View.MenuItems.Remove(scene.Items[1]);
        var navigations = 0;
        scene.View.Navigated += (_, _) => navigations++;

        var went = scene.View.GoBack();

        await Assert.That(went).IsTrue();
        await Assert.That(navigations).IsEqualTo(0);
        await Assert.That(scene.View.CanGoBack).IsFalse();
        await Assert.That(scene.View.CanGoForward).IsTrue();
        await Assert.That(scene.Selected).IsEqualTo(0);
    }

    /// <summary>A saved path through a removed item is not restored.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MenuItems_Removed_LeaveSavedPaths()
    {
        var scene = new Scene();
        scene.Load();
        _ = scene.View.Navigate(scene.Items[0].Id);
        _ = scene.View.NavigateWithHierarchy(scene.Items[1].TargetPageType!);
        _ = scene.View.Navigate(scene.Items[2].Id);
        scene.View.MenuItems.Remove(scene.Items[0]);

        var went = scene.View.GoBack();

        await Assert.That(went).IsTrue();
        await Assert.That(scene.Trail()).IsEqualTo("Text");
    }

    /// <summary>Only the first side button goes back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HandlePointerPress_GoesBackForTheBackButtonOnly()
    {
        var scene = new Scene();
        _ = scene.View.Navigate(scene.Items[0].Id);
        _ = scene.View.Navigate(scene.Items[1].Id);

        var other = scene.View.HandlePointerPress(false);
        var stayed = scene.Selected;
        var back = scene.View.HandlePointerPress(true);

        await Assert.That($"{other} {stayed} {back} {scene.Selected}").IsEqualTo("False 1 True 0");
    }

    /// <summary>An item with a view model opens it in the named host and is selected once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Invoke_AViewModelItem_AsksItsHost()
    {
        var host = RecordingNavigationHost.Register();
        AppLocator.CurrentMutable.RegisterConstant(new HostedViewModel());
        var scene = new Scene();
        var item = new NavigationViewItem { Content = ModelText, TargetViewModelType = typeof(HostedViewModel), TargetHostName = host.Name };
        _ = scene.View.MenuItems.Add(item);
        var selections = 0;
        scene.View.SelectionChanged += (_, _) => selections++;

        scene.View.Invoke(item);
        scene.View.Invoke(item);

        await Assert.That(host.NavigationStack.Count).IsGreaterThanOrEqualTo(1);
        await Assert.That(scene.View.SelectedItem).IsSameReferenceAs(item);
        await Assert.That(item.IsActive).IsTrue();
        await Assert.That(selections).IsEqualTo(1);
    }

    /// <summary>An item that names a host which does not exist does not navigate.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigate_AViewModelItemWithoutItsHost_DoesNothing()
    {
        AppLocator.CurrentMutable.RegisterConstant(new HostedViewModel());
        var scene = new Scene();
        var missing = $"missing-{Guid.NewGuid():N}";
        var item = new NavigationViewItem { Content = ModelText, TargetViewModelType = typeof(HostedViewModel), TargetHostName = missing };
        _ = scene.View.MenuItems.Add(item);

        var went = scene.View.Navigate(item.Id);

        await Assert.That(went).IsFalse();
        await Assert.That(scene.View.SelectedItem).IsNull();
    }

    /// <summary>A page whose data context is the view model of an item selects that item, wherever it is in the menus.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigate_APageWithAViewModel_SelectsItsItem()
    {
        var scene = new Scene();
        var parent = new NavigationViewItem { Content = "Parent" };
        var child = new NavigationViewItem { Content = ModelText, TargetViewModelType = typeof(HostedViewModel) };
        _ = parent.MenuItems.Add(child);
        _ = scene.View.FooterMenuItems.Add(parent);
        var selections = 0;
        scene.View.SelectionChanged += (_, _) => selections++;

        _ = scene.View.Navigate(typeof(Grid), new HostedViewModel());
        var selected = await TestWindow.WaitUntil(() => ReferenceEquals(scene.View.SelectedItem, child));
        _ = scene.View.Navigate(typeof(Canvas), new HostedViewModel());
        await Dispatched(scene.View);

        await Assert.That(selected).IsTrue();
        await Assert.That(child.IsActive).IsTrue();
        await Assert.That(selections).IsEqualTo(1);
    }

    /// <summary>A data context that no item targets leaves the selection alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigate_APageWithAnotherDataContext_KeepsTheSelection()
    {
        var scene = new Scene();
        var model = new NavigationViewItem { Content = ModelText, TargetViewModelType = typeof(HostedViewModel) };
        _ = scene.View.MenuItems.Add(model);
        _ = scene.View.Navigate(scene.Items[0].Id);

        _ = scene.View.Navigate(typeof(Grid), new());
        await Dispatched(scene.View);

        await Assert.That(model.IsActive).IsFalse();
    }

    /// <summary>An item without a handler for its events still navigates.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Invoke_WithoutHandlers_StillNavigates()
    {
        var scene = new Scene();

        scene.View.Invoke(scene.Items[1]);

        await Assert.That(scene.Selected).IsEqualTo(1);
    }

    /// <summary>The search button works without a search box.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AutoSuggestBoxSymbolButtonOnClick_WithoutABox_TogglesThePane()
    {
        using var view = new ExposedView();
        var open = view.IsPaneOpen;

        view.SearchClick();

        await Assert.That(view.IsPaneOpen).IsEqualTo(!open);
    }

    /// <summary>The settings of a view can be held by another object without touching it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_OnAnotherObject_AreOnlyStored()
    {
        var other = new Grid();

        other.SetValue(NavigationView.IsPaneToggleVisibleProperty, false);
        other.SetValue(NavigationView.OpenPaneLengthProperty, 1D);
        other.SetValue(NavigationView.CompactPaneLengthProperty, CompactLength);
        other.SetValue(NavigationView.PaneTitleProperty, "Title");

        await Assert.That((bool)other.GetValue(NavigationView.IsPaneToggleVisibleProperty)).IsFalse();
        await Assert.That((double)other.GetValue(NavigationView.OpenPaneLengthProperty)).IsEqualTo(1D);
        await Assert.That((double)other.GetValue(NavigationView.CompactPaneLengthProperty)).IsEqualTo(CompactLength);
        await Assert.That((string)other.GetValue(NavigationView.PaneTitleProperty)).IsEqualTo("Title");
    }

    /// <summary>Leaving the fluent layout draws the icon of the active item as an outline again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PaneDisplayMode_LeavingLeftFluent_UnfillsTheActiveIcon()
    {
        using var view = new NavigationView { PaneDisplayMode = NavigationViewPaneDisplayMode.LeftFluent };
        var symbol = new NavigationViewItem("Filled", SymbolRegular.Home24, typeof(Grid));
        var glyph = new NavigationViewItem("Glyph", typeof(Canvas)) { Icon = new Microsoft.UI.Xaml.Controls.FontIcon { Glyph = "g" } };
        var idle = new NavigationViewItem("Idle", SymbolRegular.Home24, typeof(Border));
        _ = view.MenuItems.Add(symbol);
        _ = view.MenuItems.Add(glyph);
        _ = view.MenuItems.Add(idle);
        symbol.Activate(view);
        glyph.Activate(view);
        var filled = ((SymbolIcon)symbol.Icon!).Filled;

        view.PaneDisplayMode = NavigationViewPaneDisplayMode.Left;

        await Assert.That(filled).IsTrue();
        await Assert.That(((SymbolIcon)symbol.Icon!).Filled).IsFalse();
    }

    /// <summary>A title bar that arrives while the pane is closed gets the margin of the closed pane.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TitleBar_AssignedWithAClosedPane_GetsTheClosedMargin()
    {
        using var view = new NavigationView { IsPaneOpen = false };
        var bar = new TitleBar();

        view.TitleBar = bar;
        var assigned = bar.Margin;
        view.IsPaneOpen = true;
        var open = bar.Margin;
        view.IsPaneOpen = false;

        await Assert.That(assigned).IsEqualTo(bar.Margin);
        await Assert.That(assigned).IsNotEqualTo(open);
    }

    /// <summary>Waits until the work that a navigation queued on the view has run.</summary>
    /// <param name="view">The view.</param>
    /// <returns>A task representing the wait.</returns>
    private static async Task Dispatched(NavigationView view)
    {
        var done = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        _ = view.DispatcherQueue.TryEnqueue(Microsoft.UI.Dispatching.DispatcherQueuePriority.Low, () => done.TrySetResult());
        await Assert.That(await UiWait.Within(done.Task)).IsTrue();
    }

    /// <summary>A view model that navigation items target.</summary>
    private sealed class HostedViewModel : RxObject;
}
