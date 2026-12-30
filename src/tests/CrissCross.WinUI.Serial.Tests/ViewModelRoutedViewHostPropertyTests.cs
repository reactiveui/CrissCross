// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>Property checks for <see cref="ViewModelRoutedViewHost"/>.</summary>
[TUnit.Core.Executors.TestExecutor<WinUiTestExecutor>]
public sealed partial class ViewModelRoutedViewHostPropertyTests
{
    /// <summary>Checks any sequence of operations matches a list model of the history.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task NavigateAndNavigateBackAndClearHistoryAndRefreshAndCurrentViewModel_MatchAListModel() =>
        await Assert.That(await UiProperty.Holds(
            HostHistoryModel.Steps(),
            static steps =>
                {
                    using var host = TestHosts.Create();
                    return HostHistoryModel.Matches(host, host.CanNavigateBackObservable, steps);
                },
            iterations: 50)).IsTrue();

    /// <summary>Checks the route name and back setting round-trip through their identifiers.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task Properties_RoundTrip() =>
        await Assert.That(await UiProperty.Holds(
            Gen.Select(Gen.String, Gen.OneOf((bool?)null, true, false), Gen.OneOf((bool?)null, true, false), Drawn.Of),
            static input =>
                {
                    var (hostName, enabled, canGoBack) = input;
                    using var host = new ViewModelRoutedViewHost { HostName = hostName, NavigateBackIsEnabled = enabled };
                    host.CanNavigateBack = canGoBack;
                    return (string)host.GetValue(ViewModelRoutedViewHost.HostNameProperty) == hostName
                        && (bool?)host.GetValue(ViewModelRoutedViewHost.NavigateBackIsEnabledProperty) == enabled
                        && host.CanNavigateBack == canGoBack
                        && (bool?)host.GetValue(ViewModelRoutedViewHost.CanNavigateBackProperty) == canGoBack
                        && ReferenceEquals(host.GetValue(ViewModelRoutedViewHost.NavigationTransitionsProperty), host.NavigationTransitions);
                },
            iterations: 20)).IsTrue();

    /// <summary>Checks the host animates each view unless the view says it does not.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task Show_AnyViews_AnimatesAsEachViewAsks() =>
        await Assert.That(await UiProperty.Holds(
            Gen.Bool.Array[1, 4],
            static stillness =>
                {
                    using var host = TestHosts.Create();
                    using var model = new TestViewModel();
                    var matches = true;
                    foreach (var still in stillness)
                    {
                        // Each branch names its type: a bare new() here would take the other branch's still view.
                        var view = still ? new DerivedStillTestView() : new TestView();
                        host.Navigate(TestHosts.Resolve(model, view));

                        // WinUI creates an empty collection when a cleared transition property is read.
                        matches &= still
                            ? (host.ContentTransitions?.Count ?? 0) == 0
                            : ReferenceEquals(host.ContentTransitions, host.NavigationTransitions);
                    }

                    return matches;
                },
            iterations: 10)).IsTrue();

    /// <summary>Checks that once disposed, any number of times, the host needs no setup and refuses it.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task Dispose_AnyNumberOfTimes_EndsTheHost() =>
        await Assert.That(await UiProperty.Holds(
            Gen.Int[1, 4],
            static count =>
                {
                    var host = TestHosts.Create();
                    for (var i = 0; i < count; i++)
                    {
                        host.Dispose();
                    }

                    try
                    {
                        host.Setup();
                        return false;
                    }
                    catch (ObjectDisposedException)
                    {
                        return !host.RequiresSetup && host.Content is null && host.NavigationStack.Count == 0;
                    }
                },
            iterations: 10)).IsTrue();

    /// <summary>Checks the contract reaches the locator and the parameter reaches the view model, for every overload.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task Requests_CarryContractAndParameter() =>
        await Assert.That(await UiProperty.Holds(
            Gen.Select(Gen.String, Gen.Int, Gen.Bool, Gen.Bool, Drawn.Of),
            static input =>
                {
                    var (contract, parameter, typed, reset) = input;
                    using var host = TestHosts.Create();
                    using var model = new TestViewModel();
                    var view = new TestView();
                    var locator = new TestLocator(_ => view);
                    host.ViewLocator = locator;
                    if (typed && !reset)
                    {
                        host.Navigate(model, contract, parameter);
                    }
                    else if (typed)
                    {
                        host.NavigateAndReset(model, contract, parameter);
                    }
                    else if (!reset)
                    {
                        host.Navigate((IRxObject)model, contract, parameter);
                    }
                    else
                    {
                        host.NavigateAndReset((IRxObject)model, contract, parameter);
                    }

                    return ReferenceEquals(host.ViewLocator, locator)
                        && locator.Contract == contract
                        && Equals(model.ArrivalParameter, parameter)
                        && ReferenceEquals(host.Content, view);
                },
            iterations: 20)).IsTrue();

    /// <summary>Checks only a disposing release ends the host.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task Dispose_OnlyADisposingReleaseEndsTheHost() =>
        await Assert.That(await UiProperty.Holds(
            Gen.Bool.Array[0, 4],
            static releases =>
                {
                    var host = new ReleasingHost();
                    var ended = false;
                    foreach (var disposing in releases)
                    {
                        host.Release(disposing);
                        ended |= disposing;
                        if (host.RequiresSetup == ended)
                        {
                            return false;
                        }
                    }

                    host.Dispose();
                    return !host.RequiresSetup;
                },
            iterations: 10)).IsTrue();
}
