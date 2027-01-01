// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using Avalonia.Threading;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia;
using NavigationType = CrissCross.Reactive.NavigationType;
#else
using CrissCross.Avalonia;
#endif
using static CrissCross.Avalonia.Tests.NavigationTestDoubles;
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.Tests;

/// <summary>Property checks for <see cref="ViewModelRoutedViewHost"/>.</summary>
public sealed partial class ViewModelRoutedViewHostPropertyTests
{
    /// <summary>The step that shows a new view.</summary>
    private const int ShowView = 0;

    /// <summary>The step that takes the host out of its window.</summary>
    private const int TakeOut = 1;

    /// <summary>The step that puts the host back into its window.</summary>
    private const int PutBack = 2;

    /// <summary>The number of runs of a property that shows a window on each run.</summary>
    private const int WindowRuns = 30;

    /// <summary>Verifies the newest view is on screen whenever the host is in its window and off screen whenever it is not, in any order of moves.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<AvaloniaNavigationTestExecutor>]
    public async Task OnAttachedToVisualTreeAndOnDetachedFromVisualTree_ShowTheNewestViewOnlyInAWindow() =>
        await Assert.That(static () => Gen.Int[ShowView, PutBack].Array[0, MostViews].Sample(ShowsTheNewestViewOnlyInAWindow, iter: WindowRuns, threads: 1))
            .ThrowsNothing();

    /// <summary>Runs moves and views against a host in a window.</summary>
    /// <param name="steps">The steps.</param>
    /// <returns>Whether the newest view was on screen exactly while the host was in its window.</returns>
    private static bool ShowsTheNewestViewOnlyInAWindow(int[] steps)
    {
        // The owner registers its host, and is never shown, so the host is free to sit in a window of its own.
        var owner = CreateOwner(UniqueName("tree"), new());
        var host = owner.NavigationFrame!;
        var window = new Window { Content = host };
        window.Show();
        try
        {
            PageView<PageViewModel>? newest = null;
            var isRight = true;
            for (var i = 0; isRight && i < steps.Length; i++)
            {
                newest = Move(steps[i], host, window) ?? newest;
                isRight = IsOnScreenOnlyInAWindow(host, window, newest);
            }

            return isRight;
        }
        finally
        {
            window.Close();
            owner.Close();
        }
    }

    /// <summary>Does one step.</summary>
    /// <param name="step">The step.</param>
    /// <param name="host">The host.</param>
    /// <param name="window">The window of the host.</param>
    /// <returns>The view the step showed, if it showed one.</returns>
    private static PageView<PageViewModel>? Move(int step, ViewModelRoutedViewHost host, Window window)
    {
        if (step is TakeOut or PutBack)
        {
            window.Content = step == PutBack ? host : null;
            return null;
        }

        PageView<PageViewModel> view = new();
        host.Navigate(new(new PageViewModel(), view, null, null, NavigationType.New));
        return view;
    }

    /// <summary>Lets the window catch up, then gets whether the newest view is on screen exactly when the host is in its window.</summary>
    /// <param name="host">The host.</param>
    /// <param name="window">The window of the host.</param>
    /// <param name="newest">The newest view, if one was shown.</param>
    /// <returns>Whether the screen matches.</returns>
    private static bool IsOnScreenOnlyInAWindow(ViewModelRoutedViewHost host, Window window, PageView<PageViewModel>? newest)
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        if (newest is null)
        {
            return host.Content is null;
        }

        return ReferenceEquals(host.Content, newest)
            && ReferenceEquals(TopLevel.GetTopLevel(newest), window.Content is null ? null : window);
    }
}
