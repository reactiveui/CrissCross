// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
using Microsoft.UI.Xaml.Controls;
#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>Property checks for <see cref="NavigationShell"/>.</summary>
[TUnit.Core.Executors.TestExecutor<WinUiTestExecutor>]
public sealed class NavigationShellPropertyTests
{
    /// <summary>The history size after two navigations.</summary>
    private const int BothRoutes = 2;

    /// <summary>Checks that after any renames only the current route name is registered.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task HostName_Renames_LeaveOnlyTheCurrentRoute() =>
        await Assert.That(await UiProperty.Holds(
            Gen.OneOf(Gen.Const(string.Empty), Gen.Const(" "), Gen.String[Gen.Char.AlphaNumeric, 1, 6]).Array[1, 5],
            static names =>
                {
                    var prefix = TestHosts.UniqueName();
                    using var shell = new NavigationShell();
                    var fallback = shell.NavigationFrame.Name;
                    shell.Setup();
                    var previous = fallback;
                    foreach (var name in names)
                    {
                        var hostName = string.IsNullOrWhiteSpace(name) ? name : prefix + name;
                        shell.HostName = hostName;
                        var route = string.IsNullOrWhiteSpace(hostName) ? fallback : hostName;
                        var isValid = shell.HostName == hostName
                            && ((ISetNavigation)shell).Name == route
                            && HostRegistration.IsRegistered(route)
                            && (previous == route || previous == fallback || !HostRegistration.IsRegistered(previous));
                        if (!isValid)
                        {
                            return false;
                        }

                        previous = route;
                    }

                    return shell.NavigationFrame.HostName == previous;
                },
            iterations: 30)).IsTrue();

    /// <summary>Checks the back setting reaches the routed host, and the identifiers address the same values.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task NavigateBackIsEnabled_ReachesTheFrame() =>
        await Assert.That(await UiProperty.Holds(
            Gen.Select(Gen.OneOf((bool?)null, true, false), Gen.String[Gen.Char.AlphaNumeric, 0, 8], Drawn.Of),
            static input =>
                {
                    var (enabled, hostName) = input;
                    using var shell = new NavigationShell();
                    shell.SetValue(NavigationShell.NavigateBackIsEnabledProperty, enabled);
                    shell.SetValue(NavigationShell.HostNameProperty, hostName);
                    return shell.NavigateBackIsEnabled == enabled
                        && shell.NavigationFrame.NavigateBackIsEnabled == enabled
                        && shell.HostName == hostName
                        && ReferenceEquals(shell.Content, shell.NavigationFrame);
                },
            iterations: 20)).IsTrue();

    /// <summary>Checks that once disposed, any number of times, the shell releases its route for good.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task Dispose_AnyNumberOfTimes_ReleasesTheRoute() =>
        await Assert.That(await UiProperty.Holds(
            Gen.Int[1, 4],
            static count =>
                {
                    var shell = new NavigationShell { HostName = TestHosts.UniqueName() };
                    shell.Setup();
                    for (var i = 0; i < count; i++)
                    {
                        shell.Dispose();
                    }

                    return !HostRegistration.IsRegistered(shell.HostName) && !shell.NavigationFrame.RequiresSetup;
                },
            iterations: 10)).IsTrue();

    /// <summary>Checks only a disposing release ends the shell.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task Dispose_OnlyADisposingReleaseEndsTheShell() =>
        await Assert.That(await UiProperty.Holds(
            Gen.Bool.Array[0, 4],
            static releases =>
                {
                    using var shell = ReleasingShell.Create(TestHosts.UniqueName());
                    var ended = false;
                    foreach (var disposing in releases)
                    {
                        shell.Release(disposing);
                        ended |= disposing;
                        if (shell.NavigationFrame.RequiresSetup == ended)
                        {
                            return false;
                        }
                    }

                    try
                    {
                        shell.Setup();
                        return !ended && HostRegistration.IsRegistered(shell.HostName);
                    }
                    catch (ObjectDisposedException)
                    {
                        return ended;
                    }
                },
            iterations: 10)).IsTrue();

    /// <summary>Checks setting up any number of times keeps one registration and its history.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task Setup_AnyNumberOfTimes_KeepsHistory() =>
        await Assert.That(await UiProperty.Holds(
            Gen.Int[1, 4],
            static count =>
                {
                    using var shell = new NavigationShell { HostName = TestHosts.UniqueName() };
                    shell.Setup();
                    using var first = new TestViewModel();
                    using var second = new TestViewModel();
                    shell.NavigationFrame.Navigate(TestHosts.Resolve(first, new()));
                    shell.NavigationFrame.Navigate(TestHosts.Resolve(second, new()));
                    for (var i = 0; i < count; i++)
                    {
                        shell.Setup();
                    }

                    return shell.NavigationFrame.NavigationStack.Count == BothRoutes
                        && ReferenceEquals(new HostRegistration(shell.HostName).NavigateBack(shell.HostName), first);
                },
            iterations: 10)).IsTrue();
}
