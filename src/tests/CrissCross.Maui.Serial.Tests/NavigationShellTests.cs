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

/// <summary>Exercises the registration, state, history and disposal of the MAUI navigation shell.</summary>
[TUnit.Core.Executors.TestExecutor<MauiShellLocatorTestExecutor>]
public sealed partial class NavigationShellTests
{
    /// <summary>Verifies setup rejects a shell that has no stable routing name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Setup_RejectsBlankShellName()
    {
        using var shell = new NavigationShell();

        await Assert.That(shell.RequiresSetup).IsTrue();
        await Assert.That(() => shell.Setup()).Throws<ArgumentException>();
    }

    /// <summary>Verifies refresh keeps only the current entry while back navigation is disabled, and clearing removes it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Refresh_WhenBackNavigationIsDisabled_RetainsOnlyCurrentHistoryEntry()
    {
        using var shell = new NavigationShell { Name = ShellHarness.NewShellName(), NavigateBackIsEnabled = false };
        var backStates = new List<bool?>();
        using var subscription = shell.CanNavigateBackObservable.Subscribe(backStates.Add);
        shell.NavigationStack.Add(typeof(NavigationShellTests));
        shell.NavigationStack.Add(typeof(NavigationShell));

        shell.Refresh();
        var retained = ShellHarness.History(shell);
        _ = shell.NavigateBack("ignored");
        shell.ClearHistory();

        await Assert.That(retained).IsEqualTo(nameof(NavigationShell));
        await Assert.That(shell.NavigationStack).IsEmpty();
        await Assert.That(backStates.Contains(false)).IsTrue();
    }

    /// <summary>Verifies a disabled back request publishes the back state and returns no target.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigateBack_WhenDisabled_PublishesBackStateAndReturnsNothing()
    {
        using var shell = new NavigationShell { Name = ShellHarness.NewShellName(), NavigateBackIsEnabled = false };
        var backStates = new List<bool?>();
        using var subscription = shell.CanNavigateBackObservable.Subscribe(backStates.Add);
        shell.NavigationStack.Add(typeof(NavigationShellTests));
        shell.NavigationStack.Add(typeof(NavigationShell));

        var result = shell.NavigateBack("ignored");

        await Assert.That(result).IsNull();
        await Assert.That(backStates.Count).IsEqualTo(1);
        await Assert.That(backStates[0]).IsTrue();
        await Assert.That(shell.CanNavigateBack).IsTrue();
    }

    /// <summary>Verifies back navigation to a type that nothing can supply leaves the history alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigateBack_WithUnresolvableTarget_KeepsHistory()
    {
        using var shell = new NavigationShell { Name = ShellHarness.NewShellName() };
        using var unregistered = new UnregisteredViewModel();
        shell.NavigationStack.Add(unregistered.GetType());
        shell.NavigationStack.Add(typeof(NavigationShell));

        var result = shell.NavigateBack("parameter");

        await Assert.That(result).IsNull();
        await Assert.That(shell.NavigationStack.Count).IsEqualTo(TwoEntries);
        await Assert.That(shell.CanNavigateBack).IsTrue();
    }

    /// <summary>Verifies disposal of a shell that was never named is safe to repeat.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_WhenNeverNamed_CanBeRepeated()
    {
        var shell = new NavigationShell();

        shell.Dispose();
        shell.Dispose();

        await Assert.That(shell.NavigationStack).IsEmpty();
    }

    /// <summary>Verifies disposal of a named shell removes it from the hosts, and a second call does nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_WhenNamed_RemovesRegistrationOnce()
    {
        var name = ShellHarness.NewShellName();
        var shell = new NavigationShell { Name = name };

        shell.Dispose();
        shell.Dispose();

        await Assert.That(ViewModelRoutedViewHostMixins.NavigationHost.ContainsKey(name)).IsFalse();
    }

    /// <summary>Verifies releasing without managed resources keeps the host registered, and later disposal removes it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_WithoutManagedResources_KeepsRegistrationUntilDisposed()
    {
        var name = ShellHarness.NewShellName();
        var shell = new NavigationShellProbe { Name = name };

        shell.Release(disposing: false);
        var stillRegistered = ViewModelRoutedViewHostMixins.NavigationHost.ContainsKey(name);
        shell.Dispose();

        await Assert.That(stillRegistered).IsTrue();
        await Assert.That(ViewModelRoutedViewHostMixins.NavigationHost.ContainsKey(name)).IsFalse();
    }
}
