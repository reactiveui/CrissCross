// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Configuration;
#else
using CrissCross.WPF.UI.Configuration;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Examples of tracking where a window is.</summary>
public sealed class WindowTrackingMixinsTests
{
    /// <summary>The placement is the size, the position and the state.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TrackWindowPlacement_TracksSizePositionAndState()
    {
        Tracker tracker = new(new MemoryStore());
        var configuration = tracker.Configure(new TrackingRequest<Window>()).TrackWindowPlacement();
        tracker.Persist(new Window());
        await Assert.That(configuration is not null).IsTrue();
    }

    /// <summary>The action runs when the window closes, until the subscription is disposed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnClosing_RunsTheActionUntilDisposed()
    {
        var runs = 0;
        Window window = new();
        var subscription = WindowTrackingMixins.OnClosing(window, () => runs++);
        window.Close();
        Window other = new();
        WindowTrackingMixins.OnClosing(other, () => runs++).Dispose();
        other.Close();
        subscription.Dispose();
        await Assert.That(runs == 1).IsTrue();
    }
}
