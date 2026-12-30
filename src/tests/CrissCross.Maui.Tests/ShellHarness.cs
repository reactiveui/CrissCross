// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Maui;
#else
using CrissCross.Maui;
#endif

using static CrissCross.Maui.Tests.NavigationShellDoubles;

namespace CrissCross.Maui.Tests;

/// <summary>Creates the shells used by the navigation shell tests.</summary>
internal static class ShellHarness
{
    /// <summary>Creates a shell name that no other test uses.</summary>
    /// <returns>The name.</returns>
    internal static string NewShellName() => $"maui-shell-{Guid.NewGuid():N}";

    /// <summary>Creates a named, set up shell that shows a root page, and records the animation of each platform navigation.</summary>
    /// <param name="root">The page the shell starts on.</param>
    /// <returns>The shell and the recorded animation flags.</returns>
    internal static ShownShell CreateShownShell(Page root)
    {
        var shell = new NavigationShell { Name = NewShellName() };
        shell.Items.Add(new ShellContent { Content = root });
        var animated = new List<bool>();
        var section = (IShellSectionController)shell.CurrentItem.CurrentItem;
        section.NavigationRequested += (_, args) => animated.Add(args.Animated);
        shell.Setup();
        ShowInWindow(shell);
        return new(shell, animated);
    }

    /// <summary>Puts a shell in a window that has appeared, so MAUI raises its navigation events without a platform.</summary>
    /// <param name="shell">The shell.</param>
    internal static void ShowInWindow(Shell shell)
    {
        _ = new Window(shell) { Parent = new Application() };
        ((IPageController)shell).SendAppearing();
    }

    /// <summary>Requests a forward navigation to a view with a new view model.</summary>
    /// <param name="shell">The shell.</param>
    /// <param name="view">The view to show.</param>
    /// <returns>The view model.</returns>
    internal static TestViewModel Show(NavigationShell shell, IViewFor view)
    {
        var viewModel = new TestViewModel();
        shell.Navigate(new(viewModel, view, null, null, NavigationType.New));
        return viewModel;
    }

    /// <summary>Describes the history of a shell, oldest first.</summary>
    /// <param name="shell">The shell.</param>
    /// <returns>The view model type names.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string History(NavigationShell shell) => Describe(shell.NavigationStack);

    /// <summary>Describes view model types in order.</summary>
    /// <param name="types">The types.</param>
    /// <returns>The type names.</returns>
    internal static string Describe(IEnumerable<Type?> types)
    {
        var names = new List<string?>();
        foreach (var type in types)
        {
            names.Add(type?.Name);
        }

        return string.Join(',', names);
    }
}
