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
    /// <summary>Shows a new page on the shell and records it on the lists.</summary>
    /// <param name="shell">The shell.</param>
    /// <param name="history">The history.</param>
    /// <param name="pushed">The pages above the root.</param>
    /// <param name="reset">Whether to forget the history.</param>
    /// <param name="kept">The most entries the history keeps.</param>
    private static void Show(NavigationShell shell, List<TestPage> history, List<TestPage> pushed, bool reset, int kept)
    {
        var page = new TestPage();
        if (reset)
        {
            history.Clear();
            shell.NavigateAndReset(new(new TestViewModel(), page, null, null, NavigationType.New));
        }
        else
        {
            shell.Navigate(new(new TestViewModel(), page, null, null, NavigationType.New));
        }

        history.Add(page);
        history.RemoveRange(0, Math.Max(0, history.Count - kept));
        if (history.Count == 1)
        {
            pushed.Clear();
            return;
        }

        pushed.Add(page);
        pushed.RemoveRange(0, Math.Max(0, pushed.Count - history.Count));
    }
}
