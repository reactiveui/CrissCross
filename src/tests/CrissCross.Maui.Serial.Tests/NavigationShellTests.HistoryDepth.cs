// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Maui.Controls;

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Maui;
#else
using CrissCross.Maui;
#endif

using static CrissCross.Maui.Tests.NavigationShellDoubles;

namespace CrissCross.Maui.Tests;

/// <summary>Exercises a limited history against the platform navigation stack.</summary>
public sealed partial class NavigationShellTests
{
    /// <summary>A history limit small enough to reach.</summary>
    private const int ShortHistory = 3;

    /// <summary>Verifies pages the application pushes itself also leave the stack when the history drops them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PlatformPush_BeyondTheLimit_RemovesTheOldestViews()
    {
        var original = RoutedNavigationEngine.DefaultMaximumHistoryDepth;
        try
        {
            RoutedNavigationEngine.DefaultMaximumHistoryDepth = ShortHistory;
            var (shell, _) = ShellHarness.CreateShownShell(new ContentPage());
            using var owner = shell;
            var plain = new ContentPage();
            await shell.Navigation.PushAsync(plain);
            List<TestPage> pages = [];
            for (var i = 0; i <= ShortHistory; i++)
            {
                var page = new TestPage { ViewModel = new() };
                pages.Add(page);
                await shell.Navigation.PushAsync(page);
            }

            var stack = shell.Navigation.NavigationStack;

            // The root and the page the history never recorded stay; the oldest view is gone.
            await Assert.That(stack.Count).IsEqualTo(ShortHistory + TwoEntries);
            await Assert.That(ReferenceEquals(stack[1], plain)).IsTrue();
            await Assert.That(stack).DoesNotContain(pages[0]);
            await Assert.That(ReferenceEquals(shell.CurrentPage, pages[^1])).IsTrue();
        }
        finally
        {
            RoutedNavigationEngine.DefaultMaximumHistoryDepth = original;
        }
    }

    /// <summary>Verifies going all the way back ends on the oldest view still in the history, not on the root page.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigateBack_AfterTheHistoryDroppedEntries_EndsOnTheOldestView()
    {
        var original = RoutedNavigationEngine.DefaultMaximumHistoryDepth;
        try
        {
            RoutedNavigationEngine.DefaultMaximumHistoryDepth = ShortHistory;
            var (shell, _) = ShellHarness.CreateShownShell(new ContentPage());
            using var owner = shell;
            List<TestPage> pages = [];
            for (var i = 0; i <= ShortHistory + 1; i++)
            {
                pages.Add(new());
                _ = ShellHarness.Show(shell, pages[i]);
            }

            var stacked = shell.Navigation.NavigationStack.Count;
            while (shell.CanNavigateBack == true)
            {
                _ = shell.NavigateBack();
            }

            await Assert.That(stacked).IsEqualTo(ShortHistory + 1);
            await Assert.That(ReferenceEquals(shell.CurrentPage, pages[^ShortHistory])).IsTrue();
        }
        finally
        {
            RoutedNavigationEngine.DefaultMaximumHistoryDepth = original;
        }
    }
}
