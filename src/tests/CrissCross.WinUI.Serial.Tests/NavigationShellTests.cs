// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;
#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>Checks <see cref="NavigationShell"/>.</summary>
[TUnit.Core.Executors.TestExecutor<WinUiTestExecutor>]
public sealed partial class NavigationShellTests
{
    /// <summary>The XAML name given to the shell.</summary>
    private const string ControlName = "control";

    /// <summary>Checks the route name falls back from the host name to the control name to a generated name.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task RouteName_FallsBackInOrder()
    {
        using var shell = new NavigationShell();
        var navigation = (ISetNavigation)shell;
        await Assert.That(navigation.Name).StartsWith("CrissCrossShell_");
        await Assert.That(shell.NavigationFrame.Name).IsEqualTo(navigation.Name);
        await Assert.That(shell.NavigateBackIsEnabled).IsTrue();
        await Assert.That(shell.IsBackEnabled).IsFalse();

        shell.Name = ControlName;
        await Assert.That(navigation.Name).IsEqualTo(ControlName);
        await Assert.That(((IUseNavigation)shell).Name).IsEqualTo(ControlName);

        shell.HostName = "host";
        await Assert.That(((IUseHostedNavigation)shell).Name).IsEqualTo("host");
        await Assert.That(shell.NavigationFrame.HostName).IsEqualTo(string.Empty);
    }

    /// <summary>Checks a shell with an empty template still loads, registers its host and ignores back requests.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task EmptyTemplate_LoadsAndRegistersTheHost()
    {
        const string Empty = "<ControlTemplate xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\"><Grid/></ControlTemplate>";
        using var shell = new NavigationShell { HostName = TestHosts.UniqueName(), Template = (ControlTemplate)XamlReader.Load(Empty) };
        var window = await NativeWait.Load(shell);
        try
        {
            await Assert.That(HostRegistration.IsRegistered(shell.HostName)).IsTrue();
            await Assert.That(shell.NavigationFrame.NavigateBack()).IsNull();
            await Assert.That(shell.IsBackEnabled).IsFalse();
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Checks loading registers the host and unloading removes it.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task Loading_RegistersAndUnloadingRemovesTheHost()
    {
        using var shell = new NavigationShell { HostName = TestHosts.UniqueName() };
        var window = await NativeWait.Load(shell);
        try
        {
            await Assert.That(HostRegistration.IsRegistered(shell.HostName)).IsTrue();

            await NativeWait.Unload(window, shell);

            await Assert.That(HostRegistration.IsRegistered(shell.HostName)).IsFalse();
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Checks a repeat setup keeps the registration and its history.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task Setup_Twice_KeepsHistory()
    {
        using var shell = new NavigationShell { HostName = TestHosts.UniqueName() };
        shell.Setup();
        using var first = new TestViewModel();
        using var second = new TestViewModel();
        shell.NavigationFrame.Navigate(TestHosts.Resolve(first, new()));
        shell.NavigationFrame.Navigate(TestHosts.Resolve(second, new()));

        shell.Setup();

        await Assert.That(new HostRegistration(shell.HostName).NavigateBack(shell.HostName)).IsSameReferenceAs(first);
    }

    /// <summary>Checks disposal releases the host once and ignores later renames.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task Dispose_ReleasesTheHost()
    {
        var shell = new NavigationShell { HostName = TestHosts.UniqueName() };
        shell.Setup();
        var name = shell.HostName;

        shell.Dispose();
        shell.Dispose();
        shell.HostName = TestHosts.UniqueName();

        await Assert.That(HostRegistration.IsRegistered(name)).IsFalse();
        await Assert.That(HostRegistration.IsRegistered(shell.HostName)).IsFalse();
        await Assert.That(shell.NavigationFrame.RequiresSetup).IsFalse();
        await Assert.That(() => shell.Setup()).Throws<ObjectDisposedException>();
    }

    /// <summary>Checks disposal without managed resources leaves the shell usable.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task Dispose_NotDisposing_KeepsTheShell()
    {
        using var shell = ReleasingShell.Create(TestHosts.UniqueName());

        shell.Release(false);
        shell.Setup();

        await Assert.That(HostRegistration.IsRegistered(shell.HostName)).IsTrue();
    }
}
