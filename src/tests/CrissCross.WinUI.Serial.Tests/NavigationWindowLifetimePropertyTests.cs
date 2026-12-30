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

/// <summary>Property checks for <see cref="NavigationWindowLifetime"/>.</summary>
[TUnit.Core.Executors.TestExecutor<WinUiTestExecutor>]
public sealed class NavigationWindowLifetimePropertyTests
{
    /// <summary>Checks a window is released once, only when disposing, and knows when it is already closing.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task TryDispose_AnyState_ReleasesOnceWhenDisposing() =>
        Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of)
            .SampleAsync(static inputs =>
            {
                var (isClosed, isDisposed, disposing) = inputs;
                NavigationWindowState state = new(null, false, isClosed, isDisposed);
                var release = NavigationWindowLifetime.TryDispose(ref state, disposing, out var isClosing);
                return Task.FromResult(
                    release == (disposing && !isDisposed)
                    && isClosing == isClosed
                    && state.IsDisposed == (isDisposed || disposing));
            });

    /// <summary>Checks a window is closing when it has closed, or when its close request was not taken.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task IsClosing_AnyState_IsClosedOrAnUntakenRequest() =>
        Gen.Select(Gen.Bool, Gen.OneOf(Gen.Const((bool?)null), Gen.Const((bool?)true), Gen.Const((bool?)false)), Drawn.Of)
            .SampleAsync(static inputs =>
            {
                var (isClosed, isCloseHandled) = inputs;
                return Task.FromResult(
                    NavigationWindowLifetime.IsClosing(isClosed, isCloseHandled) == (isClosed || isCloseHandled == false));
            });

    /// <summary>Checks a release disposes the frame, reports a deactivation only for an active window and closes a window given.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task Release_AnyState_DisposesTheFrame() =>
        await Assert.That(await UiProperty.Holds(
            Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of),
            static inputs =>
                {
                    var (wasActive, closes) = inputs;
                    var window = new PlainHostWindow();
                    var closed = 0;
                    window.Closed += (_, _) => closed++;
                    var frame = NavigationWindowLifetime.CreateFrame();
                    var activated = new Signal<Unit>();
                    var deactivated = new Signal<Unit>();
                    var published = 0;
                    using var subscription = deactivated.Subscribe(_ => published++);

                    NavigationWindowLifetime.Release(frame, wasActive, activated, deactivated, closes ? window : null);
                    var matches = !frame.RequiresSetup && published == (wasActive ? 1 : 0) && closed == (closes ? 1 : 0);
                    if (!closes)
                    {
                        window.Close();
                    }

                    return matches;
                },
            iterations: 10)).IsTrue();

    /// <summary>Checks activation changes are reported and published once each.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task TryActivate_AnySequence_FollowsTheEdges() =>
        await Assert.That(await UiProperty.Holds(
            Gen.Bool.Array[0, 10],
            static states =>
                {
                    var window = new PlainHostWindow();
                    using var frame = NavigationWindowLifetime.CreateFrame();
                    using var deactivated = new Signal<Unit>();
                    var published = 0;
                    using var subscription = deactivated.Subscribe(_ => published++);
                    NavigationWindowState state = default;
                    var isActive = false;
                    var expected = 0;
                    var matches = true;
                    foreach (var next in states)
                    {
                        var became = NavigationWindowLifetime.TryActivate(window, frame, ref state, next, deactivated);
                        matches &= became == (next && !isActive);
                        expected += isActive && !next ? 1 : 0;
                        isActive = next;
                    }

                    window.Close();
                    return matches && published == expected && state.IsActive == isActive;
                },
            iterations: 20)).IsTrue();

    /// <summary>Checks the frame always routes under the last new name.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task Rename_AnyNames_RegistersTheLatest() =>
        await Assert.That(await UiProperty.Holds(
            Gen.String[Gen.Char['a', 'c'], 1, 2].Array[1, 5],
            static names =>
                {
                    var prefix = TestHosts.UniqueName();
                    var window = new PlainHostWindow();
                    using var frame = NavigationWindowLifetime.CreateFrame();
                    var matches = true;
                    foreach (var name in names)
                    {
                        NavigationWindowLifetime.Rename(window, frame, default, prefix + name);
                        matches &= NavigationWindowLifetime.RouteName(frame) == prefix + name
                            && HostRegistration.IsRegistered(prefix + name);
                    }

                    window.Close();
                    return matches;
                },
            iterations: 20)).IsTrue();
}
