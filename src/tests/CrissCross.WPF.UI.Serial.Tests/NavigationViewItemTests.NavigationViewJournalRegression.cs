// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using WpfControls = CrissCross.Reactive.WPF.UI.Controls;
#else
using WpfControls = CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>NavigationViewItem</c>.</summary>
public sealed class NavigationViewItemTests
{
    /// <summary>Verifies that WPF moves forward in history even if the target item is already on top of the stack.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task WpfGoForward_WhenRequestedJournalItemIsAlreadyStackTop_MovesJournalIndex()
    {
        var navigationView = ViewWithBothEntriesOnTheSameItem(backSteps: 2);
        var moved = navigationView.GoForward();

        var result = new JournalMoveResult(
            moved,
            navigationView.CanGoBack,
            navigationView.CanGoForward,
            navigationView.IsBackEnabled);

        await Assert.That(result.Moved).IsTrue();
        await Assert.That(result.CanGoForward).IsFalse();
        await Assert.That(result.CanGoBack).IsTrue();
        await Assert.That(result.IsBackEnabled).IsTrue();
    }

    /// <summary>Verifies that WPF moves back in history even if the target item is already on top of the stack.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task WpfGoBack_WhenRequestedJournalItemIsAlreadyStackTop_MovesJournalIndex()
    {
        var navigationView = ViewWithBothEntriesOnTheSameItem(backSteps: 0);
        var moved = navigationView.GoBack();

        var result = new JournalMoveResult(
            moved,
            navigationView.CanGoBack,
            navigationView.CanGoForward,
            navigationView.IsBackEnabled);

        await Assert.That(result.Moved).IsTrue();
        await Assert.That(result.CanGoForward).IsTrue();
        await Assert.That(result.CanGoBack).IsFalse();
        await Assert.That(result.IsBackEnabled).IsFalse();
    }

    /// <summary>
    /// Makes a view whose two history entries are both the item on screen: it visits one page, another and the first
    /// again, then takes the other page's item out of the menu.
    /// </summary>
    /// <param name="backSteps">How far to go back first: none leaves the view on the later entry, two on the earlier.</param>
    /// <returns>The view.</returns>
    private static TestWpfNavigationView ViewWithBothEntriesOnTheSameItem(int backSteps)
    {
        var kept = new WpfControls.NavigationViewItem("Kept", typeof(System.Windows.Controls.UserControl));
        var removed = new WpfControls.NavigationViewItem("Removed", typeof(System.Windows.Controls.Border));
        var navigationView = new TestWpfNavigationView();
        navigationView.BeginInit();
        _ = navigationView.MenuItems.Add(kept);
        _ = navigationView.MenuItems.Add(removed);
        navigationView.EndInit();
        _ = navigationView.Navigate(kept.Id);
        _ = navigationView.Navigate(removed.Id);
        _ = navigationView.Navigate(kept.Id);
        for (var step = 0; step < backSteps; step++)
        {
            _ = navigationView.GoBack();
        }

        navigationView.MenuItems.Remove(removed);
        return navigationView;
    }

    /// <summary>Supplies a WPF navigation control for history tests.</summary>
    private sealed class TestWpfNavigationView : WpfControls.NavigationView;

    /// <summary>Captures whether a history move succeeded and which directions remain available.</summary>
    /// <param name="Moved">Whether the requested history move succeeded.</param>
    /// <param name="CanGoBack">Whether an earlier entry remains available.</param>
    /// <param name="CanGoForward">Whether a later entry remains available.</param>
    /// <param name="IsBackEnabled">Whether the control enables its back button.</param>
    private sealed record JournalMoveResult(bool Moved, bool CanGoBack, bool CanGoForward, bool IsBackEnabled);
}
