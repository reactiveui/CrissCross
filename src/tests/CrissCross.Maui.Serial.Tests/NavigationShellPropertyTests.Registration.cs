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

/// <summary>Property tests for renaming, the bindable properties and page animation.</summary>
public sealed partial class NavigationShellPropertyTests
{
    /// <summary>The most changes of name in one sample.</summary>
    private const int MaximumRenames = 8;

    /// <summary>The change that disposes the shell instead of renaming it.</summary>
    private const int DisposeChange = 6;

    /// <summary>The first change that gives a name which is not blank.</summary>
    private const int FirstNamedChange = 3;

    /// <summary>The most pages shown in one sample.</summary>
    private const int MaximumPages = 8;

    /// <summary>The largest history limit given through the bindable property.</summary>
    private const int LargestBoundDepth = 5;

    /// <summary>Verifies the shell is found by its latest name only, completes requests made under it, ignores requests while
    /// it has no name, and stays out of the registry once disposed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Renaming_LeavesOnlyTheLatestNameRegisteredAndNavigable()
    {
        Gen.Select(Gen.Int[0, DisposeChange], Gen.Bool, static (change, useHostName) => new NameChange(change, useHostName)).Array[0, MaximumRenames].Sample(FollowsNames, threads: 1);

        await Task.CompletedTask;
    }

    /// <summary>Verifies the defaults, and that a limit set through the bindable property or its accessor bounds the history.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaximumHistoryDepthProperty_BoundsTheHistory()
    {
        var limit = Gen.OneOf(Gen.Const(static () => (int?)null), Gen.Int[-1, LargestBoundDepth].Select(static value => (int?)value));
        Gen.Select(limit, Gen.Int[0, MaximumPages], Gen.Bool, Drawn.Of).Sample(
            static (depth, requests, useProperty) =>
            {
                using var shell = new NavigationShell();
                if (!HasDefaults(shell))
                {
                    return false;
                }

                shell.Name = ShellHarness.NewShellName();
                if (useProperty)
                {
                    shell.SetValue(NavigationShell.MaximumHistoryDepthProperty, depth);
                }
                else
                {
                    shell.MaximumHistoryDepth = depth;
                }

                for (var i = 0; i < requests; i++)
                {
                    _ = ShellHarness.Show(shell, new PlainView());
                }

                var expected = depth is > 0 ? Math.Min(requests, Math.Max(TwoEntries, depth.Value)) : requests;
                return shell.MaximumHistoryDepth == depth
                    && (int?)shell.GetValue(NavigationShell.MaximumHistoryDepthProperty) == depth
                    && shell.NavigationStack.Count == expected;
            },
            threads: 1);

        await Task.CompletedTask;
    }

    /// <summary>Verifies each pushed page is animated unless it, or a base of it, carries an animation marker.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnimationPreference_TurnsOffTheAnimationOfThosePagesOnly()
    {
        var page = Gen.OneOf(
            Gen.Const(new PageCase(static () => new TestPage(), true)),
            Gen.Const(new PageCase(static () => new StillPage(), false)),
            Gen.Const(new PageCase(static () => new DerivedStillPage(), false)));
        page.Array[1, MaximumPages].Sample(
            static pages =>
            {
                var (shell, animated) = ShellHarness.CreateShownShell(new ContentPage());
                using var owner = shell;
                _ = ShellHarness.Show(shell, new TestPage());
                foreach (var (create, expected) in pages)
                {
                    animated.Clear();
                    _ = ShellHarness.Show(shell, create());
                    if (animated.Count != 1 || animated[0] != expected)
                    {
                        return false;
                    }
                }

                return true;
            },
            threads: 1);

        await Task.CompletedTask;
    }

    /// <summary>Checks a new shell reports its documented defaults.</summary>
    /// <param name="shell">The new shell.</param>
    /// <returns>Whether it does.</returns>
    private static bool HasDefaults(NavigationShell shell) =>
        shell is { CanNavigateBack: false, NavigateBackIsEnabled: true, MaximumHistoryDepth: null, RequiresSetup: true }
        && shell.Name.Length == 0
        && shell.HostName.Length == 0
        && shell.NavigationStack.Count == 0;

    /// <summary>Renames and disposes a shell, making a request after each change.</summary>
    /// <param name="changes">The changes, each with whether to rename through the host name.</param>
    /// <returns>Whether the registry and the history always matched the latest name.</returns>
    private static bool FollowsNames(NameChange[] changes)
    {
        string[] names = [ShellHarness.NewShellName(), ShellHarness.NewShellName(), ShellHarness.NewShellName()];
        string?[] choices = [null, string.Empty, " ", .. names];
        using var shell = CreateShell();
        var current = choices[1];
        var requiresSetup = true;
        var ended = false;
        var accepted = 0;
        foreach (var (change, useHostName) in changes)
        {
            if (change == DisposeChange)
            {
                shell.Release(disposing: true);
                ended = true;
            }
            else
            {
                current = choices[change];
                if (useHostName)
                {
                    shell.HostName = current!;
                }
                else
                {
                    shell.Name = current!;
                }

                requiresSetup = ended ? requiresSetup : change < FirstNamedChange;
            }

            _ = ShellHarness.Show(shell, new PlainView());
            var named = !ended && !string.IsNullOrWhiteSpace(current);
            accepted += named ? 1 : 0;
            if (!IsRegisteredOnlyAs(shell, names, named ? current : null)
                || shell.RequiresSetup != requiresSetup
                || shell.NavigationStack.Count != accepted)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Checks which names find a shell.</summary>
    /// <param name="shell">The shell.</param>
    /// <param name="names">The names it may have been given.</param>
    /// <param name="expected">The only name that must find it, or null when none may.</param>
    /// <returns>Whether exactly that name does.</returns>
    private static bool IsRegisteredOnlyAs(NavigationShell shell, string[] names, string? expected)
    {
        foreach (var name in names)
        {
            var found = ViewModelRoutedViewHostMixins.NavigationHost.TryGetValue(name, out var host) && ReferenceEquals(host, shell);
            if (found != (name == expected))
            {
                return false;
            }
        }

        return ViewModelRoutedViewHostMixins.NavigationHost.ContainsValue(shell) == (expected is not null);
    }
}
