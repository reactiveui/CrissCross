// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.Maui.Controls;

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Maui;
#else
using CrissCross.Maui;
#endif

using static CrissCross.Maui.Tests.NavigationShellDoubles;

namespace CrissCross.Maui.Tests;

/// <summary>Checks that the platform stack keeps to a limited history.</summary>
public sealed partial class NavigationShellPropertyTests
{
    /// <summary>Verifies any limit, set as the default or on the shell, keeps the platform stack and page on screen in step
    /// with a plain list, and going all the way back ends on the oldest entry.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LimitedHistory_KeepsTheShellStackInStep()
    {
        var original = RoutedNavigationEngine.DefaultMaximumHistoryDepth;
        try
        {
            Gen.Select(Moves(), Gen.Int[0, LargestDepth], Gen.Bool, Drawn.Of).Sample(FollowsList, iter: MostMoves * LargestDepth, threads: 1);
        }
        finally
        {
            RoutedNavigationEngine.DefaultMaximumHistoryDepth = original;
        }

        await Task.CompletedTask;
    }

    /// <summary>Gives the shell its history limit, either as its own or as the default.</summary>
    /// <param name="shell">The shell.</param>
    /// <param name="onShell">Whether to set it on the shell.</param>
    /// <param name="limit">The limit.</param>
    private static void SetLimit(NavigationShell shell, bool onShell, int limit)
    {
        RoutedNavigationEngine.DefaultMaximumHistoryDepth = onShell ? 0 : limit;
        shell.MaximumHistoryDepth = onShell ? limit : null;
    }

    /// <summary>Checks the shell reports the limit it was given.</summary>
    /// <param name="shell">The shell.</param>
    /// <param name="onShell">Whether the limit was set on the shell.</param>
    /// <param name="limit">The limit.</param>
    /// <returns>Whether it does.</returns>
    private static bool HoldsOwnLimit(NavigationShell shell, bool onShell, int limit) =>
        shell.MaximumHistoryDepth == (onShell ? limit : null);

    /// <summary>Drives a shell and a list with the same moves.</summary>
    /// <param name="moves">The moves.</param>
    /// <param name="depth">The history limit at the start.</param>
    /// <param name="onShell">Whether the limit is set on the shell rather than as the default.</param>
    /// <returns>Whether the shell always agreed with the list.</returns>
    private static bool FollowsList(PageMove[] moves, int depth, bool onShell)
    {
        var root = new ContentPage();
        var shell = ShellHarness.CreateShownShell(root).Shell;
        using var owner = shell;
        SetLimit(shell, onShell, depth);
        List<TestPage> history = [];
        List<TestPage> pushed = [];
        var limit = depth;
        foreach (var (move, value) in moves)
        {
            if (move == Move.Limit)
            {
                limit = value;
                SetLimit(shell, onShell, value);
            }
            else if (move == Move.Back)
            {
                GoBack(shell, history, pushed);
            }
            else
            {
                Show(shell, history, pushed, move == Move.Reset, Kept(limit));
            }

            if (!Agrees(shell, root, history, pushed) || !HoldsOwnLimit(shell, onShell, limit))
            {
                return false;
            }
        }

        while (history.Count > 1)
        {
            GoBack(shell, history, pushed);
        }

        return Agrees(shell, root, history, pushed) && shell.NavigationStack.Count == history.Count;
    }

    /// <summary>Goes back on the shell and on the lists.</summary>
    /// <param name="shell">The shell.</param>
    /// <param name="history">The history.</param>
    /// <param name="pushed">The pages above the root.</param>
    private static void GoBack(NavigationShell shell, List<TestPage> history, List<TestPage> pushed)
    {
        _ = shell.NavigateBack();
        if (history.Count <= 1)
        {
            return;
        }

        history.RemoveAt(history.Count - 1);
        if (pushed.Count == 0)
        {
            return;
        }

        pushed.RemoveAt(pushed.Count - 1);
    }

    /// <summary>Compares the shell with the lists.</summary>
    /// <param name="shell">The shell.</param>
    /// <param name="root">The root page.</param>
    /// <param name="history">The history.</param>
    /// <param name="pushed">The pages above the root.</param>
    /// <returns>Whether the platform stack and the page on screen are as listed.</returns>
    private static bool Agrees(NavigationShell shell, Page root, List<TestPage> history, List<TestPage> pushed)
    {
        var stack = shell.Navigation.NavigationStack;
        if (stack.Count != pushed.Count + 1 || shell.NavigationStack.Count != history.Count)
        {
            return false;
        }

        for (var i = 0; i < pushed.Count; i++)
        {
            if (!ReferenceEquals(stack[i + 1], pushed[i]))
            {
                return false;
            }
        }

        return ReferenceEquals(shell.CurrentPage, pushed.Count == 0 ? root : pushed[pushed.Count - 1])
            && (pushed.Count == 0 || ReferenceEquals(pushed[pushed.Count - 1], history[history.Count - 1]));
    }
}
