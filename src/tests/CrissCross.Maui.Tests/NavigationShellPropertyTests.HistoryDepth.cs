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
    /// <summary>Verifies removing the pages of released views leaves the stack in step with a plain list.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PagesToRemove_AgreesWithAList()
    {
        Gen.Select(Moves(), Gen.Int[0, LargestDepth], Drawn.Of).Sample(static (moves, depth) =>
        {
            // The platform stack starts with its root, and the history with nothing.
            List<object?> stack = [null];
            List<object> history = [];
            var limit = depth;
            foreach (var (move, value) in moves)
            {
                if (move == Move.Limit)
                {
                    limit = value;
                }
                else if (move == Move.Back)
                {
                    BackOnModel(stack, history);
                }
                else
                {
                    ShowOnModel(stack, history, move == Move.Reset, Kept(limit));
                }

                if (!HoldsTheHistory(stack, history))
                {
                    return false;
                }
            }

            return true;
        });

        await Task.CompletedTask;
    }

    /// <summary>Shows a new view on a platform stack and history made of plain lists.</summary>
    /// <param name="stack">The platform stack.</param>
    /// <param name="history">The history.</param>
    /// <param name="reset">Whether to forget the history.</param>
    /// <param name="kept">The most entries the history keeps.</param>
    private static void ShowOnModel(List<object?> stack, List<object> history, bool reset, int kept)
    {
        var view = new PlainView();
        if (reset)
        {
            history.Clear();
        }

        history.Add(view);
        var excess = Math.Max(0, history.Count - kept);
        var released = history.GetRange(0, excess);
        history.RemoveRange(0, excess);
        if (history.Count == 1)
        {
            // The shell pops to the root for a lone entry, which the root page shows.
            stack.RemoveRange(1, stack.Count - 1);
            return;
        }

        stack.Add(view);
        foreach (var page in NavigationShell.PagesToRemove(stack, released))
        {
            _ = stack.Remove(page);
        }
    }

    /// <summary>Goes back on a platform stack and history made of plain lists.</summary>
    /// <param name="stack">The platform stack.</param>
    /// <param name="history">The history.</param>
    private static void BackOnModel(List<object?> stack, List<object> history)
    {
        if (history.Count <= 1)
        {
            return;
        }

        history.RemoveAt(history.Count - 1);
        if (stack.Count <= 1)
        {
            return;
        }

        stack.RemoveAt(stack.Count - 1);
    }

    /// <summary>Checks the pages above the root are the newest views of the history, all of them or all but the one the root shows.</summary>
    /// <param name="stack">The platform stack.</param>
    /// <param name="history">The history.</param>
    /// <returns>Whether they are.</returns>
    private static bool HoldsTheHistory(List<object?> stack, List<object> history)
    {
        var pushed = stack.Count - 1;
        if (pushed > history.Count || pushed < history.Count - 1)
        {
            return false;
        }

        for (var i = 0; i < pushed; i++)
        {
            if (!ReferenceEquals(stack[stack.Count - 1 - i], history[history.Count - 1 - i]))
            {
                return false;
            }
        }

        return true;
    }
}
