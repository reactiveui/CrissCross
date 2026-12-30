// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using Host = CrissCross.Reactive.Avalonia.ViewModelRoutedViewHost;
using NavigationControl = CrissCross.Reactive.Avalonia.UI.Controls.NavigationUserControl;
#else
using CrissCross.Avalonia.UI.Controls;
using Host = CrissCross.Avalonia.ViewModelRoutedViewHost;
using NavigationControl = CrissCross.Avalonia.UI.Controls.NavigationUserControl;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="NavigationUserControlOperations"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
[System.Diagnostics.DebuggerDisplay("{ToString()}")]
public sealed class NavigationUserControlOperationsTests
{
    /// <summary>The name asked for.</summary>
    private const string HostName = "asked";

    /// <summary>The content assigned after the host is in place.</summary>
    private const string Later = "second";

    /// <summary>A new host takes the name asked for, and a later name renames it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateHost_Configure_AndSetHostName_NameTheHost()
    {
        using var control = new NavigationControl();
        var state = default(NavigationUserControlState);
        NavigationUserControlOperations.SetHostName(control, null, ref state, HostName);
        using var host = NavigationUserControlOperations.CreateHost(control, ref state, true);
        var created = host.HostName;

        NavigationUserControlOperations.Configure(control, host, ref state);
        NavigationUserControlOperations.SetHostName(control, host, ref state, "renamed");

        await Assert.That(created).IsEqualTo(HostName);
        await Assert.That(host.HostName).IsEqualTo("renamed");
    }

    /// <summary>Content moves into the host, later content follows it, and releasing empties the control.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MoveContentIntoHost_HandleContentChanged_AndRelease_KeepTheHostAsContent()
    {
        var control = new UserControl { Content = "first" };
        var state = default(NavigationUserControlState);
        var host = NavigationUserControlOperations.CreateHost(control, ref state, false);

        NavigationUserControlOperations.MoveContentIntoHost(control, host, ref state);
        NavigationUserControlOperations.MoveContentIntoHost(control, host, ref state);
        var moved = host.Content;
        control.Content = Later;
        NavigationUserControlOperations.HandleContentChanged(control, host, ref state, Later);
        var followed = host.Content;
        var kept = ReferenceEquals(control.Content, host);
        NavigationUserControlOperations.Release(control, host);

        await Assert.That(moved).IsEqualTo("first");
        await Assert.That(followed).IsEqualTo(Later);
        await Assert.That(kept).IsTrue();
        await Assert.That(control.Content).IsNull();
    }

    /// <summary>Only the first disposal that releases resources does so.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BeginDispose_HappensOnce()
    {
        var disposed = 0;
        var first = NavigationUserControlOperations.BeginDispose(ref disposed, true);
        var second = NavigationUserControlOperations.BeginDispose(ref disposed, true);

        await Assert.That(first).IsTrue();
        await Assert.That(second).IsFalse();
    }
}
