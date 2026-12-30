// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml;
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

/// <summary>Checks <see cref="NavigationWindow"/>.</summary>
[TUnit.Core.Executors.TestExecutor<WinUiTestExecutor>]
public sealed partial class NavigationWindowTests
{
    /// <summary>Checks a new window holds its host and answers to the generated name before activation.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task Construction_HoldsTheHost()
    {
        using var window = new NavigationWindow();

        await Assert.That(window.Content).IsSameReferenceAs(window.NavigationFrame);
        await Assert.That(window.HostName).IsEqualTo(string.Empty);
        await Assert.That(((ISetNavigation)window).Name).IsEqualTo(window.NavigationFrame.Name);
        await Assert.That(((IUseNavigation)window).Name).IsEqualTo(window.NavigationFrame.Name);
        await Assert.That(((IUseHostedNavigation)window).Name).IsEqualTo(window.NavigationFrame.Name);
        await Assert.That(((INavigationHostWindow)window).Name).IsEqualTo(window.NavigationFrame.Name);
        await Assert.That(window.NavigationTransitions).IsSameReferenceAs(window.NavigationFrame.NavigationTransitions);
        await Assert.That(window.CanNavigateBack).IsSameReferenceAs(window.NavigationFrame.CanNavigateBackObservable);
    }

    /// <summary>Checks activation registers the host, and each change of state is published once.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task ApplyActivation_PublishesEachChangeOnce()
    {
        var window = new RecordingWindow();
        var activation = (ICanActivate)window;
        _ = activation.Activated.Subscribe(_ => window.Events.Add("activated"));
        _ = activation.Deactivated.Subscribe(_ => window.Events.Add("deactivated"));

        NavigationWindow.ApplyActivation(window, false);
        NavigationWindow.ApplyActivation(window, true);
        NavigationWindow.ApplyActivation(window, true);
        NavigationWindow.ApplyActivation(window, false);
        NavigationWindow.ApplyActivation(window, true);
        var registered = HostRegistration.IsRegistered(window.HostName);
        window.Dispose();

        await Assert.That(registered).IsTrue();
        await Assert.That(window.HostName).IsEqualTo(window.NavigationFrame.Name);
        await Assert.That(string.Join(',', window.Events)).IsEqualTo("hook,activated,deactivated,hook,activated,deactivated");
    }

    /// <summary>Checks native activation reaches the activation stream.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task NativeActivation_IsPublished()
    {
        using var window = new NavigationWindow { HostName = TestHosts.UniqueName() };
        var name = window.HostName;
        var activated = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        _ = ((ICanActivate)window).Activated.Subscribe(_ => activated.TrySetResult());

        window.Activate();

        await activated.Task.WaitAsync(NativeWait.Timeout);
        await Assert.That(window.HostName).IsEqualTo(name);
    }

    /// <summary>Checks a close canceled by a later handler keeps the host, and disposing still closes.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task Close_Canceled_KeepsTheHost()
    {
        var window = new NavigationWindow { HostName = TestHosts.UniqueName() };
        var cancel = true;

        // Attached after the window's own handler.
        window.Closed += (sender, args) => args.Handled = cancel;
        window.Activate();
        window.AppWindow.Hide();

        window.Close();
        await NativeWait.QueuedWork();

        await Assert.That(window.NavigationFrame.RequiresSetup).IsTrue();
        await Assert.That(HostRegistration.IsRegistered(window.HostName)).IsTrue();
        cancel = false;
        window.Dispose();
        await Assert.That(HostRegistration.IsRegistered(window.HostName)).IsFalse();
    }

    /// <summary>Checks disposing while a close is still pending releases the host at once.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task Dispose_WhileClosing_ReleasesTheHost()
    {
        var window = new NavigationWindow { HostName = TestHosts.UniqueName() };
        window.Activate();
        window.AppWindow.Hide();

        window.Close();
        window.Dispose();
        await NativeWait.QueuedWork();

        await Assert.That(window.NavigationFrame.RequiresSetup).IsFalse();
    }

    /// <summary>Checks closing the window releases its host.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task Close_ReleasesTheHost()
    {
        var window = new NavigationWindow { HostName = TestHosts.UniqueName() };
        var name = window.HostName;
        window.Activate();
        window.AppWindow.Hide();

        window.Close();
        await NativeWait.Until(() => !window.NavigationFrame.RequiresSetup);
        window.Dispose();

        await Assert.That(HostRegistration.IsRegistered(name)).IsFalse();
        await Assert.That(() => window.HostName = TestHosts.UniqueName()).Throws<ObjectDisposedException>();
    }

    /// <summary>Checks disposal without managed resources leaves the window usable.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task Dispose_NotDisposing_KeepsTheWindow()
    {
        using var window = new RecordingWindow();

        window.Release(false);
        window.HostName = TestHosts.UniqueName();

        await Assert.That(HostRegistration.IsRegistered(window.HostName)).IsTrue();
    }
}
