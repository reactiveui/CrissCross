// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media.Animation;
#if REACTIVE_SHIM
using ICanActivate = ReactiveUI.Reactive.ICanActivate;
#else
using ICanActivate = ReactiveUI.ICanActivate;
#endif
#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>Property checks for <see cref="NavigationWindow"/>.</summary>
[TUnit.Core.Executors.TestExecutor<WinUiTestExecutor>]
public sealed partial class NavigationWindowPropertyTests
{
    /// <summary>Checks that after any renames only the latest route name is registered.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task HostName_Renames_LeaveOnlyTheLatestRoute() =>
        await Assert.That(await UiProperty.Holds(
            Gen.String[Gen.Char['a', 'c'], 1, 2].Array[1, 5],
            static names =>
                {
                    var prefix = TestHosts.UniqueName();
                    using var window = new NavigationWindow();
                    string? previous = null;
                    foreach (var name in names)
                    {
                        var hostName = prefix + name;
                        window.HostName = hostName;
                        var isValid = window.HostName == hostName
                            && ((ISetNavigation)window).Name == hostName
                            && HostRegistration.IsRegistered(hostName)
                            && (previous is null || previous == hostName || !HostRegistration.IsRegistered(previous));
                        if (!isValid)
                        {
                            return false;
                        }

                        previous = hostName;
                    }

                    return true;
                },
            iterations: 30)).IsTrue();

    /// <summary>Checks blank route names are rejected and leave the name unchanged.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task HostName_Blank_Throws() =>
        await Assert.That(await UiProperty.Holds(
            Gen.String[Gen.Char[" \t\r\n"], 0, 6],
            static blank =>
                {
                    using var window = new NavigationWindow();
                    try
                    {
                        window.HostName = blank;
                        return false;
                    }
                    catch (ArgumentException)
                    {
                        return window.HostName.Length == 0;
                    }
                },
            iterations: 10)).IsTrue();

    /// <summary>Checks the back setting is the one the routed host holds.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task NavigateBackIsEnabled_IsHeldByTheFrame() =>
        await Assert.That(await UiProperty.Holds(
            Gen.OneOf((bool?)null, true, false).Array[1, 4],
            static settings =>
                {
                    using var window = new NavigationWindow();
                    foreach (var setting in settings)
                    {
                        window.NavigateBackIsEnabled = setting;
                        if (window.NavigateBackIsEnabled != setting || window.NavigationFrame.NavigateBackIsEnabled != setting)
                        {
                            return false;
                        }
                    }

                    return true;
                },
            iterations: 20)).IsTrue();

    /// <summary>Checks activation and deactivation are published on every change of state, and only then.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task ApplyActivation_PublishesEdges() =>
        await Assert.That(await UiProperty.Holds(
            Gen.Bool.Array[0, 10],
            static states =>
                {
                    var window = new RecordingWindow();
                    var actual = new List<bool>();
                    var activation = (ICanActivate)window;
                    _ = activation.Activated.Subscribe(_ => actual.Add(true));
                    _ = activation.Deactivated.Subscribe(_ => actual.Add(false));
                    var expected = new List<bool>();
                    var isActive = false;
                    foreach (var state in states)
                    {
                        if (state != isActive)
                        {
                            expected.Add(state);
                            isActive = state;
                        }

                        NavigationWindow.ApplyActivation(window, state);
                    }

                    // Disposal deactivates an active window.
                    if (isActive)
                    {
                        expected.Add(false);
                    }

                    window.Dispose();
                    return actual.SequenceEqual(expected) && window.Events.Count == expected.FindAll(static x => x).Count;
                },
            iterations: 30)).IsTrue();

    /// <summary>Checks that once disposed, any number of times, the window releases its route for good.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task Dispose_AnyNumberOfTimes_ReleasesTheRoute() =>
        await Assert.That(await UiProperty.Holds(
            Gen.Int[1, 4],
            static count =>
                {
                    var window = new NavigationWindow { HostName = TestHosts.UniqueName() };
                    var name = window.HostName;
                    for (var i = 0; i < count; i++)
                    {
                        window.Dispose();
                    }

                    return !HostRegistration.IsRegistered(name) && !window.NavigationFrame.RequiresSetup;
                },
            iterations: 10)).IsTrue();

    /// <summary>Checks any number of canceled closes keeps the host, and the first accepted close releases it.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task Close_ReleasesOnlyWhenAccepted() =>
        Gen.Int[0, 3]
            .SampleAsync(
                static canceled => WinUiThread.Holds(async () =>
                {
                    var window = new NavigationWindow { HostName = TestHosts.UniqueName() };
                    var cancel = true;
                    window.Closed += (sender, args) => args.Handled = cancel;
                    window.Activate();
                    window.AppWindow.Hide();
                    for (var i = 0; i < canceled; i++)
                    {
                        window.Close();
                        await NativeWait.QueuedWork();
                        if (!window.NavigationFrame.RequiresSetup || !HostRegistration.IsRegistered(window.HostName))
                        {
                            return false;
                        }
                    }

                    cancel = false;
                    window.Close();
                    await NativeWait.Until(() => !window.NavigationFrame.RequiresSetup);
                    return !HostRegistration.IsRegistered(window.HostName);
                }),
                iter: 8,
                threads: 1);

    /// <summary>Checks back availability follows the routed history.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task CanNavigateBack_FollowsTheRoutedHistory() =>
        await Assert.That(await UiProperty.Holds(
            HostHistoryModel.Steps(),
            static steps =>
                {
                    using var window = new NavigationWindow { HostName = TestHosts.UniqueName() };
                    return HostHistoryModel.Matches(window.NavigationFrame, window.CanNavigateBack, steps);
                },
            iterations: 30)).IsTrue();

    /// <summary>Checks the transitions reported are the ones the routed host holds.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task NavigationTransitions_AreTheFramesTransitions() =>
        await Assert.That(await UiProperty.Holds(
            Gen.Bool.Array[1, 5],
            static settings =>
                {
                    using var window = new NavigationWindow();
                    foreach (var hasTransitions in settings)
                    {
                        var transitions = hasTransitions ? new TransitionCollection() : null;
                        window.NavigationFrame.SetValue(ViewModelRoutedViewHost.NavigationTransitionsProperty, transitions);
                        if (!ReferenceEquals(window.NavigationTransitions, transitions))
                        {
                            return false;
                        }
                    }

                    return true;
                },
            iterations: 20)).IsTrue();

    /// <summary>Checks only a disposing release ends the window.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task Dispose_OnlyADisposingReleaseEndsTheWindow() =>
        await Assert.That(await UiProperty.Holds(
            Gen.Bool.Array[0, 4],
            static releases =>
                {
                    using var window = new RecordingWindow();
                    var ended = false;
                    foreach (var disposing in releases)
                    {
                        window.Release(disposing);
                        ended |= disposing;
                        if (window.NavigationFrame.RequiresSetup == ended)
                        {
                            return false;
                        }
                    }

                    return true;
                },
            iterations: 10)).IsTrue();
}
