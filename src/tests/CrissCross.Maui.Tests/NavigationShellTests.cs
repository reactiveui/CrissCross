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
public sealed partial class NavigationShellTests
{
    /// <summary>Verifies naming a shell registers it as its own routed navigation host.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NamedShell_RegistersAsRoutedHostAndExposesDefaultState()
    {
        var name = ShellHarness.NewShellName();
        using var shell = new NavigationShell { Name = name };

        var isRegistered = ViewModelRoutedViewHostMixins.NavigationHost.TryGetValue(name, out var host);

        await Assert.That(shell.HostName).IsEqualTo(name);
        await Assert.That(shell.RequiresSetup).IsFalse();
        await Assert.That(shell.CanNavigateBack).IsFalse();
        await Assert.That(shell.NavigateBackIsEnabled).IsTrue();
        await Assert.That(shell.NavigationStack).IsEmpty();
        await Assert.That(shell.ViewLocator).IsNotNull();
        await Assert.That(isRegistered).IsTrue();
        await Assert.That(ReferenceEquals(host, shell)).IsTrue();
    }

    /// <summary>Verifies setting the host name is the same as setting the name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HostName_WhenSet_NamesAndRegistersTheShell()
    {
        var name = ShellHarness.NewShellName();
        using var shell = new NavigationShell { HostName = name };

        await Assert.That(shell.Name).IsEqualTo(name);
        await Assert.That(ViewModelRoutedViewHostMixins.NavigationHost.ContainsKey(name)).IsTrue();
    }

    /// <summary>Verifies the name property registers nothing when it is set on an object that is not a navigation shell.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NameProperty_OnAnotherObject_RegistersNoHost()
    {
        var name = ShellHarness.NewShellName();
        var page = new ContentPage();

        page.SetValue(NavigationShell.NameProperty, name);

        await Assert.That(ViewModelRoutedViewHostMixins.NavigationHost.ContainsKey(name)).IsFalse();
    }

    /// <summary>Verifies refresh keeps the whole history while back navigation is allowed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Refresh_WhenBackNavigationIsEnabled_PreservesHistory()
    {
        using var shell = new NavigationShell { Name = ShellHarness.NewShellName() };
        shell.NavigationStack.Add(typeof(NavigationShellTests));
        shell.NavigationStack.Add(typeof(NavigationShell));

        shell.Refresh();

        await Assert.That(ShellHarness.History(shell))
            .IsEqualTo(ShellHarness.Describe([typeof(NavigationShellTests), typeof(NavigationShell)]));
    }

    /// <summary>Verifies page projection keeps pages and ignores other values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PageProjection_PreservesPagesAndRejectsNonPages()
    {
        var page = new ContentPage();

        await Assert.That(ReferenceEquals(NavigationShellProbe.ProjectPage(page), page)).IsTrue();
        await Assert.That(NavigationShellProbe.ProjectPage(new())).IsNull();
    }
}
