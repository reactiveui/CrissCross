// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml;
#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>Checks <see cref="Make"/>.</summary>
[TUnit.Core.Executors.TestExecutor<WinUiTestExecutor>]
public sealed class MakeTests
{
    /// <summary>Checks the activation callback ignores time-outs and foreign state, and shows a window when signalled.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task ActivateWindow_ShowsOnlyOnSignal()
    {
        var window = new Window();
        try
        {
            Make.ActivateWindow(null, false);
            Make.ActivateWindow("not a window", false);
            Make.ActivateWindow(window, true);
            await Assert.That(window.AppWindow.IsVisible).IsFalse();

            Make.ActivateWindow(window, false);

            await NativeWait.Until(() => window.AppWindow.IsVisible);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Checks registering without a window and then with one attaches the window.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task Register_WindowAfterWindowless_IsAttached()
    {
        using var registration = new SingleInstanceRegistration();
        var eventName = TestHosts.UniqueName();
        var window = new Window();

        registration.Register(eventName, null);
        registration.Register(TestHosts.UniqueName(), window);
        using (var secondLaunch = EventWaitHandle.OpenExisting(eventName))
        {
            _ = secondLaunch.Set();
        }

        await NativeWait.Until(() => window.AppWindow.IsVisible);

        window.Close();
        await NativeWait.Until(() => !Exists(eventName));
    }

    /// <summary>Checks a close canceled by a handler attached later keeps the registration.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task Register_CanceledClose_KeepsTheClaim()
    {
        using var registration = new SingleInstanceRegistration();
        var eventName = TestHosts.UniqueName();
        var cancel = true;
        var window = new Window();
        registration.Register(eventName, window);
        window.Closed += (sender, args) => args.Handled = cancel;
        window.Activate();
        window.AppWindow.Hide();

        window.Close();
        await NativeWait.QueuedWork();

        await Assert.That(Exists(eventName)).IsTrue();
        cancel = false;
        window.Close();
        await NativeWait.Until(() => !Exists(eventName));
    }

    /// <summary>Checks a close reported by a window that is not attached keeps the registration.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task CompleteClose_WindowNotAttached_KeepsTheClaim()
    {
        using var registration = new SingleInstanceRegistration();
        var eventName = TestHosts.UniqueName();
        var attached = new Window();
        var other = new Window();
        try
        {
            registration.Register(eventName, attached);

            registration.CompleteClose(other, false);

            await Assert.That(Exists(eventName)).IsTrue();
        }
        finally
        {
            attached.Close();
            other.Close();
        }
    }

    /// <summary>Checks the public methods fail while another instance holds the name.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task SingleInstance_NameTaken_Throws()
    {
        Make.Shared.Dispose();
        var appName = TestHosts.UniqueName();
        using var other = Make.ClaimInstance(
            Make.InstanceEventName(appName, true, Environment.MachineName, Environment.UserDomainName, Environment.UserName));

        await Assert.That(() => Make.SingleInstance(appName)).Throws<InvalidOperationException>();
        await Assert.That(other.WaitOne(0)).IsTrue();
    }

    /// <summary>Determines whether a named event exists.</summary>
    /// <param name="eventName">The event name.</param>
    /// <returns>Whether the event exists.</returns>
    private static bool Exists(string eventName)
    {
        if (!EventWaitHandle.TryOpenExisting(eventName, out var handle))
        {
            return false;
        }

        handle.Dispose();
        return true;
    }
}
