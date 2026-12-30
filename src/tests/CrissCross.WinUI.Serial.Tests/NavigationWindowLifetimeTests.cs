// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>Checks <see cref="NavigationWindowLifetime"/> on a window of another type.</summary>
[TUnit.Core.Executors.TestExecutor<WinUiTestExecutor>]
public sealed class NavigationWindowLifetimeTests
{
    /// <summary>Checks each frame gets its own generated name, which is the route until a host name is set.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task CreateFrame_GivesEachFrameItsOwnName()
    {
        using var first = NavigationWindowLifetime.CreateFrame();
        using var second = NavigationWindowLifetime.CreateFrame();
        var generated = NavigationWindowLifetime.RouteName(first);
        first.HostName = "Chosen";

        await Assert.That(generated).StartsWith("CrissCrossWindow_");
        await Assert.That(second.Name).IsNotEqualTo(first.Name);
        await Assert.That(NavigationWindowLifetime.RouteName(first)).IsEqualTo("Chosen");
    }

    /// <summary>Checks a blank name or a disposed window cannot be renamed.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task Rename_BlankOrDisposed_Throws()
    {
        var window = new PlainHostWindow();
        using var frame = NavigationWindowLifetime.CreateFrame();

        await Assert.That(() => NavigationWindowLifetime.Rename(window, frame, default, " ")).Throws<ArgumentException>();
        await Assert.That(() => NavigationWindowLifetime.Rename(window, frame, new(null, false, false, true), "Name")).Throws<ObjectDisposedException>();
        window.Close();
    }

    /// <summary>Checks the first activation registers an unnamed window and a deactivation is published.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task TryActivate_UnnamedWindow_RegistersTheGeneratedName()
    {
        var window = new PlainHostWindow();
        using var frame = NavigationWindowLifetime.CreateFrame();
        using var deactivated = new Signal<Unit>();
        var published = 0;
        using var subscription = deactivated.Subscribe(_ => published++);
        NavigationWindowState state = default;

        var became = NavigationWindowLifetime.TryActivate(window, frame, ref state, true, deactivated);
        var again = NavigationWindowLifetime.TryActivate(window, frame, ref state, true, deactivated);
        var registered = HostRegistration.IsRegistered(frame.Name);
        var left = NavigationWindowLifetime.TryActivate(window, frame, ref state, false, deactivated);
        window.Close();

        await Assert.That(became).IsTrue();
        await Assert.That(again).IsFalse();
        await Assert.That(left).IsFalse();
        await Assert.That(registered).IsTrue();
        await Assert.That(frame.HostName).IsEqualTo(frame.Name);
        await Assert.That(published).IsEqualTo(1);
        await Assert.That(state.IsActive).IsFalse();
    }

    /// <summary>Checks release publishes a last deactivation only for an active window and disposes the frame.</summary>
    /// <param name="wasActive">Whether the window was active.</param>
    /// <param name="closes">Whether the window is closed too.</param>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [Arguments(true, true)]
    [Arguments(false, false)]
    public async Task Release_DisposesTheFrame(bool wasActive, bool closes)
    {
        var window = new PlainHostWindow();
        var closed = false;
        window.Closed += (sender, args) => closed = true;
        window.Activate();
        window.AppWindow.Hide();
        var frame = NavigationWindowLifetime.CreateFrame();
        var activated = new Signal<Unit>();
        var deactivated = new Signal<Unit>();
        var published = 0;
        using var subscription = deactivated.Subscribe(_ => published++);

        NavigationWindowLifetime.Release(frame, wasActive, activated, deactivated, closes ? window : null);
        await NativeWait.QueuedWork();
        var closedByRelease = closed;
        if (!closes)
        {
            window.Close();
        }

        await Assert.That(published).IsEqualTo(wasActive ? 1 : 0);
        await Assert.That(frame.RequiresSetup).IsFalse();
        await Assert.That(closedByRelease).IsEqualTo(closes);
    }
}
