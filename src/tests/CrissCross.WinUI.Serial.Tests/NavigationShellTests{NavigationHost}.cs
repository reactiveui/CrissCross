// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>Tests <see cref="NavigationShell"/>.</summary>
public sealed partial class NavigationShellTests
{
    /// <summary>Checks a shell that has loaded again keeps its registration when the event for its old place arrives.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task Shell_LateUnloadKeepsTheRegistration()
    {
        var routeName = Guid.NewGuid().ToString();
        using var shell = new NavigationShell { HostName = routeName };
        var window = await NativeWait.Load(shell);
        try
        {
            NavigationShell.ReleaseAfterUnload(shell);
            await Assert.That(HostRegistration.IsRegistered(routeName)).IsTrue();
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Checks the native navigation pane tracks history, names, and enablement.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task Shell_RegistersAndTracksBackAvailability()
    {
        using var shell = new NavigationShell { HostName = Guid.NewGuid().ToString() };
        shell.Setup();
        using var first = new TestViewModel();
        using var second = new TestViewModel();
        shell.NavigationFrame.Navigate(TestHosts.Resolve(first, new()));
        shell.NavigationFrame.Navigate(TestHosts.Resolve(second, new()));

        await Assert.That(shell.Content).IsSameReferenceAs(shell.NavigationFrame);
        await Assert.That(shell.IsBackEnabled).IsTrue();
        shell.NavigateBackIsEnabled = false;
        await Assert.That(shell.IsBackEnabled).IsFalse();
        shell.NavigateBackIsEnabled = true;
        var originalName = shell.HostName;
        shell.HostName = Guid.NewGuid().ToString();
        var caller = new HostRegistration(shell.HostName);
        await Assert.That(() => caller.NavigateBack(originalName)).Throws<KeyNotFoundException>();
        await Assert.That(caller.NavigateBack(shell.HostName)).IsSameReferenceAs(first);
        await Assert.That(shell.IsBackEnabled).IsFalse();
    }
}
