// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Maui.Controls;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Maui;
#else
using CrissCross.Maui;
#endif

using static CrissCross.Maui.Tests.NavigationShellDoubles;

namespace CrissCross.Maui.Tests;

/// <summary>Exercises the MAUI navigation shell against the platform navigation stack.</summary>
public sealed partial class NavigationShellTests
{
    /// <summary>Verifies the first request of an empty history keeps the root page on screen.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FirstNavigation_KeepsRootPage()
    {
        using var root = new TestPage();
        var (shell, _) = ShellHarness.CreateShownShell(root);
        using var owner = shell;
        using var next = new TestPage();

        _ = ShellHarness.Show(shell, next);

        await Assert.That(ReferenceEquals(shell.CurrentPage, root)).IsTrue();
        await Assert.That(shell.NavigationStack.Count).IsEqualTo(1);
    }

    /// <summary>Verifies a root page that has a view model joins the history when shown, so the first request pushes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShownRootPageWithViewModel_IsRecordedAndTheFirstRequestPushes()
    {
        using var initial = new TestViewModel();
        using var root = new TestPage { ViewModel = initial };
        var (shell, _) = ShellHarness.CreateShownShell(root);
        using var owner = shell;
        using var next = new TestPage();

        _ = ShellHarness.Show(shell, next);

        await Assert.That(ReferenceEquals(shell.CurrentPage, next)).IsTrue();
        await Assert.That(shell.NavigationStack.Count).IsEqualTo(TwoEntries);
    }

    /// <summary>Verifies requests made before the shell is in a window are recorded once when its events arrive.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigation_BeforeTheShellIsShown_IsRecordedOnce()
    {
        using var shell = new NavigationShell { Name = ShellHarness.NewShellName() };
        using var root = new TestPage();
        shell.Items.Add(new ShellContent { Content = root });
        using var first = new TestPage();
        using var second = new TestPage();
        _ = ShellHarness.Show(shell, first);
        _ = ShellHarness.Show(shell, second);

        ShellHarness.ShowInWindow(shell);

        await Assert.That(shell.NavigationStack.Count).IsEqualTo(TwoEntries);
    }

    /// <summary>Verifies a shell with no items completes each kind of navigation without moving a page.</summary>
    /// <param name="historyCount">The number of requests in the history.</param>
    /// <param name="navigationType">The direction of the navigation.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(1, NavigationType.New)]
    [Arguments(TwoEntries, NavigationType.New)]
    [Arguments(TwoEntries, NavigationType.Back)]
    public async Task Navigation_WithoutItems_CompletesWithoutMovingAPage(int historyCount, NavigationType navigationType)
    {
        using var shell = new NavigationShell { Name = ShellHarness.NewShellName() };
        using var page = new TestPage();
        for (var i = 0; i < historyCount; i++)
        {
            _ = ShellHarness.Show(shell, page);
        }

        await shell.GotoPageAsync(page, navigationType);

        await Assert.That(shell.NavigationStack.Count).IsEqualTo(historyCount);
        await Assert.That(shell.CurrentPage).IsNull();
        await Assert.That(page.Parent).IsNull();
    }

    /// <summary>Verifies a request made before the shell has items is recorded once, and later page changes still count.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigation_BeforeTheFirstItem_IsRecordedOnce()
    {
        using var shell = new NavigationShell { Name = ShellHarness.NewShellName() };
        using var requested = new TestPage();
        _ = ShellHarness.Show(shell, requested);
        using var rootViewModel = new TestViewModel();
        using var root = new TestPage { ViewModel = rootViewModel };
        shell.Items.Add(new ShellContent { Content = root });
        ShellHarness.ShowInWindow(shell);
        var afterFirstItem = shell.NavigationStack.Count;
        using var pushedViewModel = new TestViewModel();
        using var pushed = new TestPage { ViewModel = pushedViewModel };

        await shell.Navigation.PushAsync(pushed);

        await Assert.That(afterFirstItem).IsEqualTo(1);
        await Assert.That(shell.NavigationStack.Count).IsEqualTo(TwoEntries);
    }

    /// <summary>Verifies later requests push the page, and going back pops it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigation_PushesAndPopsPages()
    {
        using var root = new TestPage();
        var (shell, _) = ShellHarness.CreateShownShell(root);
        using var owner = shell;
        using var first = new TestPage();
        using var second = new TestPage();
        using var third = new TestPage();
        _ = ShellHarness.Show(shell, first);
        var secondViewModel = ShellHarness.Show(shell, second);
        _ = ShellHarness.Show(shell, third);
        var pushed = shell.CurrentPage;

        var restored = shell.NavigateBack();
        var afterBack = shell.CurrentPage;
        _ = shell.NavigateBack();

        await Assert.That(ReferenceEquals(pushed, third)).IsTrue();
        await Assert.That(ReferenceEquals(restored, secondViewModel)).IsTrue();
        await Assert.That(ReferenceEquals(afterBack, second)).IsTrue();
        await Assert.That(ReferenceEquals(shell.CurrentPage, root)).IsTrue();
        await Assert.That(shell.NavigationStack.Count).IsEqualTo(1);
    }

    /// <summary>Verifies a view that is not a page is recorded without moving the platform stack.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigation_ToViewThatIsNotAPage_LeavesThePageShown()
    {
        using var root = new TestPage();
        var (shell, _) = ShellHarness.CreateShownShell(root);
        using var owner = shell;

        _ = ShellHarness.Show(shell, new PlainView());

        await Assert.That(ReferenceEquals(shell.CurrentPage, root)).IsTrue();
        await Assert.That(shell.NavigationStack.Count).IsEqualTo(1);
    }

    /// <summary>Verifies a page asks for animation unless it, or a base page, is marked against it.</summary>
    /// <param name="pageType">The page to push.</param>
    /// <param name="animated">Whether the push should be animated.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("TestPage", true)]
    [Arguments("StillPage", false)]
    [Arguments("DerivedStillPage", false)]
    public async Task Navigation_HonorsDisabledAnimationMarkers(string pageType, bool animated)
    {
        using var root = new TestPage();
        var (shell, recorded) = ShellHarness.CreateShownShell(root);
        using var owner = shell;
        using var first = new TestPage();
        using var page = CreatePage(pageType);
        _ = ShellHarness.Show(shell, first);

        _ = ShellHarness.Show(shell, page);

        await Assert.That(recorded.Count).IsEqualTo(1);
        await Assert.That(recorded[0]).IsEqualTo(animated);
    }

    /// <summary>Verifies a page the application pushes itself joins the history.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PlatformPush_RecordsThePageViewModel()
    {
        using var root = new TestPage();
        var (shell, _) = ShellHarness.CreateShownShell(root);
        using var owner = shell;
        using var first = new TestPage();
        _ = ShellHarness.Show(shell, first);
        using var pushedViewModel = new TestViewModel();
        using var pushed = new TestPage { ViewModel = pushedViewModel };

        await shell.Navigation.PushAsync(pushed);

        await Assert.That(shell.NavigationStack.Count).IsEqualTo(TwoEntries);
        await Assert.That(shell.CanNavigateBack).IsTrue();
        await Assert.That(ReferenceEquals(pushed.ViewModel, pushedViewModel)).IsTrue();
    }

    /// <summary>Verifies a pushed page without a view model receives the active one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PlatformPush_OfPageWithoutViewModel_AssignsTheActiveViewModel()
    {
        using var root = new TestPage();
        var (shell, _) = ShellHarness.CreateShownShell(root);
        using var owner = shell;
        using var first = new TestPage();
        var active = ShellHarness.Show(shell, first);
        using var pushed = new TestPage();

        await shell.Navigation.PushAsync(pushed);

        await Assert.That(ReferenceEquals(pushed.ViewModel, active)).IsTrue();
    }

    /// <summary>Verifies pushes of pages that have no view model, or are not views, record nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PlatformPush_WithNothingToRecord_LeavesHistoryEmpty()
    {
        var (shell, _) = ShellHarness.CreateShownShell(new ContentPage());
        using var owner = shell;
        using var empty = new TestPage();

        await shell.Navigation.PushAsync(new ContentPage());
        await shell.Navigation.PushAsync(empty);

        await Assert.That(shell.NavigationStack).IsEmpty();
    }

    /// <summary>Verifies switching to another shell item records the view model of its page.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShellItemChange_RecordsTheNewPageViewModel()
    {
        using var root = new TestPage();
        var (shell, _) = ShellHarness.CreateShownShell(root);
        using var owner = shell;
        using var viewModel = new TestViewModel();
        using var other = new TestPage { ViewModel = viewModel };
        shell.Items.Add(new ShellContent { Content = other });

        shell.CurrentItem = shell.Items[1];

        await Assert.That(ReferenceEquals(shell.CurrentPage, other)).IsTrue();
        await Assert.That(ShellHarness.History(shell)).IsEqualTo(nameof(TestViewModel));
    }

    /// <summary>Verifies going back on the platform drops the newest history entry.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PlatformPop_AfterHostNavigation_TrimsHistory()
    {
        using var root = new TestPage();
        var (shell, _) = ShellHarness.CreateShownShell(root);
        using var owner = shell;
        using var first = new TestPage();
        using var second = new TestPage();
        _ = ShellHarness.Show(shell, first);
        _ = ShellHarness.Show(shell, second);

        _ = await shell.Navigation.PopAsync();

        await Assert.That(shell.NavigationStack.Count).IsEqualTo(1);
        await Assert.That(shell.CanNavigateBack).IsFalse();
    }

    /// <summary>Verifies a platform page change is still recorded after a request that moved no platform page.</summary>
    /// <param name="useViewThatIsNotAPage">Whether the request shows a view that is not a page, or the root page.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task PlatformPush_AfterRequestThatMovedNoPage_IsRecorded(bool useViewThatIsNotAPage)
    {
        using var root = new TestPage();
        var (shell, _) = ShellHarness.CreateShownShell(root);
        using var owner = shell;
        using var page = new TestPage();
        IViewFor view = useViewThatIsNotAPage ? new PlainView() : page;
        _ = ShellHarness.Show(shell, view);
        using var pushedViewModel = new TestViewModel();
        using var pushed = new TestPage { ViewModel = pushedViewModel };

        await shell.Navigation.PushAsync(pushed);

        await Assert.That(shell.NavigationStack.Count).IsEqualTo(TwoEntries);
    }

    /// <summary>Verifies the shell cancels platform back navigation when it has no earlier entry.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PlatformPop_WithoutEarlierEntry_IsCancelled()
    {
        var (shell, _) = ShellHarness.CreateShownShell(new ContentPage());
        using var owner = shell;
        var pushed = new ContentPage();
        await shell.Navigation.PushAsync(pushed);

        _ = await shell.Navigation.PopAsync();

        await Assert.That(ReferenceEquals(shell.CurrentPage, pushed)).IsTrue();
    }

    /// <summary>Verifies the shell does not cancel its own return to the root page while it has no earlier entry.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigateAndReset_OverPagesOutsideTheHistory_ReturnsToTheRootPage()
    {
        var root = new ContentPage();
        var (shell, _) = ShellHarness.CreateShownShell(root);
        using var owner = shell;
        await shell.Navigation.PushAsync(new ContentPage());
        using var viewModel = new TestViewModel();
        using var view = new TestPage();

        shell.NavigateAndReset(new(viewModel, view, null, null, NavigationType.New));

        await Assert.That(ReferenceEquals(shell.CurrentPage, root)).IsTrue();
    }

    /// <summary>Verifies a disposed shell no longer follows platform navigation.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_StopsFollowingPlatformNavigation()
    {
        using var root = new TestPage();
        var (shell, _) = ShellHarness.CreateShownShell(root);
        shell.Dispose();
        using var viewModel = new TestViewModel();
        using var pushed = new TestPage { ViewModel = viewModel };

        await shell.Navigation.PushAsync(pushed);

        await Assert.That(shell.NavigationStack).IsEmpty();
    }

    /// <summary>Verifies refresh shows the current view again when the shell has no page.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Refresh_WithoutPage_ShowsTheCurrentViewAgain()
    {
        using var shell = new NavigationShell { Name = ShellHarness.NewShellName() };
        shell.Setup();
        using var view = new TestPage();
        _ = ShellHarness.Show(shell, view);

        shell.Refresh();

        await Assert.That(shell.NavigationStack.Count).IsEqualTo(1);
        await Assert.That(shell.CurrentPage).IsNull();
    }
}
