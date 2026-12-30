// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how a window follows and stops following its root.</summary>
public sealed class WindowFrameTests
{
    /// <summary>A display scale that no test machine starts with.</summary>
    private const double OtherScale = 3.25D;

    /// <summary>How long a window may take to load or to be destroyed.</summary>
    private static readonly TimeSpan WindowTimeout = TimeSpan.FromMinutes(2);

    /// <summary>A shown window follows its root, and stops when it is closed.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Close_StopsFollowingTheRoot()
    {
        var followed = false;
        var released = false;
        var window = await Show();
        followed = window.Frame.WatchedRoot is not null;
        await Close(window);
        released = window.Frame.WatchedRoot is null;

        await Assert.That(followed).IsTrue();
        await Assert.That(released).IsTrue();
    }

    /// <summary>A scale change that arrives after the window is destroyed does nothing.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ApplyScale_AfterClose_LeavesTheClosedWindowAlone()
    {
        Exception? error = null;
        var window = await Show();
        await Close(window);
        try
        {
            window.Frame.ApplyScale(OtherScale);
        }
        catch (Exception exception)
        {
            error = exception;
        }

        await Assert.That(error).IsNull();
    }

    /// <summary>A new root takes the place of the earlier one.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Watch_FollowsOnlyTheNewRoot()
    {
        var replaced = false;
        var first = await Show();
        var second = await Show();
        first.Frame.Watch(second.Content!.XamlRoot);
        replaced = ReferenceEquals(first.Frame.WatchedRoot, second.Content!.XamlRoot);
        await Close(first);
        await Close(second);

        await Assert.That(replaced).IsTrue();
    }

    /// <summary>Shows a window and waits until its content is loaded.</summary>
    /// <returns>The window.</returns>
    private static async Task<Window> Show()
    {
        var content = new Microsoft.UI.Xaml.Controls.Grid();
        var loaded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        content.Loaded += (_, _) => _ = loaded.TrySetResult();
        var window = OpenedWindows.Track(new Window { Content = content });
        window.Activate();
        await loaded.Task.WaitAsync(WindowTimeout);
        return window;
    }

    /// <summary>Closes a window and waits until it is destroyed.</summary>
    /// <param name="window">The window.</param>
    /// <returns>The completion of the close.</returns>
    private static async Task Close(Window window)
    {
        var destroyed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        window.AppWindow.Destroying += (_, _) => _ = destroyed.TrySetResult();
        window.Close();
        await destroyed.Task.WaitAsync(WindowTimeout);
    }
}
