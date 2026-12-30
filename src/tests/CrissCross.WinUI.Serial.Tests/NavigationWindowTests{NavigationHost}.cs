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

/// <summary>Tests <see cref="NavigationWindow"/>.</summary>
public sealed partial class NavigationWindowTests
{
    /// <summary>The bounded wait for native visual-tree loading.</summary>
    private static readonly TimeSpan LoadTimeout = TimeSpan.FromMinutes(2);

    /// <summary>Checks a window whose close was canceled keeps navigating, and releases its host once it does close.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task Window_CanceledCloseKeepsOwnedHost()
    {
        var routeName = Guid.NewGuid().ToString();
        using var window = new NavigationWindow { HostName = routeName };
        var staysOpen = true;
        window.Closed += (_, args) => args.Handled = staysOpen;
        var destroyed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        window.AppWindow.Destroying += (_, _) => _ = destroyed.TrySetResult();
        using var first = new TestViewModel();
        using var second = new TestViewModel();
        window.NavigationFrame.Navigate(TestHosts.Resolve(first, new()));
        window.NavigationFrame.Navigate(TestHosts.Resolve(second, new()));
        window.Activate();
        window.Close();
        await Assert.That(destroyed.Task.IsCompleted).IsFalse();
        await Assert.That(new HostRegistration(routeName).NavigateBack(routeName)).IsSameReferenceAs(first);
        staysOpen = false;
        window.Close();
        await destroyed.Task.WaitAsync(LoadTimeout);

        // The native window is destroyed during Close, before the window's queued cleanup has run.
        await WaitForQueue(window.NavigationFrame);
        await Assert.That(window.NavigationFrame.Content).IsNull();
        await Assert.That(HostRegistration.IsRegistered(routeName)).IsFalse();
    }

    /// <summary>Checks a native window owns and unregisters its navigation host.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task Window_DisposalUnregistersOwnedHost()
    {
        var routeName = Guid.NewGuid().ToString();
        var window = new NavigationWindow { HostName = routeName };
        using var first = new TestViewModel();
        using var second = new TestViewModel();
        window.NavigationFrame.Navigate(TestHosts.Resolve(first, new()));
        window.NavigationFrame.Navigate(TestHosts.Resolve(second, new()));
        var caller = new HostRegistration(routeName);
        await Assert.That(window.Content).IsSameReferenceAs(window.NavigationFrame);
        await Assert.That(caller.NavigateBack(routeName)).IsSameReferenceAs(first);
        window.Dispose();
        await Assert.That(window.NavigationFrame.Content).IsNull();
        await Assert.That(HostRegistration.IsRegistered(routeName)).IsFalse();
    }

    /// <summary>Waits until the application thread has done all the work that is in its queue now.</summary>
    /// <param name="element">An element of the thread.</param>
    /// <returns>The completion of the work.</returns>
    /// <exception cref="InvalidOperationException">The queue has shut down.</exception>
    private static Task WaitForQueue(FrameworkElement element)
    {
        var done = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        return element.DispatcherQueue.TryEnqueue(DispatcherQueuePriority.Low, done.SetResult)
            ? done.Task.WaitAsync(LoadTimeout)
            : throw new InvalidOperationException("The queue has shut down.");
    }
}
