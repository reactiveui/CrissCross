// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Examples of the behavior the modern windows share.</summary>
public sealed class ModernWindowsTests
{
    /// <summary>The window may be resized and minimized unless its resize mode says no.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HideAppBar_LeavesTheBarHidden()
    {
        ModernWindow window = new();
        ModernWindows.HideAppBar(window);
        await Assert.That(!((IModernWindowHost)window).ShellState.AppBarVisible).IsTrue();
    }

    /// <summary>An input that asks for the bar unsticks an enabled window.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowAskedForAppBar_UnsticksAnEnabledBar()
    {
        ModernWindow window = new();
        IModernWindowHost host = window;
        host.AppBarIsSticky = true;
        ModernWindows.ShowAskedForAppBar(window);
        await Assert.That(!host.AppBarIsSticky).IsTrue();
    }

    /// <summary>The first release disposes the subscriptions, and only when managed resources are released.</summary>
    /// <param name="disposing">Whether managed resources are released.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task Release_DisposesOnce(bool disposing)
    {
        var released = 0;
        using CompositeDisposable cleanUp = [];
        ModernWindows.Release(ref released, disposing, ModernWindows.NewBusy(), cleanUp);
        var first = cleanUp.IsDisposed;
        ModernWindows.Release(ref released, true, ModernWindows.NewBusy(), cleanUp);
        await Assert.That(first).IsEqualTo(disposing);
        await Assert.That(cleanUp.IsDisposed).IsEqualTo(disposing);
        await Assert.That(released).IsEqualTo(1);
    }

    /// <summary>A busy call shows its message until it ends.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Report_ShowsTheLatestMessage()
    {
        var state = ModernWindows.NewBusy();
        var status = string.Empty;
        var visibility = Visibility.Collapsed;
        using var statuses = state.Status.Subscribe(value => status = value);
        using var visibilities = state.Visibility.Subscribe(value => visibility = value);
        ModernWindows.Report(state, "load", true, "Loading");
        await Assert.That(status).IsEqualTo("Loading");
        await Assert.That(visibility).IsEqualTo(Visibility.Visible);
        ModernWindows.Report(state, "load", false, string.Empty);
        await Assert.That(status).IsEqualTo(string.Empty);
        await Assert.That(visibility).IsEqualTo(Visibility.Collapsed);
    }
}
